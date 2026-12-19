"""Visitor analytics (origin, geo, device/OS/browser) and admin dashboard data."""
import json
import os
import re
import threading
import time
import urllib.request
from urllib.parse import urlparse

GEO_TTL_SECONDS = 7 * 24 * 3600
DEDUP_WINDOW_SECONDS = 60
_geo_inflight = set()
_geo_guard = threading.Lock()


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


def _lookup_geo_async(db, db_lock, ip):
    with _geo_guard:
        if ip in _geo_inflight:
            return
        _geo_inflight.add(ip)

    def worker():
        try:
            url = f"http://ip-api.com/json/{ip}?fields=status,country,city&lang=ru"
            req = urllib.request.Request(url, headers={"User-Agent": "WordspaceServer/1.0"})
            with urllib.request.urlopen(req, timeout=2.5) as resp:
                payload = json.loads(resp.read().decode("utf-8"))
            if payload.get("status") == "success":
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


def record_visit(db, db_lock, ip, ua, data=None, cf_country="", trigger_geo=True):
    payload = data if isinstance(data, dict) else {}
    device_type, os_name, browser = parse_user_agent(ua)
    screen = str(payload.get("screen") or "")[:32]
    if screen and not re.fullmatch(r"\d{2,5}x\d{2,5}", screen):
        screen = ""
    referrer = str(payload.get("referrer") or "")[:512]
    page_url = str(payload.get("pageUrl") or "")[:512]
    utm_source = str(payload.get("utmSource") or "")[:64]
    player_id = str(payload.get("playerId") or "")[:64]
    player_name = str(payload.get("playerName") or "")[:64]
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
        return cur.lastrowid


def _group_counts(db, column, limit=10):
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
