import accounts
import analytics
import avatars
import hashlib
import hmac
import json
import os
import re
import secrets
import sqlite3
import threading
import time
import unicodedata
from http import HTTPStatus
from http.cookies import SimpleCookie
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, urlparse

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
DIST_DIR = os.path.join(BASE_DIR, "dist")
RELEASES_DIR = os.path.join(BASE_DIR, "releases")
DB_PATH = os.path.join(BASE_DIR, "wordspace.db")
SITE_VERSION = "2.21.0"

LEVELS = {"A1", "A2", "B1", "B2", "C1", "C2"}
NAME_RE = re.compile(r"^[\w \-]{2,24}$", re.UNICODE)
HEX32_RE = re.compile(r"^/api/leaderboard/([0-9a-f]{32})$")
HEX64_RE = re.compile(r"^Bearer ([0-9a-f]{64})$")
WIN_PINNED_RE = re.compile(r"^/windows/files/([a-f0-9]{64})$")

MIME_TYPES = {
    ".html": "text/html; charset=utf-8",
    ".js": "text/javascript; charset=utf-8",
    ".css": "text/css; charset=utf-8",
    ".jpg": "image/jpeg",
    ".jpeg": "image/jpeg",
    ".png": "image/png",
    ".svg": "image/svg+xml",
    ".json": "application/json; charset=utf-8",
}

db_lock = threading.RLock()


def get_db():
    conn = sqlite3.connect(DB_PATH, check_same_thread=False)
    conn.row_factory = sqlite3.Row
    return conn


DB_CONN = get_db()
with db_lock:
    DB_CONN.execute("PRAGMA journal_mode=WAL;")
    DB_CONN.execute(
        """
        CREATE TABLE IF NOT EXISTS leaderboard (
            player_id TEXT PRIMARY KEY,
            token_hash TEXT NOT NULL,
            name TEXT NOT NULL,
            level TEXT NOT NULL,
            points INTEGER NOT NULL,
            updated_at INTEGER NOT NULL
        );
        """
    )
    DB_CONN.execute("CREATE INDEX IF NOT EXISTS idx_leaderboard_points ON leaderboard(points DESC, updated_at ASC);")
    DB_CONN.commit()
    accounts.initialize(DB_CONN)
    avatars.initialize(DB_CONN)
    analytics.initialize(DB_CONN)


def get_admin_key():
    env_key = os.environ.get("WORDSPACE_ADMIN_KEY", "").strip()
    if env_key:
        return env_key
    key_file = os.path.join(BASE_DIR, "admin_key.txt")
    if os.path.exists(key_file):
        with open(key_file, "r", encoding="utf-8") as f:
            val = f.read().strip()
            if val:
                return val
    val = secrets.token_urlsafe(18)
    with open(key_file, "w", encoding="utf-8") as f:
        f.write(val)
    return val


def clean_name(raw):
    if not isinstance(raw, str):
        return ""
    s = unicodedata.normalize("NFC", raw).strip()
    return re.sub(r"\s+", " ", s)


def is_valid_name(name):
    if not (2 <= len(name) <= 24):
        return False
    if not (name[0].isalnum()):
        return False
    return all(ch.isalnum() or ch in (" ", "_", "-") for ch in name)


def standings():
    with db_lock:
        rows = DB_CONN.execute(
            "SELECT name, level, points, updated_at, COALESCE(selected,0) AS avatar FROM leaderboard LEFT JOIN collections USING(player_id) ORDER BY points DESC, updated_at ASC, player_id ASC LIMIT 1000"
        ).fetchall()
    return [dict(r) for r in rows]


def is_name_taken(name, exclude_player_id=""):
    target = name.lower()
    with db_lock:
        rows = DB_CONN.execute("SELECT player_id, name FROM leaderboard").fetchall()
    for row in rows:
        if exclude_player_id and row["player_id"] == exclude_player_id:
            continue
        if isinstance(row["name"], str) and row["name"].lower() == target:
            return True
    return False


def get_release_manifest():
    path = os.path.join(RELEASES_DIR, "release.json")
    if os.path.exists(path):
        with open(path, "r", encoding="utf-8") as f:
            return json.load(f)
    return {"version": SITE_VERSION + ".0", "hash": "", "size": 0, "signature": ""}


