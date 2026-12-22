import accounts
import analytics
import avatars
import progress_sync
import base64
import hashlib
import ipaddress
import json
import logging
import os
import re
import sqlite3
import threading
import time
import unicodedata
from http import HTTPStatus
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from logging.handlers import RotatingFileHandler
from urllib.parse import parse_qs, urlparse

BASE_DIR = os.path.dirname(os.path.abspath(__file__))
DIST_DIR = os.path.join(BASE_DIR, "dist")
RELEASES_DIR = os.path.join(BASE_DIR, "releases")
BACKUPS_DIR = os.path.join(BASE_DIR, "backups")
LOGS_DIR = os.path.join(BASE_DIR, "logs")
DB_PATH = os.environ.get("WORDSPACE_DB_PATH") or os.path.join(BASE_DIR, "wordspace.db")
SITE_VERSION = "2.21.14"

MAX_LEADERBOARD_POINTS = 250000
UNLINKED_POINTS_CAP = 1500
LEVELS = {"A1", "A2", "B1", "B2", "C1", "C2"}
NAME_RE = re.compile(r"^[\w \-]{2,24}$", re.UNICODE)
HEX32_RE = re.compile(r"^/api/leaderboard/([0-9a-f]{32})$")
HEX64_RE = re.compile(r"^Bearer ([0-9a-f]{64})$")
WIN_PINNED_RE = re.compile(r"^/windows/files/([a-f0-9]{64})$")
ALLOWED_ORIGINS = {"https://almaprel88-rgb.github.io", "https://wordspace.185-70-184-64.sslip.io"}
LOCAL_ORIGIN_RE = re.compile(r"^http://(?:localhost|127\.0\.0\.1)(?::\d{1,5})?$")
RELEASE_RSA_N_B64 = (
    "w9vmpXdNvP7L71oqSC8-iYbk2TYtPEw3l47_KUrRRZA6bOPxu6YIcbmPUEi9-XgzgvQRY1BsOPYxC_PAYvWXdcbwhvmxveJF20JK1q4x2Nfka7dM5BYW92atdoRZOCpu7ULgPT_UgtsumzOqDmt2bGKVWvcas9J5gp3z50WKphu9RWcl68dmxZ73r55I4l1oVir6Q1LLc5lRul03IHKv6wY2qSyMTOLrlQpH30O5vnfoHWV6k6RWVBaUfUpPYZ1CkY4sde3B4qc0zuoX_dpsWRQRa2brrKgsuj77LratNfow0RE0DIENL0FrsspiuvAnhvHwv2E2LdxutctfJiG4CPAl3eszqHx0rocYHlhXoIqB1zAh6MeET4qg1akg4DtYzJmcmtRl7CEDN54m8ottvkQIlRZDRO3gctpqvCO4EoszDHBl4whaM_pxqzSoPy9jWbrpglOdvoRGPQ5H__WKZG4kDCVUGif7ROdvVkzBd9b_qrHm5I2F0Bws7t5yP89p"
)
RELEASE_RSA_N = int.from_bytes(base64.urlsafe_b64decode(RELEASE_RSA_N_B64 + "=="), "big")
RELEASE_RSA_K = (RELEASE_RSA_N.bit_length() + 7) // 8
SHA256_DER_PREFIX = bytes.fromhex("3031300d060960864801650304020105000420")
MAX_RELEASE_SIZE = 64 * 1024 * 1024
upload_lock = threading.Lock()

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


def setup_logger():
    log = logging.getLogger("wordspace")
    if log.handlers:
        return log
    log.setLevel(logging.INFO)
    fmt = logging.Formatter("%(asctime)s [%(levelname)s] %(message)s")
    try:
        os.makedirs(LOGS_DIR, exist_ok=True)
        fh = RotatingFileHandler(os.path.join(LOGS_DIR, "wordspace.log"), maxBytes=5 * 1024 * 1024, backupCount=4, encoding="utf-8")
        fh.setFormatter(fmt)
        log.addHandler(fh)
    except OSError:
        pass
    sh = logging.StreamHandler()
    sh.setFormatter(fmt)
    log.addHandler(sh)
    return log


