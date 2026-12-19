"""Email/password accounts for the existing Wordspace leaderboard."""
import hashlib
import hmac
import re
import secrets
import sqlite3
import threading
import time
from collections import OrderedDict

SESSION_SECONDS = 30 * 86400
_slots = threading.BoundedSemaphore(2)
_attempts = OrderedDict()
_lock = threading.Lock()


def initialize(db):
    db.executescript("""
        CREATE TABLE IF NOT EXISTS accounts (
            email TEXT PRIMARY KEY, player_id TEXT UNIQUE NOT NULL,
            salt BLOB NOT NULL, verifier BLOB NOT NULL
        );
        CREATE TABLE IF NOT EXISTS sessions (
            digest TEXT PRIMARY KEY, player_id TEXT NOT NULL, expires INTEGER NOT NULL
        );
        CREATE INDEX IF NOT EXISTS session_expiry ON sessions(expires);
    """)


def allowed(key, limit):
    now = time.monotonic()
    with _lock:
        hits = [v for v in _attempts.pop(key, []) if v > now - 300]
        ok = len(hits) < limit
        if ok:
            hits.append(now)
        _attempts[key] = hits
        if len(_attempts) > 20000:
            _attempts.popitem(last=False)
        return ok


def digest(token):
    return hashlib.sha256(token.encode()).hexdigest()


def authorized(db, player_id, token_hash):
    return db.execute("SELECT 1 FROM sessions WHERE player_id=? AND digest=? AND expires>?",
                      (player_id, token_hash, int(time.time()))).fetchone() is not None


def registered(db, player_id):
    return db.execute("SELECT 1 FROM accounts WHERE player_id=?", (player_id,)).fetchone() is not None


def session(db, player_id):
    now = int(time.time())
    token = secrets.token_hex(32)
    db.execute("DELETE FROM sessions WHERE expires<=?", (now,))
    db.execute("INSERT INTO sessions VALUES (?,?,?)", (digest(token), player_id, now + SESSION_SECONDS))
    profile = db.execute("SELECT name,points,level FROM leaderboard WHERE player_id=?", (player_id,)).fetchone()
    return dict(profile, playerId=player_id, token=token, expires=now + SESSION_SECONDS), 200


def handle(action, data, token, ip, db, lock, clean_name, valid_name, taken):
    if action == "logout":
        with lock, db:
            db.execute("DELETE FROM sessions WHERE digest=?", (digest(token),))
        return {"ok": True}, 200
    if action not in ("login", "register", "link"):
        return {"error": "unknown_action"}, 404
    email, password = data.get("email"), data.get("password")
    email = email.strip().lower() if isinstance(email, str) else ""
    if (len(email) > 254 or not re.fullmatch(r"[a-z0-9.!#$%&'*+/=?^_~{|}-]{1,64}@[a-z0-9-]+(?:\.[a-z0-9-]+)+", email)
            or ".." in email or email.startswith(".") or ".@" in email):
        return {"error": "invalid_email"}, 400
    if not isinstance(password, str) or not 12 <= len(password) <= 128 or not password.strip():
        return {"error": "invalid_password"}, 400
    if not allowed(("ip", ip), 40) or not allowed(("account", email), 10) or not _slots.acquire(False):
        return {"error": "slow_down"}, 429
    try:
        with lock:
            account = db.execute("SELECT * FROM accounts WHERE email=?", (email,)).fetchone()
        salt = account["salt"] if account else secrets.token_bytes(16)
        verifier = hashlib.scrypt(password.encode(), salt=salt, n=2**15, r=8, p=3, maxmem=64*1024*1024)
    finally:
        _slots.release()
    try:
        with lock, db:
            if action == "login":
                if not account or not hmac.compare_digest(account["verifier"], verifier):
                    return {"error": "bad_credentials"}, 401
                return session(db, account["player_id"])
            if account:
                return {"error": "unavailable"}, 409
            if action == "link":
                player_id = data.get("playerId")
                if not isinstance(player_id, str) or not re.fullmatch("[0-9a-f]{32}", player_id):
                    return {"error": "link_failed"}, 403
                player = db.execute("SELECT token_hash FROM leaderboard WHERE player_id=?", (player_id,)).fetchone()
                if not player or not token or registered(db, player_id) or not hmac.compare_digest(player[0], digest(token)):
                    return {"error": "link_failed"}, 403
            else:
                name = clean_name(data.get("name"))
                if not valid_name(name):
                    return {"error": "invalid_name"}, 400
                if taken(name):
                    return {"error": "name_taken"}, 409
                player_id = secrets.token_hex(16)
                db.execute("INSERT INTO leaderboard VALUES (?,?,?,'A1',0,?)",
                           (player_id, digest(secrets.token_hex(32)), name, int(time.time()*1000)))
            db.execute("INSERT INTO accounts VALUES (?,?,?,?)", (email, player_id, salt, verifier))
            return session(db, player_id)
    except sqlite3.IntegrityError:
        return {"error": "unavailable"}, 409