def escape_html(text):
    return (
        str(text)
        .replace("&", "&amp;")
        .replace("<", "&lt;")
        .replace(">", "&gt;")
        .replace('"', "&quot;")
        .replace("'", "&#39;")
    )


def render_ranking_html(players):
    max_points = max([1] + [p["points"] for p in players])
    def initials(name):
        s = clean_name(name) or "?"
        return s[:2].upper()

    def portrait(player, tag, css):
        index = player.get("avatar", 0) - 1
        if index < 0:
            return f'<{tag} class="{css}">{escape_html(initials(player["name"]))}</{tag}>'
        sheet, index = divmod(index, 12)
        image = ("avatars", "cosmic", "voyager")[sheet]
        pos = f'{index%4*100/3}% {index//4*50}%'
        return f'<{tag} class="{css}" style="background:url(/{image}.png) {pos}/400% 300%"></{tag}>'

    podium_order = [i for i in (1, 0, 2) if i < len(players)]
    podium_html = ""
    if players:
        cards = []
        for idx in podium_order:
            p = players[idx]
            place = idx + 1
            cards.append(
                f'<article class="pod pod-{place}">'
                f'<span class="pod-rank">#{place}</span>'
                f'{portrait(p, "div", "pod-avatar")}'
                f'<strong>{escape_html(p["name"])}</strong>'
                f'<span class="lvl">{escape_html(p["level"])}</span>'
                f'<b>{p["points"]}</b>'
                f'</article>'
            )
        podium_html = f'<section class="podium">{"".join(cards)}</section>'

    rest = players[3:]
    if players:
        if rest:
            items = []
            for i, p in enumerate(rest):
                place = i + 4
                pct = max(4, round(100 * p["points"] / max_points))
                items.append(
                    f'<li style="animation-delay:{min(i * 30, 450)}ms">'
                    f'<span class="rank">{place}</span>'
                    f'{portrait(p, "span", "avatar-mini")}'
                    f'<div class="who"><strong>{escape_html(p["name"])}</strong><div class="bar"><i style="width:{pct}%"></i></div></div>'
                    f'<span class="lvl">{escape_html(p["level"])}</span>'
                    f'<b>{p["points"]}</b>'
                    f'</li>'
                )
            list_html = f'<ol class="board" start="4">{"".join(items)}</ol>'
        else:
            list_html = ""
    else:
        list_html = '<p class="empty">Таблица пока пуста. Первый игрок появится здесь сразу после выбора ника в Wordspace.</p>'

    return f"""<!doctype html>
<html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="theme-color" content="#0d0e19"><title>Общий рейтинг · Wordspace</title>
<style>
*{{box-sizing:border-box}}body{{margin:0;background:#0d0e19;color:#f8f6ff;font:16px/1.5 "Segoe UI Variable","Segoe UI",system-ui,sans-serif;
background-image:radial-gradient(ellipse 52% 45% at 10% 4%,rgba(114,78,206,.36),transparent 72%),radial-gradient(ellipse 48% 44% at 92% 10%,rgba(56,128,198,.28),transparent 72%);min-height:100vh}}
header{{background:rgba(16,17,30,.78);backdrop-filter:blur(16px);border-bottom:1px solid rgba(182,168,232,.2);padding:18px max(5%,calc((100vw - 880px)/2));display:flex;justify-content:space-between;align-items:center;gap:12px}}
a{{color:#d1baff;font-weight:700;text-decoration:none}}a:hover{{text-decoration:underline}}
.refresh-btn{{background:rgba(182,247,198,.14);color:#b6f7c6;border:1px solid rgba(182,247,198,.38);border-radius:12px;padding:7px 14px;font:inherit;font-size:.9rem;font-weight:700;cursor:pointer}}
.refresh-btn:hover{{background:rgba(182,247,198,.24)}}
main{{max-width:900px;margin:38px auto 64px;padding:0 20px}}h1{{font-size:clamp(2rem,5.5vw,3.1rem);line-height:1.06;margin:0 0 8px;letter-spacing:-.045em}}
.sub{{color:#b5b2cc;margin:0 0 26px}}
.podium{{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px;align-items:end;margin-bottom:22px}}
.pod{{position:relative;display:grid;justify-items:center;gap:8px;padding:20px 14px;border-radius:22px;background:rgba(32,29,52,.82);border:1px solid rgba(182,168,232,.26);backdrop-filter:blur(14px);text-align:center;animation:rise .45s ease both}}
.pod-1{{padding:26px 14px;border-color:rgba(247,219,144,.65);background:linear-gradient(155deg,rgba(78,60,28,.75),rgba(30,27,50,.9));box-shadow:0 16px 40px rgba(247,212,124,.14)}}
.pod-2{{border-color:rgba(215,224,242,.45);animation-delay:70ms}}.pod-3{{border-color:rgba(245,188,158,.45);animation-delay:140ms}}
.pod-rank{{font-size:.82rem;font-weight:800;padding:3px 10px;border-radius:99px;background:rgba(255,255,255,.08)}}
.pod-1 .pod-rank{{background:rgba(247,219,144,.2);color:#ffe49c}}.pod-2 .pod-rank{{color:#dce6f7}}.pod-3 .pod-rank{{color:#f5bc9e}}
.pod-avatar{{width:56px;height:56px;border-radius:50%;display:grid;place-items:center;font-weight:800;font-size:1.2rem;background:rgba(209,186,255,.16);border:2px solid rgba(209,186,255,.45)}}
.pod-1 .pod-avatar{{width:66px;height:66px;font-size:1.35rem;border-color:#ffd977;color:#ffe49c;background:rgba(247,212,124,.18)}}
.pod strong{{font-size:1.05rem;overflow-wrap:anywhere}}.pod b{{color:#b6f7c6;font-size:1.25rem}}
.board,.empty{{background:rgba(27,27,44,.78);border:1px solid rgba(182,168,232,.22);border-radius:22px;padding:10px 18px;backdrop-filter:blur(12px);margin:0}}
.board{{list-style:none}}.board li{{display:grid;grid-template-columns:34px 38px minmax(0,1fr) 52px auto;align-items:center;gap:12px;border-bottom:1px solid rgba(182,168,232,.13);padding:12px 4px;animation:rise .36s ease both}}
.board li:last-child{{border-bottom:0}}.rank{{font-weight:800;color:#9a97b6;text-align:center}}
.avatar-mini{{width:36px;height:36px;border-radius:50%;display:grid;place-items:center;font-size:.82rem;font-weight:800;background:rgba(209,186,255,.15);border:1px solid rgba(209,186,255,.32);color:#e6dcff}}
.who{{min-width:0}}.who strong{{display:block;overflow-wrap:anywhere}}
.bar{{height:4px;border-radius:99px;background:rgba(255,255,255,.08);margin-top:5px;overflow:hidden}}.bar i{{display:block;height:100%;background:linear-gradient(90deg,#d1baff,#b6f7c6);border-radius:99px}}
.lvl{{color:#d1baff;background:rgba(62,46,88,.6);border:1px solid rgba(209,186,255,.25);border-radius:8px;padding:2px 8px;text-align:center;font-size:.82rem;font-weight:700}}
.board b{{color:#b6f7c6;font-size:1.05rem}}
@keyframes rise{{from{{opacity:0;transform:translateY(10px)}}to{{opacity:1;transform:none}}}}
@media(max-width:620px){{.podium{{grid-template-columns:1fr}}.pod-1{{order:-1}}}}
</style></head><body><header><a href="/">← Wordspace</a><div style="display:flex;gap:12px;align-items:center"><button class="refresh-btn" onclick="location.reload()">↻ Обновить</button><a href="/windows/Wordspace.exe" download>Скачать для Windows</a></div></header><main><h1>Общий рейтинг Wordspace</h1>
<p class="sub">Все игроки Wordspace · Участников: {len(players)}</p>{podium_html}{list_html}</main></body></html>"""