logger = setup_logger()
if os.path.exists(os.path.join(BASE_DIR, "tg_config.json")) and not os.environ.get("WORDSPACE_TG_BOT_TOKEN"):
    logger.warning("Telegram token loaded from tg_config.json; move to WORDSPACE_TG_BOT_TOKEN env var for production.")


def backup_database_once():
    os.makedirs(BACKUPS_DIR, exist_ok=True)
    stamp = time.strftime("%Y%m%d-%H%M%S", time.gmtime())
    dest_path = os.path.join(BACKUPS_DIR, f"wordspace-{stamp}.db")
    tmp_path = dest_path + ".tmp"
    with db_lock:
        dst = sqlite3.connect(tmp_path)
        try:
            DB_CONN.backup(dst)
        finally:
            dst.close()
    os.replace(tmp_path, dest_path)
    existing = sorted(f for f in os.listdir(BACKUPS_DIR) if f.startswith("wordspace-") and f.endswith(".db"))
    for old in existing[:-14]:
        try:
            os.remove(os.path.join(BACKUPS_DIR, old))
        except OSError:
            pass
    return dest_path


def start_backup_thread():
    def loop():
        while True:
            try:
                path = backup_database_once()
                logger.info("SQLite backup saved: %s", path)
            except Exception as exc:
                logger.error("SQLite backup failed: %s", exc)
            time.sleep(12 * 3600)

    threading.Thread(target=loop, daemon=True).start()


def get_db():
    conn = sqlite3.connect(DB_PATH, check_same_thread=False)
    conn.row_factory = sqlite3.Row
    return conn


DB_CONN = get_db()
with db_lock:
    DB_CONN.execute("PRAGMA journal_mode=WAL;")
    DB_CONN.execute("PRAGMA busy_timeout=5000;")
    DB_CONN.execute("PRAGMA foreign_keys=ON;")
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
    progress_sync.initialize(DB_CONN)
if os.environ.get("WORDSPACE_DISABLE_BOT", "").strip() != "1":
    analytics.start_telegram_bot(DB_CONN, db_lock, BASE_DIR)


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
        if exclude_player_id:
            row = DB_CONN.execute(
                "SELECT 1 FROM leaderboard WHERE lower(name) = ? AND player_id != ? LIMIT 1",
                (target, exclude_player_id),
            ).fetchone()
        else:
            row = DB_CONN.execute(
                "SELECT 1 FROM leaderboard WHERE lower(name) = ? LIMIT 1",
                (target,),
            ).fetchone()
    return row is not None


def get_release_manifest():
    path = os.path.join(RELEASES_DIR, "release.json")
    if os.path.exists(path):
        try:
            with open(path, "r", encoding="utf-8") as f:
                data = json.load(f)
            if isinstance(data, dict) and "version" in data:
                return data
        except Exception:
            pass
    return {"version": SITE_VERSION + ".0", "hash": "", "size": 0, "signature": ""}


def verify_release_signature(version, size, sha_hex, sig_b64):
    if not re.fullmatch(r"\d{1,5}(?:\.\d{1,5}){3}", version or ""):
        return False
    if not re.fullmatch(r"[a-f0-9]{64}", sha_hex or ""):
        return False
    if not isinstance(size, int) or size <= 0 or size > MAX_RELEASE_SIZE:
        return False
    try:
        sig = base64.b64decode(sig_b64 or "", validate=True)
    except Exception:
        return False
    if len(sig) != RELEASE_RSA_K:
        return False
    payload = f"{version}\n{size}\n{sha_hex}".encode("utf-8")
    digest = hashlib.sha256(payload).digest()
    pad_len = RELEASE_RSA_K - len(SHA256_DER_PREFIX) - len(digest) - 3
    if pad_len < 8:
        return False
    em = b"\x00\x01" + (b"\xff" * pad_len) + b"\x00" + SHA256_DER_PREFIX + digest
    m = pow(int.from_bytes(sig, "big"), 65537, RELEASE_RSA_N)
    return m.to_bytes(RELEASE_RSA_K, "big") == em


