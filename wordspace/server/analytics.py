"""Visitor analytics (origin, geo, device/OS/browser) and admin dashboard data."""
import ipaddress
import json
import os
import re
import threading
import time
import urllib.request
from urllib.parse import quote, urlparse

GEO_TTL_SECONDS = 7 * 24 * 3600
DEDUP_WINDOW_SECONDS = 60
_geo_inflight = set()
_geo_guard = threading.Lock()
_tg_base_dir = os.path.dirname(os.path.abspath(__file__))


def initialize(db):
    db.executescript("""
        CREATE TABLE IF NOT EXISTS visits (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            visited_at INTEGER NOT NULL,
            ip TEXT NOT NULL,
            country TEXT NOT NULL DEFAULT '',
            city TEXT NOT NULL DEFAULT '',
            device_type TEXT NOT NULL DEFAULT '',
            os TEXT NOT NULL DEFAULT '',
            browser TEXT NOT NULL DEFAULT '',
            screen TEXT NOT NULL DEFAULT '',
            source TEXT NOT NULL DEFAULT '',
            referrer TEXT NOT NULL DEFAULT '',
            page_url TEXT NOT NULL DEFAULT '',
            player_id TEXT NOT NULL DEFAULT '',
            player_name TEXT NOT NULL DEFAULT '',
            user_agent TEXT NOT NULL DEFAULT ''
        );
        CREATE INDEX IF NOT EXISTS idx_visits_time ON visits(visited_at DESC);
        CREATE INDEX IF NOT EXISTS idx_visits_ip ON visits(ip, visited_at DESC);
        CREATE TABLE IF NOT EXISTS ip_geo (
            ip TEXT PRIMARY KEY,
            country TEXT NOT NULL DEFAULT '',
            city TEXT NOT NULL DEFAULT '',
            updated_at INTEGER NOT NULL
        );
    """)


def parse_user_agent(ua):
    s = (ua or "").strip()
    low = s.lower()
    if not s:
        return "Неизвестно", "Неизвестно", "Неизвестно"

    if any(k in low for k in ("bot", "crawler", "spider", "curl/", "python-requests", "wget")):
        device_type = "Бот"
    elif "ipad" in low or ("android" in low and "mobile" not in low) or "tablet" in low:
        device_type = "Планшет"
    elif any(k in low for k in ("iphone", "ipod", "android", "mobile", "windows phone")):
        device_type = "Телефон"
    else:
        device_type = "Компьютер"

    if "windows" in low:
        os_name = "Windows"
    elif "iphone" in low or "ipad" in low or "ipod" in low:
        os_name = "iOS"
    elif "android" in low:
        os_name = "Android"
    elif "mac os x" in low or "macintosh" in low:
        os_name = "macOS"
    elif "cros" in low:
        os_name = "ChromeOS"
    elif "linux" in low:
        os_name = "Linux"
    else:
        os_name = "Другая ОС"

    if "telegram" in low:
        browser = "Telegram"
    elif "yabrowser" in low:
        browser = "Яндекс.Браузер"
    elif "edg/" in low or "edge/" in low:
        browser = "Edge"
    elif "opr/" in low or "opera" in low:
        browser = "Opera"
    elif "firefox/" in low or "fxios/" in low:
        browser = "Firefox"
    elif "samsungbrowser" in low:
        browser = "Samsung Internet"
    elif "chrome/" in low or "crios/" in low:
        browser = "Chrome"
    elif "safari/" in low:
        browser = "Safari"
    else:
        browser = "Другой"

    return device_type, os_name, browser


def _host_label(url_str):
    if not url_str:
        return ""
    try:
        host = (urlparse(url_str).hostname or "").lower()
    except Exception:
        return ""
    if host.startswith("www."):
        host = host[4:]
    return host


def extract_source(referrer="", page_url="", utm_source=""):
    utm = (utm_source or "").strip()[:64]
    if utm:
        return utm
    ref_host = _host_label(referrer)
    if ref_host:
        if "t.me" in ref_host or "telegram" in ref_host:
            return "Telegram"
        if "google." in ref_host:
            return "Google"
        if "yandex." in ref_host or ref_host == "ya.ru":
            return "Яндекс"
        if "vk.com" in ref_host or "vk.ru" in ref_host:
            return "ВКонтакте"
        if "youtube.com" in ref_host or "youtu.be" in ref_host:
            return "YouTube"
        if "github.com" in ref_host:
            return "GitHub"
        if "almaprel88-rgb.github.io" in ref_host:
            return "GitHub Pages"
        return ref_host
    page_host = _host_label(page_url)
    if "almaprel88-rgb.github.io" in page_host:
        return "Прямой вход (GitHub Pages)"
    if "185-70-184-64" in page_host or "185.70.184.64" in page_host:
        return "Прямой вход (Сервер)"
    if page_host:
        return f"Прямой вход ({page_host})"
    return "Прямой вход"