def render_admin_login_html(error=False):
    err_html = '<p class="err">Неверный ключ администратора.</p>' if error else ""
    return f"""<!doctype html>
<html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="theme-color" content="#0d0e19"><title>Админ-панель · Wordspace</title>
<style>
*{{box-sizing:border-box}}body{{margin:0;min-height:100vh;display:grid;place-items:center;background:#0d0e19;color:#f8f6ff;font:16px/1.5 "Segoe UI Variable","Segoe UI",system-ui,sans-serif;
background-image:radial-gradient(ellipse 52% 45% at 15% 10%,rgba(114,78,206,.35),transparent 72%),radial-gradient(ellipse 48% 44% at 88% 15%,rgba(56,128,198,.28),transparent 72%)}}
.card{{width:min(400px,92vw);padding:28px;border-radius:22px;background:rgba(27,27,44,.84);border:1px solid rgba(182,168,232,.28);backdrop-filter:blur(16px);display:grid;gap:14px}}
h1{{margin:0;font-size:1.45rem}}p{{margin:0;color:#b5b2cc;font-size:.94rem}}.err{{color:#ff9aa2;font-weight:700}}
input{{width:100%;padding:11px 14px;border-radius:12px;border:1px solid rgba(182,168,232,.3);background:rgba(14,15,28,.8);color:#f8f6ff;font:inherit}}
button{{padding:11px 16px;border-radius:12px;border:0;background:linear-gradient(135deg,#b6f7c6,#86e3b8);color:#0e1518;font:inherit;font-weight:800;cursor:pointer}}
</style></head><body><form class="card" method="GET" action="/admin">
<h1>Аналитика Wordspace</h1><p>Введи ключ администратора, чтобы увидеть источники переходов и устройства посетителей.</p>{err_html}
<input type="password" name="key" placeholder="Ключ администратора" required autofocus>
<button type="submit">Войти</button></form></body></html>"""