def version_tuple(v):
    return tuple(int(p) for p in v.split("."))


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
        index = (player.get("avatar") or 0) - 1
        if index < 0 or index >= 36:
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
<meta name="theme-color" content="#05060c"><title>Общий рейтинг · Wordspace</title>
<style>
*{{box-sizing:border-box}}body{{margin:0;background:#05060c;color:#f6f7ff;font:16px/1.5 "Segoe UI Variable","Segoe UI",system-ui,sans-serif;
background-image:radial-gradient(ellipse 52% 45% at 10% 4%,rgba(106,74,194,.28),transparent 72%),radial-gradient(ellipse 48% 44% at 92% 10%,rgba(44,116,174,.22),transparent 72%);min-height:100vh}}
header{{background:rgba(8,9,18,.84);backdrop-filter:blur(18px);border-bottom:1px solid rgba(206,190,255,.14);padding:18px max(5%,calc((100vw - 880px)/2));display:flex;justify-content:space-between;align-items:center;gap:12px}}
a{{color:#d8c4ff;font-weight:700;text-decoration:none}}a:hover{{text-decoration:underline}}
.refresh-btn{{background:rgba(174,246,200,.12);color:#aef6c8;border:1px solid rgba(174,246,200,.30);border-radius:12px;padding:7px 14px;font:inherit;font-size:.9rem;font-weight:700;cursor:pointer}}
.refresh-btn:hover{{background:rgba(174,246,200,.22)}}
main{{max-width:900px;margin:38px auto 64px;padding:0 20px}}h1{{font-size:clamp(2rem,5.5vw,3.1rem);line-height:1.06;margin:0 0 8px;letter-spacing:-.045em}}
.sub{{color:#a3a6c4;margin:0 0 26px}}
.podium{{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px;align-items:end;margin-bottom:22px}}
.pod{{position:relative;display:grid;justify-items:center;gap:8px;padding:20px 14px;border-radius:22px;background:rgba(14,15,28,.86);border:1px solid rgba(206,190,255,.16);backdrop-filter:blur(16px);text-align:center;animation:rise .45s ease both}}
.pod-1{{padding:26px 14px;border-color:rgba(247,219,144,.55);background:linear-gradient(155deg,rgba(59,45,21,.84),rgba(16,17,30,.94));box-shadow:0 18px 46px rgba(247,212,124,.10)}}
.pod-2{{border-color:rgba(215,224,242,.36);animation-delay:70ms}}.pod-3{{border-color:rgba(245,188,158,.36);animation-delay:140ms}}
.pod-rank{{font-size:.82rem;font-weight:800;padding:3px 10px;border-radius:99px;background:rgba(255,255,255,.07)}}
.pod-1 .pod-rank{{background:rgba(247,219,144,.16);color:#ffe49c}}.pod-2 .pod-rank{{color:#dce6f7}}.pod-3 .pod-rank{{color:#f5bc9e}}
.pod-avatar{{width:56px;height:56px;border-radius:50%;display:grid;place-items:center;font-weight:800;font-size:1.2rem;background:rgba(209,186,255,.12);border:2px solid rgba(209,186,255,.38)}}
.pod-1 .pod-avatar{{width:66px;height:66px;font-size:1.35rem;border-color:#ffd977;color:#ffe49c;background:rgba(247,212,124,.15)}}
.pod strong{{font-size:1.05rem;overflow-wrap:anywhere}}.pod b{{color:#aef6c8;font-size:1.25rem}}
.board,.empty{{background:rgba(13,14,26,.86);border:1px solid rgba(206,190,255,.14);border-radius:22px;padding:10px 18px;backdrop-filter:blur(14px);margin:0}}
.board{{list-style:none}}.board li{{display:grid;grid-template-columns:34px 38px minmax(0,1fr) 52px auto;align-items:center;gap:12px;border-bottom:1px solid rgba(206,190,255,.10);padding:12px 4px;animation:rise .36s ease both}}
.board li:last-child{{border-bottom:0}}.rank{{font-weight:800;color:#8285a8;text-align:center}}
.avatar-mini{{width:36px;height:36px;border-radius:50%;display:grid;place-items:center;font-size:.82rem;font-weight:800;background:rgba(209,186,255,.12);border:1px solid rgba(209,186,255,.26);color:#e6dcff}}
.who{{min-width:0}}.who strong{{display:block;overflow-wrap:anywhere}}
.bar{{height:4px;border-radius:99px;background:rgba(255,255,255,.07);margin-top:5px;overflow:hidden}}.bar i{{display:block;height:100%;background:linear-gradient(90deg,#d8c4ff,#aef6c8);border-radius:99px}}
.lvl{{color:#d8c4ff;background:rgba(36,28,58,.65);border:1px solid rgba(209,186,255,.20);border-radius:8px;padding:2px 8px;text-align:center;font-size:.82rem;font-weight:700}}
.board b{{color:#aef6c8;font-size:1.05rem}}
@keyframes rise{{from{{opacity:0;transform:translateY(10px)}}to{{opacity:1;transform:none}}}}
@media(max-width:620px){{.podium{{grid-template-columns:1fr}}.pod-1{{order:-1}}}}
</style></head><body><header><a href="/">← Wordspace</a><div style="display:flex;gap:12px;align-items:center"><a class="refresh-btn" href="/ranking">↻ Обновить</a><a href="/windows/Wordspace.exe" download>Скачать для Windows</a></div></header><main><h1>Общий рейтинг Wordspace</h1>
<p class="sub">Все игроки Wordspace · Участников: {len(players)}</p>{podium_html}{list_html}</main></body></html>"""


def render_privacy_html():
    return """<!doctype html>
<html lang="ru"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="theme-color" content="#05060c"><title>Политика конфиденциальности · Wordspace</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#05060c;color:#f6f7ff;font:16px/1.6 "Segoe UI Variable","Segoe UI",system-ui,sans-serif;padding:24px}
main{max-width:760px;margin:20px auto;background:rgba(13,14,26,.88);border:1px solid rgba(206,190,255,.15);border-radius:22px;padding:28px}
h1{margin:0 0 12px;font-size:1.85rem}h2{margin:22px 0 8px;font-size:1.15rem;color:#d8c4ff}p,li{color:#a3a6c4}a{color:#aef6c8}
</style></head><body><main>
<p><a href="/">← Вернуться в Wordspace</a></p>
<h1>Политика конфиденциальности Wordspace</h1>
<p>Wordspace хранит минимальный объём данных, необходимый для синхронизации прогресса, рейтинга и защиты аккаунтов.</p>
<h2>1. Данные аккаунта</h2>
<ul><li>Электронная почта (только для входа, привязки профиля и восстановления пароля) и одноразовые коды подтверждения.</li>
<li>Пароль хранится только в виде криптографического хэша (scrypt с уникальной солью) и никогда не сохраняется в открытом виде.</li>
<li>Игровой ник, выбранный уровень (A1–C2), очки и выбранная аватарка для отображения в общем рейтинге.</li></ul>
<h2>2. Технические данные</h2>
<ul><li>На сайте и при обращении к API сервер фиксирует технические параметры визита (IP-адрес, тип устройства/ОС/браузера, реферер и страну/город по IP) для защиты от спама и статистики посещаемости.</li>
<li>Учебный прогресс по словам (карточки, ошибки, избранное, настройки темы) хранится локально на вашем устройстве.</li></ul>
<h2>3. Удаление данных</h2>
<p>Вы можете скрыть локальный профиль из рейтинга или выйти из аккаунта в настройках приложения в любой момент.</p>
</main></body></html>"""


class WordspaceHandler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def setup(self):
        self.request.settimeout(15)
        super().setup()

    def log_message(self, format, *args):
        logger.info("%s - %s", self._client_ip(), format % args)

    def _is_allowed_origin(self, origin):
        return bool(origin and (origin in ALLOWED_ORIGINS or LOCAL_ORIGIN_RE.fullmatch(origin)))

    def _security_headers(self, content_type=""):
        headers = {
            "X-Content-Type-Options": "nosniff",
            "X-Frame-Options": "DENY",
            "Referrer-Policy": "strict-origin-when-cross-origin",
            "Permissions-Policy": "camera=(), microphone=(), geolocation=()",
        }
        if content_type.startswith("text/html"):
            headers["Content-Security-Policy"] = (
                "default-src 'self'; "
                "script-src 'self'; "
                "style-src 'self' 'unsafe-inline'; "
                "img-src 'self' data:; "
                "connect-src 'self' https://wordspace.185-70-184-64.sslip.io; "
                "frame-ancestors 'none'; "
                "base-uri 'self'; "
                "form-action 'self'"
            )
        return headers

    def _cors_headers(self):
        origin = self.headers.get("Origin")
        headers = {
            "Cache-Control": "no-store",
            **self._security_headers(),
        }
        if self._is_allowed_origin(origin):
            headers.update({
                "Access-Control-Allow-Origin": origin,
                "Access-Control-Allow-Methods": "GET, POST, PUT, DELETE, OPTIONS",
                "Access-Control-Allow-Headers": "Content-Type, Authorization",
                "Vary": "Origin",
            })
        return headers

    def _write_safe(self, data):
        try:
            self.wfile.write(data)
        except (BrokenPipeError, ConnectionResetError, TimeoutError, OSError):
            self.close_connection = True

    def _send_json(self, data, status=200):
        body = json.dumps(data, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        for k, v in self._cors_headers().items():
            self.send_header(k, v)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        if self.command != "HEAD":
            self._write_safe(body)

    def _send_bytes(self, data, content_type, status=200, extra_headers=None):
        self.send_response(status)
        self.send_header("Content-Type", content_type)
        for k, v in self._security_headers(content_type).items():
            self.send_header(k, v)
        self.send_header("Content-Length", str(len(data)))
        if extra_headers:
            for k, v in extra_headers.items():
                self.send_header(k, v)
        self.end_headers()
        if self.command != "HEAD":
            self._write_safe(data)

    def _read_json_limit(self, max_bytes=2048):
        try:
            length = int(self.headers.get("Content-Length", "0"))
        except ValueError:
            self.close_connection = True
            return None
        if length <= 0 or length > max_bytes:
            self.close_connection = True
            return None
        raw = self.rfile.read(length)
        try:
            return json.loads(raw.decode("utf-8"))
        except Exception:
            return None

    def _read_small_json(self):
        return self._read_json_limit(2048)

    def _parse_ip(self, raw):
        candidate = (raw or "").strip()
        if not candidate:
            return ""
        try:
            return str(ipaddress.ip_address(candidate))
        except ValueError:
            return ""

    def _client_ip(self):
        if os.environ.get("WORDSPACE_TRUST_CF", "").strip() == "1":
            cf_ip = self._parse_ip(self.headers.get("CF-Connecting-IP"))
            if cf_ip:
                return cf_ip
        real_ip = self._parse_ip(self.headers.get("X-Real-IP"))
        if real_ip:
            return real_ip
        xff = self.headers.get("X-Forwarded-For", "")
        if xff:
            for part in reversed(xff.split(",")):
                parsed = self._parse_ip(part)
                if parsed:
                    return parsed
        return self.client_address[0]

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

        if path == "/api/progress":
            if not accounts.allowed(("progress", self._client_ip()), 90):
                self._send_json({"error": "slow_down"}, 429)
                return
            auth = HEX64_RE.fullmatch(self.headers.get("Authorization", ""))
            if not auth:
                self._send_json({"error": "session_expired"}, 401)
                return
            token_hash = hashlib.sha256(auth[1].encode("utf-8")).hexdigest()
            with db_lock:
                player_id = progress_sync.resolve_player(DB_CONN, token_hash)
            if not player_id:
                self._send_json({"error": "session_expired"}, 401)
                return
            self._send_json(progress_sync.get_progress(DB_CONN, db_lock, player_id))
            return

        if path == "/api/leaderboard/check":
            if not accounts.allowed(("check", self._client_ip()), 90):
                self._send_json({"error": "slow_down"}, 429)
                return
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

        if path == "/privacy":
            html = render_privacy_html().encode("utf-8")
            self._send_bytes(html, "text/html; charset=utf-8", 200, {"Cache-Control": "public, max-age=300"})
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
            self.close_connection = True
            size = os.path.getsize(exe_path)
            self.send_response(200)
            self.send_header("Content-Type", "application/octet-stream")
            self.send_header("Content-Length", str(size))
            self.send_header("Content-Disposition", 'attachment; filename="Wordspace.exe"')
            self.send_header("Cache-Control", "no-cache")
            self.end_headers()
            if self.command != "HEAD":
                try:
                    with open(exe_path, "rb") as f:
                        while True:
                            chunk = f.read(65536)
                            if not chunk:
                                break
                            self.wfile.write(chunk)
                except (BrokenPipeError, ConnectionResetError, TimeoutError, OSError):
                    pass
            return

        rel_path = "index.html" if path == "/" else path.lstrip("/")
        norm_rel = rel_path.replace("\\", "/").lstrip("/")
        parts = [p for p in norm_rel.split("/") if p]
        ext = os.path.splitext(norm_rel)[1].lower()
        if (
            not parts
            or parts[0] in {"server", "releases", "backups", "logs"}
            or any(p.startswith(".") for p in parts)
            or ext in {".py", ".pyc", ".db", ".sqlite", ".bak", ".log", ".tmp"}
        ):
            self._send_bytes("Страница не найдена".encode("utf-8"), "text/plain; charset=utf-8", 404)
            return
        safe_path = os.path.normpath(os.path.join(DIST_DIR, rel_path))
        if os.path.commonpath([os.path.normpath(DIST_DIR), safe_path]) != os.path.normpath(DIST_DIR) or not os.path.isfile(safe_path):
            self._send_bytes("Страница не найдена".encode("utf-8"), "text/plain; charset=utf-8", 404)
            return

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
        ip = self._client_ip()
        if path == "/api/visit":
            if not accounts.allowed(("visit", ip), 30):
                self._send_json({"ok": False}, 429)
                return
            data = self._read_small_json()
            analytics.record_visit(
                DB_CONN,
                db_lock,
                ip,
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
        try:
            if path == "/api/account/avatar":
                if not accounts.allowed(("avatar", ip), 60):
                    self._send_json({"error": "slow_down"}, 429)
                    return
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

    def _handle_windows_upload(self):
        self.close_connection = True
        version = (self.headers.get("X-Version") or "").strip()
        sha_hex = (self.headers.get("X-SHA256") or "").strip().lower()
        signature = (self.headers.get("X-Signature") or "").strip()
        try:
            size = int(self.headers.get("Content-Length", "0"))
        except ValueError:
            self._send_bytes(b"", "text/plain", 400)
            return
        if size <= 0 or size > MAX_RELEASE_SIZE or not re.fullmatch(r"\d{1,5}(?:\.\d{1,5}){3}", version) or not re.fullmatch(r"[a-f0-9]{64}", sha_hex):
            self._send_bytes(b"", "text/plain", 400)
            return
        if not verify_release_signature(version, size, sha_hex, signature):
            self._send_bytes(b"", "text/plain", 403)
            return
        with upload_lock:
            current = get_release_manifest()
            if current.get("version") == version and current.get("hash") == sha_hex:
                self._send_bytes(b"", "text/plain", 204)
                return
            if current.get("version") and re.fullmatch(r"\d{1,5}(?:\.\d{1,5}){3}", current["version"]) and version_tuple(version) <= version_tuple(current["version"]):
                self._send_bytes(b"", "text/plain", 409)
                return
            os.makedirs(RELEASES_DIR, exist_ok=True)
            tmp_exe = os.path.join(RELEASES_DIR, ".Wordspace.exe.tmp")
            tmp_json = os.path.join(RELEASES_DIR, ".release.json.tmp")
            hasher = hashlib.sha256()
            remaining = size
            try:
                self.request.settimeout(60)
                with open(tmp_exe, "wb") as f:
                    while remaining > 0:
                        chunk = self.rfile.read(min(65536, remaining))
                        if not chunk:
                            break
                        f.write(chunk)
                        hasher.update(chunk)
                        remaining -= len(chunk)
                if remaining != 0 or hasher.hexdigest() != sha_hex:
                    if os.path.exists(tmp_exe):
                        os.remove(tmp_exe)
                    self._send_bytes(b"", "text/plain", 422)
                    return
                manifest = {"version": version, "hash": sha_hex, "size": size, "signature": signature}
                with open(tmp_json, "w", encoding="utf-8") as mf:
                    json.dump(manifest, mf)
                os.replace(tmp_exe, os.path.join(RELEASES_DIR, "Wordspace.exe"))
                os.replace(tmp_json, os.path.join(RELEASES_DIR, "release.json"))
            except Exception:
                for p in (tmp_exe, tmp_json):
                    if os.path.exists(p):
                        try:
                            os.remove(p)
                        except OSError:
                            pass
                raise
        self._send_bytes(b"", "text/plain", 204)

    def do_PUT(self):
        self.close_connection = True
        parsed = urlparse(self.path)
        if parsed.path == "/windows/upload":
            self._handle_windows_upload()
            return
        if parsed.path == "/api/progress":
            if not accounts.allowed(("progress", self._client_ip()), 90):
                self._send_json({"error": "slow_down"}, 429)
                return
            auth = HEX64_RE.fullmatch(self.headers.get("Authorization", ""))
            if not auth:
                self._send_json({"error": "session_expired"}, 401)
                return
            token_hash = hashlib.sha256(auth[1].encode("utf-8")).hexdigest()
            with db_lock:
                player_id = progress_sync.resolve_player(DB_CONN, token_hash)
            if not player_id:
                self._send_json({"error": "session_expired"}, 401)
                return
            body = self._read_json_limit(262144)
            if not isinstance(body, dict):
                self._send_json({"error": "invalid_progress"}, 400)
                return
            result, status = progress_sync.put_progress(DB_CONN, db_lock, player_id, body)
            self._send_json(result, status)
            return
        m = HEX32_RE.match(parsed.path)
        if not m:
            self._send_json({"error": "method_not_allowed"}, 405)
            return
        client_ip = self._client_ip()
        if not accounts.allowed(("put", client_ip), 120):
            self._send_json({"error": "slow_down"}, 429)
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
        if not is_valid_name(name) or level not in LEVELS or not isinstance(points, int) or isinstance(points, bool) or points < 0 or points > MAX_LEADERBOARD_POINTS:
            self._send_json({"error": "invalid_score"}, 400)
            return
        now_ms = int(time.time() * 1000)
        requires_account = False
        stored_points = points
        with db_lock, DB_CONN:
            current = DB_CONN.execute("SELECT name,token_hash,points,updated_at FROM leaderboard WHERE player_id=?", (player_id,)).fetchone()
            is_reg = accounts.registered(DB_CONN, player_id)
            if is_reg:
                if not current or not accounts.authorized(DB_CONN, player_id, token_hash):
                    self._send_json({"error": "session_expired"}, 401)
                    return
                token_hash = current["token_hash"]
                if score.get("rename") is not True:
                    name = current["name"]
                elapsed_min = max(0.0, (now_ms - current["updated_at"]) / 60000.0)
                max_allowed = max(current["points"] + 500, min(current["points"] + 5000, int(current["points"] + elapsed_min * 60)))
                if points > max_allowed and points > 2500:
                    logger.warning("Score rate limit rejected for %s: %d -> %d", player_id, current["points"], points)
                    self._send_json({"error": "score_rate_limit"}, 422)
                    return
            else:
                if current and current["token_hash"] != token_hash:
                    self._send_json({"error": "wrong_player_token"}, 403)
                    return
                if not current and not accounts.allowed(("guest_create", client_ip), 12, window=3600):
                    self._send_json({"error": "slow_down"}, 429)
                    return
                if points > UNLINKED_POINTS_CAP:
                    requires_account = True
                    stored_points = max(current["points"] if current else 0, UNLINKED_POINTS_CAP)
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
                (player_id, token_hash, name, level, stored_points, now_ms),
            )
            DB_CONN.commit()
            changed = cur.rowcount
            collection = avatars.state(DB_CONN, player_id) if changed else None
        if changed:
            payload = {"saved": True, "collection": collection}
            if requires_account:
                payload["requiresAccount"] = True
                payload["cappedAt"] = UNLINKED_POINTS_CAP
            self._send_json(payload, 200)
        else:
            self._send_json({"error": "wrong_player_token"}, 403)

    def do_DELETE(self):
        self.close_connection = True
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


class WordspaceHTTPServer(ThreadingHTTPServer):
    daemon_threads = True
    allow_reuse_address = True


if __name__ == "__main__":
    start_backup_thread()
    server = WordspaceHTTPServer(("127.0.0.1", 8001), WordspaceHandler)
    logger.info("Wordspace server listening on 127.0.0.1:8001")
    server.serve_forever()