def _is_private_ip(ip):
    if not ip:
        return True
    if ip in ("127.0.0.1", "::1", "localhost"):
        return True
    return ip.startswith(("10.", "192.168.", "172.16.", "172.17.", "172.18.", "172.19.",
                          "172.20.", "172.21.", "172.22.", "172.23.", "172.24.", "172.25.",
                          "172.26.", "172.27.", "172.28.", "172.29.", "172.30.", "172.31."))


def _valid_public_ip(ip):
    if not ip or _is_private_ip(ip):
        return False
    try:
        addr = ipaddress.ip_address(ip)
        return not (addr.is_private or addr.is_loopback or addr.is_link_local or addr.is_reserved or addr.is_multicast)
    except ValueError:
        return False


def _sanitize_text(val, limit=120):
    return re.sub(r"[\r\n\t\x00-\x1f\x7f]+", " ", str(val or "")).strip()[:limit]


def _lookup_geo_async(db, db_lock, ip):
    if not _valid_public_ip(ip):
        return
    with _geo_guard:
        if ip in _geo_inflight:
            return
        _geo_inflight.add(ip)

    def worker():
        try:
            url = f"https://ipwho.is/{quote(ip, safe=':.')}?lang=ru"
            req = urllib.request.Request(url, headers={"User-Agent": "WordspaceServer/1.0"})
            with urllib.request.urlopen(req, timeout=3.0) as resp:
                payload = json.loads(resp.read().decode("utf-8"))
            if payload.get("success") is True:
                country = str(payload.get("country") or "")[:64]
                city = str(payload.get("city") or "")[:64]
                now_s = int(time.time())
                with db_lock, db:
                    db.execute(
                        "INSERT INTO ip_geo(ip, country, city, updated_at) VALUES (?, ?, ?, ?) "
                        "ON CONFLICT(ip) DO UPDATE SET country=excluded.country, city=excluded.city, updated_at=excluded.updated_at",
                        (ip, country, city, now_s),
                    )
                    db.execute(
                        "UPDATE visits SET country=?, city=? WHERE ip=? AND (country='' OR city='')",
                        (country, city, ip),
                    )
        except Exception:
            pass
        finally:
            with _geo_guard:
                _geo_inflight.discard(ip)

    t = threading.Thread(target=worker, daemon=True)
    t.start()


def get_cached_geo(db, db_lock, ip, cf_country=""):
    if _is_private_ip(ip):
        return "Локальная сеть", ""
    now_s = int(time.time())
    with db_lock:
        row = db.execute("SELECT country, city, updated_at FROM ip_geo WHERE ip=?", (ip,)).fetchone()
    if row and (now_s - row["updated_at"]) < GEO_TTL_SECONDS:
        return row["country"], row["city"]
    _lookup_geo_async(db, db_lock, ip)
    return (cf_country or "")[:64], ""


def record_visit(db, db_lock, ip, ua, data=None, cf_country="", trigger_geo=True, notify_tg=True):
    payload = data if isinstance(data, dict) else {}
    device_type, os_name, browser = parse_user_agent(ua)
    screen = str(payload.get("screen") or "")[:32]
    if screen and not re.fullmatch(r"\d{2,5}x\d{2,5}", screen):
        screen = ""
    referrer = _sanitize_text(payload.get("referrer"), 512)
    page_url = _sanitize_text(payload.get("pageUrl"), 512)
    utm_source = _sanitize_text(payload.get("utmSource"), 64)
    player_id = _sanitize_text(payload.get("playerId"), 64)
    player_name = _sanitize_text(payload.get("playerName"), 64)
    source = extract_source(referrer, page_url, utm_source)
    if trigger_geo:
        country, city = get_cached_geo(db, db_lock, ip, cf_country)
    else:
        country, city = ("Локальная сеть", "") if _is_private_ip(ip) else ((cf_country or "")[:64], "")

    now_s = int(time.time())
    with db_lock, db:
        recent = db.execute(
            "SELECT id, visited_at FROM visits WHERE ip=? AND device_type=? AND source=? ORDER BY visited_at DESC LIMIT 1",
            (ip, device_type, source),
        ).fetchone()
        if recent and (now_s - recent["visited_at"]) < DEDUP_WINDOW_SECONDS:
            db.execute(
                "UPDATE visits SET visited_at=?, screen=COALESCE(NULLIF(?, ''), screen), "
                "player_id=COALESCE(NULLIF(?, ''), player_id), player_name=COALESCE(NULLIF(?, ''), player_name) WHERE id=?",
                (now_s, screen, player_id, player_name, recent["id"]),
            )
            return recent["id"]
        cur = db.execute(
            """
            INSERT INTO visits (visited_at, ip, country, city, device_type, os, browser, screen, source, referrer, page_url, player_id, player_name, user_agent)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
            """,
            (now_s, ip[:64], country, city, device_type, os_name, browser, screen, source, referrer, page_url, player_id, player_name, (ua or "")[:512]),
        )
        visit_id = cur.lastrowid

    if notify_tg:
        _notify_visit_async(db, db_lock, visit_id, ip)
    return visit_id