def render_admin_html(data):
    def bar_list(items, empty_text):
        if not items:
            return f'<p class="muted">{empty_text}</p>'
        top = max(1, items[0]["count"])
        rows = []
        for it in items:
            pct = max(6, round(100 * it["count"] / top))
            rows.append(
                f'<div class="stat-row"><span>{escape_html(it["label"])}</span>'
                f'<div class="bar"><i style="width:{pct}%"></i></div><b>{it["count"]}</b></div>'
            )
        return "".join(rows)

    visit_rows = []
    for v in data["recent"]:
        ts = time.strftime("%d.%m %H:%M", time.localtime(v["visited_at"]))
        geo_parts = [p for p in (v.get("country"), v.get("city")) if p]
        geo = ", ".join(geo_parts) if geo_parts else "—"
        dev_parts = [p for p in (v.get("device_type"), v.get("os"), v.get("browser"), v.get("screen")) if p]
        dev = " · ".join(dev_parts) if dev_parts else "—"
        src = v.get("source") or "Прямой вход"
        ref = v.get("referrer") or ""
        who = v.get("player_name") or "Гость"
        visit_rows.append(
            f'<tr>'
            f'<td>{escape_html(ts)}</td>'
            f'<td><strong>{escape_html(geo)}</strong><br><small>{escape_html(v.get("ip", ""))}</small></td>'
            f'<td><strong>{escape_html(src)}</strong>' + (f'<br><small title="{escape_html(ref)}">{escape_html(ref[:48])}</small>' if ref else "") + '</td>'
            f'<td>{escape_html(dev)}</td>'
            f'<td>{escape_html(who)}</td>'
            f'</tr>'
        )
    table_body = "".join(visit_rows) if visit_rows else '<tr><td colspan="5" class="muted">Визитов пока нет.</td></tr>'
    return f"""<!doctype html>
<html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="theme-color" content="#0d0e19"><title>Админ-панель · Wordspace</title>
<style>
*{{box-sizing:border-box}}body{{margin:0;background:#0d0e19;color:#f8f6ff;font:15px/1.48 "Segoe UI Variable","Segoe UI",system-ui,sans-serif;
background-image:radial-gradient(ellipse 52% 45% at 10% 4%,rgba(114,78,206,.34),transparent 72%),radial-gradient(ellipse 48% 44% at 92% 10%,rgba(56,128,198,.26),transparent 72%);min-height:100vh}}
header{{background:rgba(16,17,30,.82);backdrop-filter:blur(16px);border-bottom:1px solid rgba(182,168,232,.2);padding:16px max(4%,calc((100vw - 1140px)/2));display:flex;justify-content:space-between;align-items:center;gap:12px}}
a{{color:#d1baff;font-weight:700;text-decoration:none}}main{{max-width:1160px;margin:28px auto 64px;padding:0 20px}}
h1{{margin:0 0 6px;font-size:clamp(1.7rem,4vw,2.4rem);letter-spacing:-.03em}}.sub{{margin:0 0 22px;color:#b5b2cc}}
.btn{{background:rgba(182,247,198,.14);color:#b6f7c6;border:1px solid rgba(182,247,198,.38);border-radius:12px;padding:7px 14px;font:inherit;font-weight:700;cursor:pointer}}
.kpis{{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px;margin-bottom:18px}}
.cards{{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px;margin-bottom:20px}}
.card{{background:rgba(27,27,44,.78);border:1px solid rgba(182,168,232,.22);border-radius:20px;padding:18px;backdrop-filter:blur(12px)}}
.kpi-val{{font-size:2rem;font-weight:800;color:#b6f7c6;line-height:1.1}}.kpi-lbl{{color:#b5b2cc;font-size:.9rem;margin-top:4px}}
.card h2{{margin:0 0 12px;font-size:1.05rem;color:#e6dcff}}
.stat-row{{display:grid;grid-template-columns:minmax(0,1.2fr) 1fr auto;align-items:center;gap:10px;margin:8px 0;font-size:.9rem}}
.stat-row span{{overflow:hidden;text-overflow:ellipsis;white-space:nowrap}}
.bar{{height:6px;border-radius:99px;background:rgba(255,255,255,.08);overflow:hidden}}.bar i{{display:block;height:100%;background:linear-gradient(90deg,#d1baff,#b6f7c6);border-radius:99px}}
.table-wrap{{overflow-x:auto}}table{{width:100%;border-collapse:collapse;font-size:.9rem}}
th,td{{text-align:left;padding:10px 10px;border-bottom:1px solid rgba(182,168,232,.14);vertical-align:top}}
th{{color:#d1baff;font-size:.82rem;text-transform:uppercase;letter-spacing:.04em}}small,.muted{{color:#9a97b6}}
@media(max-width:900px){{.kpis,.cards{{grid-template-columns:1fr}}}}
</style></head><body><header><a href="/">← Wordspace</a><div style="display:flex;gap:10px;align-items:center"><a href="/ranking">Рейтинг</a><button class="btn" onclick="location.reload()">↻ Обновить</button></div></header>
<main><h1>Админ-аналитика Wordspace</h1><p class="sub">Откуда заходят пользователи, с каких устройств и какие браузеры используют.</p>
<section class="kpis">
<div class="card"><div class="kpi-val">{data["totalVisits"]}</div><div class="kpi-lbl">Всего визитов</div></div>
<div class="card"><div class="kpi-val">{data["uniqueIps"]}</div><div class="kpi-lbl">Уникальных IP</div></div>
<div class="card"><div class="kpi-val">{data["todayVisits"]}</div><div class="kpi-lbl">Визитов за сегодня (UTC)</div></div>
</section>
<section class="cards">
<div class="card"><h2>Источники переходов</h2>{bar_list(data["bySource"], "Пока нет данных")}</div>
<div class="card"><h2>География (страны)</h2>{bar_list(data["byCountry"], "Пока нет данных")}</div>
<div class="card"><h2>Устройства</h2>{bar_list(data["byDevice"], "Пока нет данных")}</div>
<div class="card"><h2>Операционные системы</h2>{bar_list(data["byOs"], "Пока нет данных")}</div>
<div class="card"><h2>Браузеры</h2>{bar_list(data["byBrowser"], "Пока нет данных")}</div>
</section>
<section class="card"><h2>Последние заходы</h2><div class="table-wrap"><table>
<thead><tr><th>Время</th><th>Откуда (Страна / IP)</th><th>Источник перехода</th><th>Устройство · ОС · Браузер</th><th>Игрок</th></tr></thead>
<tbody>{table_body}</tbody></table></div></section></main></body></html>"""


class WordspaceHandler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def log_message(self, format, *args):
        pass

    def _cors_headers(self):
        origin = self.headers.get("Origin")
        headers = {
            "Cache-Control": "no-store",
            "X-Content-Type-Options": "nosniff",
        }
        if origin:
            headers.update({
                "Access-Control-Allow-Origin": origin,
                "Access-Control-Allow-Methods": "GET, POST, PUT, DELETE, OPTIONS",
                "Access-Control-Allow-Headers": "Content-Type, Authorization",
                "Vary": "Origin",
            })
        return headers

    def _send_json(self, data, status=200):
        body = json.dumps(data, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        for k, v in self._cors_headers().items():
            self.send_header(k, v)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        if self.command != "HEAD":
            self.wfile.write(body)

    def _send_bytes(self, data, content_type, status=200, extra_headers=None):
        self.send_response(status)
        self.send_header("Content-Type", content_type)
        self.send_header("X-Content-Type-Options", "nosniff")
        self.send_header("Content-Length", str(len(data)))
        if extra_headers:
            for k, v in extra_headers.items():
                self.send_header(k, v)
        self.end_headers()
        if self.command != "HEAD":
            self.wfile.write(data)

    def _read_small_json(self):
        try:
            length = int(self.headers.get("Content-Length", "0"))
        except ValueError:
            return None
        if length <= 0 or length > 2048:
            return None
        raw = self.rfile.read(length)
        try:
            return json.loads(raw.decode("utf-8"))
        except Exception:
            return None

    def _client_ip(self):
        cf_ip = self.headers.get("CF-Connecting-IP", "").strip()
        if cf_ip:
            return cf_ip
        real_ip = self.headers.get("X-Real-IP", "").strip()
        if real_ip:
            return real_ip
        xff = self.headers.get("X-Forwarded-For", "")
        if xff:
            return xff.split(",")[0].strip()
        return self.client_address[0]

    def _is_admin(self, parsed):
        expected = get_admin_key()
        qs = parse_qs(parsed.query)
        q_key = (qs.get("key") or [""])[0].strip()
        if q_key and hmac.compare_digest(q_key, expected):
            return True, True
        auth = self.headers.get("Authorization", "")
        if auth.startswith("Bearer ") and hmac.compare_digest(auth[7:].strip(), expected):
            return True, False
        cookie_hdr = self.headers.get("Cookie", "")
        if cookie_hdr:
            c = SimpleCookie()
            try:
                c.load(cookie_hdr)
                if "ws_admin" in c and hmac.compare_digest(c["ws_admin"].value, expected):
                    return True, False
            except Exception:
                pass
        return False, bool(q_key)

    def do_OPTIONS(self):
        self.send_response(HTTPStatus.NO_CONTENT)
        for k, v in self._cors_headers().items():
            self.send_header(k, v)
        self.send_header("Content-Length", "0")
        self.end_headers()

    def do_GET(self):
        parsed = urlparse(self.path)
        path = parsed.path

        if path == "/api/version":
            manifest = get_release_manifest()
            self._send_json({"version": SITE_VERSION, "windowsVersion": manifest.get("version", SITE_VERSION + ".0")})
            return

        if path == "/api/leaderboard":
            players = standings()
            self._send_json({"players": players, "total": len(players)})
            return

        if path == "/api/leaderboard/check":
            qs = parse_qs(parsed.query)
            name = clean_name((qs.get("name") or [""])[0])
            exclude_id = ((qs.get("player_id") or [""])[0]).strip()
            if not is_valid_name(name):
                self._send_json({"valid": False, "available": False})
                return
            taken = is_name_taken(name, exclude_id)
            self._send_json({"valid": True, "available": not taken})
            return

        if path == "/ranking":
            html = render_ranking_html(standings()).encode("utf-8")
            self._send_bytes(html, "text/html; charset=utf-8", 200, {"Cache-Control": "no-store"})
            return

        if path == "/admin":
            ok, from_query = self._is_admin(parsed)
            if not ok:
                html = render_admin_login_html(error=from_query).encode("utf-8")
                self._send_bytes(html, "text/html; charset=utf-8", 401 if from_query else 200, {"Cache-Control": "no-store"})
                return
            extra = {"Cache-Control": "no-store"}
            if from_query:
                extra["Set-Cookie"] = f"ws_admin={get_admin_key()}; HttpOnly; SameSite=Lax; Path=/"
            html = render_admin_html(analytics.summary(DB_CONN, db_lock)).encode("utf-8")
            self._send_bytes(html, "text/html; charset=utf-8", 200, extra)
            return

        if path == "/api/admin/visits":
            ok, _ = self._is_admin(parsed)
            if not ok:
                self._send_json({"error": "unauthorized"}, 401)
                return
            self._send_json(analytics.summary(DB_CONN, db_lock))
            return

        if path == "/windows/version":
            manifest = get_release_manifest()
            self._send_bytes(manifest["version"].encode("utf-8"), "text/plain; charset=utf-8", 200, {"Cache-Control": "no-store"})
            return

        if path == "/windows/release.json":
            self._send_json(get_release_manifest())
            return

        m_pin = WIN_PINNED_RE.match(path)
        if path == "/windows/Wordspace.exe" or m_pin:
            manifest = get_release_manifest()
            if m_pin and manifest.get("hash") and m_pin.group(1) != manifest["hash"]:
                self._send_bytes(b"Not found", "text/plain", 404)
                return
            exe_path = os.path.join(RELEASES_DIR, "Wordspace.exe")
            if not os.path.exists(exe_path):
                self._send_bytes(b"Not found", "text/plain", 404)
                return
            size = os.path.getsize(exe_path)
            self.send_response(200)
            self.send_header("Content-Type", "application/octet-stream")
            self.send_header("Content-Length", str(size))
            self.send_header("Content-Disposition", 'attachment; filename="Wordspace.exe"')
            self.send_header("Cache-Control", "no-cache")
            self.end_headers()
            if self.command != "HEAD":
                with open(exe_path, "rb") as f:
                    while True:
                        chunk = f.read(65536)
                        if not chunk:
                            break
                        self.wfile.write(chunk)
            return

        rel_path = "index.html" if path == "/" else path.lstrip("/")
        safe_path = os.path.normpath(os.path.join(DIST_DIR, rel_path))
        if not safe_path.startswith(DIST_DIR) or not os.path.isfile(safe_path):
            self._send_bytes("Страница не найдена".encode("utf-8"), "text/plain; charset=utf-8", 404)
            return

        ext = os.path.splitext(safe_path)[1].lower()
        ctype = MIME_TYPES.get(ext, "application/octet-stream")
        cache = "no-cache" if ext in (".html", ".js", ".css", ".json") else "public, max-age=300"
        with open(safe_path, "rb") as f:
            data = f.read()
        self._send_bytes(data, ctype, 200, {"Cache-Control": cache})

    def do_HEAD(self):
        self.do_GET()

    def do_POST(self):
        self.close_connection = True
        path = urlparse(self.path).path
        if path == "/api/visit":
            data = self._read_small_json()
            analytics.record_visit(
                DB_CONN,
                db_lock,
                self._client_ip(),
                self.headers.get("User-Agent", ""),
                data if isinstance(data, dict) else {},
                self.headers.get("CF-IPCountry", ""),
            )
            self._send_json({"ok": True}, 200)
            return
        if not path.startswith("/api/account/") or self.headers.get_content_type() != "application/json":
            self._send_json({"error": "invalid_request"}, 400)
            return
        data = self._read_small_json()
        if not isinstance(data, dict):
            self._send_json({"error": "invalid_request"}, 400)
            return
        auth = HEX64_RE.fullmatch(self.headers.get("Authorization", ""))
        ip = self.headers.get("X-Forwarded-For", self.client_address[0]).split(",")[-1].strip()
        try:
            if path == "/api/account/avatar":
                result, status = avatars.change(DB_CONN, db_lock, data, auth[1] if auth else "")
                self._send_json(result, status)
                return
            result, status = accounts.handle(path.split("/")[-1], data, auth[1] if auth else "", ip,
                                             DB_CONN, db_lock, clean_name, is_valid_name, is_name_taken)
            if status == 200 and result.get("playerId"):
                with db_lock:
                    result["collection"] = avatars.state(DB_CONN, result["playerId"])
        except (UnicodeError, ValueError):
            result, status = {"error": "invalid_request"}, 400
        self._send_json(result, status)

    def do_PUT(self):
        parsed = urlparse(self.path)
        m = HEX32_RE.match(parsed.path)
        if not m:
            self._send_json({"error": "method_not_allowed"}, 405)
            return
        player_id = m.group(1)
        auth = self.headers.get("Authorization", "")
        tm = HEX64_RE.match(auth)
        if not tm:
            self._send_json({"error": "missing_player_token"}, 401)
            return
        token = tm.group(1)
        token_hash = hashlib.sha256(token.encode("utf-8")).hexdigest()
        score = self._read_small_json()
        if not isinstance(score, dict):
            self._send_json({"error": "invalid_score"}, 400)
            return
        name = clean_name(score.get("name"))
        level = score.get("level")
        points = score.get("points")
        if not is_valid_name(name) or level not in LEVELS or not isinstance(points, int) or isinstance(points, bool) or points < 0 or points > 10000000:
            self._send_json({"error": "invalid_score"}, 400)
            return
        now_ms = int(time.time() * 1000)
        with db_lock, DB_CONN:
            current = DB_CONN.execute("SELECT name,token_hash FROM leaderboard WHERE player_id=?", (player_id,)).fetchone()
            if accounts.registered(DB_CONN, player_id):
                if not accounts.authorized(DB_CONN, player_id, token_hash):
                    self._send_json({"error": "session_expired"}, 401)
                    return
                token_hash = current["token_hash"]
                if score.get("rename") is not True:
                    name = current["name"]
            elif current and current["token_hash"] != token_hash:
                self._send_json({"error": "wrong_player_token"}, 403)
                return
            if is_name_taken(name, player_id):
                self._send_json({"error": "name_taken"}, 409)
                return
            if current and current["name"] != name and score.get("rename") is True:
                if not avatars.rename(DB_CONN, player_id, score.get("renamedBefore")):
                    self._send_json({"error": "insufficient"}, 402)
                    return
            cur = DB_CONN.execute(
                """
                INSERT INTO leaderboard (player_id, token_hash, name, level, points, updated_at)
                VALUES (?, ?, ?, ?, ?, ?)
                ON CONFLICT(player_id) DO UPDATE SET
                    name = excluded.name,
                    level = excluded.level,
                    points = MAX(leaderboard.points, excluded.points),
                    updated_at = CASE WHEN excluded.points > leaderboard.points THEN excluded.updated_at ELSE leaderboard.updated_at END
                WHERE leaderboard.token_hash = excluded.token_hash
                """,
                (player_id, token_hash, name, level, points, now_ms),
            )
            DB_CONN.commit()
            changed = cur.rowcount
            collection = avatars.state(DB_CONN, player_id) if changed else None
        if changed:
            self._send_json({"saved": True, "collection": collection}, 200)
        else:
            self._send_json({"error": "wrong_player_token"}, 403)

    def do_DELETE(self):
        parsed = urlparse(self.path)
        m = HEX32_RE.match(parsed.path)
        if not m:
            self._send_json({"error": "method_not_allowed"}, 405)
            return
        player_id = m.group(1)
        auth = self.headers.get("Authorization", "")
        tm = HEX64_RE.match(auth)
        if not tm:
            self._send_json({"error": "missing_player_token"}, 401)
            return
        token_hash = hashlib.sha256(tm.group(1).encode("utf-8")).hexdigest()
        with db_lock:
            if accounts.registered(DB_CONN, player_id):
                self._send_json({"error": "account_protected"}, 403)
                return
            cur = DB_CONN.execute(
                "DELETE FROM leaderboard WHERE player_id = ? AND token_hash = ?",
                (player_id, token_hash),
            )
            DB_CONN.commit()
            changed = cur.rowcount
        if changed:
            self.send_response(204)
            for k, v in self._cors_headers().items():
                self.send_header(k, v)
            self.send_header("Content-Length", "0")
            self.end_headers()
        else:
            self._send_json({"error": "missing_player"}, 404)


if __name__ == "__main__":
    server = ThreadingHTTPServer(("127.0.0.1", 8001), WordspaceHandler)
    print("Wordspace server listening on 127.0.0.1:8001")
    server.serve_forever()