def _group_counts(db, column, limit=10):
    if column not in {"country", "source", "device_type", "os", "browser"}:
        raise ValueError(f"Unsupported analytics column: {column}")
    rows = db.execute(
        f"SELECT COALESCE(NULLIF({column}, ''), 'Не определено') AS label, COUNT(*) AS cnt "
        f"FROM visits GROUP BY label ORDER BY cnt DESC LIMIT ?",
        (limit,),
    ).fetchall()
    return [{"label": r["label"], "count": r["cnt"]} for r in rows]


def summary(db, db_lock, limit=200):
    now_s = int(time.time())
    day_start = now_s - (now_s % 86400)
    with db_lock:
        totals = db.execute(
            "SELECT COUNT(*) AS total, COUNT(DISTINCT ip) AS uniq, "
            "SUM(CASE WHEN visited_at >= ? THEN 1 ELSE 0 END) AS today FROM visits",
            (day_start,),
        ).fetchone()
        by_country = _group_counts(db, "country", 10)
        by_source = _group_counts(db, "source", 10)
        by_device = _group_counts(db, "device_type", 6)
        by_os = _group_counts(db, "os", 8)
        by_browser = _group_counts(db, "browser", 8)
        rows = db.execute(
            "SELECT id, visited_at, ip, country, city, device_type, os, browser, screen, source, referrer, page_url, player_name "
            "FROM visits ORDER BY visited_at DESC, id DESC LIMIT ?",
            (limit,),
        ).fetchall()
    return {
        "totalVisits": totals["total"] or 0,
        "uniqueIps": totals["uniq"] or 0,
        "todayVisits": totals["today"] or 0,
        "byCountry": by_country,
        "bySource": by_source,
        "byDevice": by_device,
        "byOs": by_os,
        "byBrowser": by_browser,
        "recent": [dict(r) for r in rows],
    }


def _load_tg_config():
    token = os.environ.get("WORDSPACE_TG_BOT_TOKEN", "").strip()
    chat_id = os.environ.get("WORDSPACE_TG_CHAT_ID", "").strip()
    if token:
        return token, chat_id
    cfg_path = os.environ.get("WORDSPACE_TG_CONFIG", "").strip() or os.path.join(_tg_base_dir, "tg_config.json")
    if os.path.exists(cfg_path):
        try:
            with open(cfg_path, "r", encoding="utf-8") as f:
                cfg = json.load(f)
            return str(cfg.get("bot_token") or "").strip(), str(cfg.get("chat_id") or "").strip()
        except Exception:
            pass
    return "", ""


def _tg_call(token, method, payload=None, timeout=10):
    url = f"https://api.telegram.org/bot{token}/{method}"
    body = json.dumps(payload or {}).encode("utf-8")
    req = urllib.request.Request(url, data=body, headers={"Content-Type": "application/json"})
    with urllib.request.urlopen(req, timeout=timeout) as resp:
        return json.loads(resp.read().decode("utf-8"))


def format_visit_message(v):
    geo_parts = [p for p in (v.get("country"), v.get("city")) if p]
    geo = ", ".join(geo_parts) if geo_parts else "Не определено"
    dev_parts = [p for p in (v.get("device_type"), v.get("os"), v.get("browser"), v.get("screen")) if p]
    dev = " · ".join(dev_parts) if dev_parts else "Неизвестно"
    src = v.get("source") or "Прямой вход"
    ref = v.get("referrer") or ""
    src_line = f"{src} ({ref[:60]})" if ref else src
    who = v.get("player_name") or "Гость"
    return (
        f"🌐 Новый визит на Wordspace\n"
        f"📍 Откуда: {geo} ({v.get('ip', '')})\n"
        f"🔗 Источник: {src_line}\n"
        f"📱 Устройство: {dev}\n"
        f"👤 Игрок: {who}"
    )


def format_stats_message(data):
    def top_lines(items, limit=5):
        if not items:
            return "  — нет данных"
        return "\n".join(f"  • {it['label']}: {it['count']}" for it in items[:limit])

    return (
        f"📊 Статистика Wordspace\n\n"
        f"Всего визитов: {data['totalVisits']}\n"
        f"Уникальных IP: {data['uniqueIps']}\n"
        f"За сегодня (UTC): {data['todayVisits']}\n\n"
        f"🌍 Страны:\n{top_lines(data['byCountry'])}\n\n"
        f"🔗 Источники:\n{top_lines(data['bySource'])}\n\n"
        f"📱 Устройства:\n{top_lines(data['byDevice'])}\n\n"
        f"💻 ОС:\n{top_lines(data['byOs'])}\n\n"
        f"🌐 Браузеры:\n{top_lines(data['byBrowser'])}"
    )


def format_last_message(data):
    recent = data.get("recent") or []
    if not recent:
        return "Пока нет зафиксированных визитов."
    lines = ["🕒 Последние заходы:"]
    for v in recent[:10]:
        ts = time.strftime("%d.%m %H:%M", time.localtime(v["visited_at"]))
        geo = ", ".join(p for p in (v.get("country"), v.get("city")) if p) or v.get("ip", "")
        dev = " · ".join(p for p in (v.get("device_type"), v.get("os"), v.get("browser")) if p)
        who = v.get("player_name") or "Гость"
        lines.append(f"• {ts} | {geo} | {v.get('source', 'Прямой вход')} | {dev} | {who}")
    return "\n".join(lines)


def _notify_visit_async(db, db_lock, visit_id, ip):
    token, chat_id = _load_tg_config()
    if not token or not chat_id:
        return

    def worker():
        row = None
        attempts = 1 if _is_private_ip(ip) else 6
        for i in range(attempts):
            with db_lock:
                row = db.execute(
                    "SELECT id, visited_at, ip, country, city, device_type, os, browser, screen, source, referrer, player_name "
                    "FROM visits WHERE id=?",
                    (visit_id,),
                ).fetchone()
            if not row:
                return
            if row["country"] or i == attempts - 1:
                break
            time.sleep(0.45)
        try:
            _tg_call(token, "sendMessage", {"chat_id": chat_id, "text": format_visit_message(dict(row))}, timeout=6)
        except Exception:
            pass

    threading.Thread(target=worker, daemon=True).start()


def start_telegram_bot(db, db_lock, base_dir=None):
    global _tg_base_dir
    if base_dir:
        _tg_base_dir = base_dir
    token, _ = _load_tg_config()
    if not token:
        return False

    def poll():
        offset = 0
        while True:
            try:
                tok, allowed_chat = _load_tg_config()
                if not tok:
                    time.sleep(10)
                    continue
                res = _tg_call(tok, "getUpdates", {"offset": offset, "timeout": 25}, timeout=32)
                for upd in res.get("result") or []:
                    offset = max(offset, upd["update_id"] + 1)
                    msg = upd.get("message") or {}
                    text = (msg.get("text") or "").strip()
                    cid = str((msg.get("chat") or {}).get("id") or "")
                    if not cid or not text:
                        continue
                    cmd = text.split()[0].split("@")[0].lower()
                    if cmd == "/id":
                        _tg_call(tok, "sendMessage", {"chat_id": cid, "text": f"Твой chat_id: {cid}"})
                        continue
                    if not allowed_chat or cid != allowed_chat:
                        continue
                    if cmd in ("/start", "/help"):
                        reply = (
                            "👋 Бот аналитики Wordspace\n\n"
                            "Я присылаю уведомления о новых заходах на сайт (откуда человек перешёл, страна/город и устройство).\n\n"
                            "Команды:\n"
                            "/stats — общая статистика\n"
                            "/last — последние 10 заходов\n"
                            "/id — узнать свой chat_id"
                        )
                    elif cmd == "/stats":
                        reply = format_stats_message(summary(db, db_lock))
                    elif cmd == "/last":
                        reply = format_last_message(summary(db, db_lock, limit=10))
                    else:
                        continue
                    _tg_call(tok, "sendMessage", {"chat_id": cid, "text": reply})
            except Exception:
                time.sleep(5)

    threading.Thread(target=poll, daemon=True).start()
    return True
