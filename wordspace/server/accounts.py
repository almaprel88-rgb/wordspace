"""Email/password accounts for the existing Wordspace leaderboard."""
import hashlib
import hmac
import json
import logging
import os
import re
import secrets
import smtplib
import sqlite3
import ssl
import threading
import time
import urllib.request
from collections import OrderedDict
from email.message import EmailMessage

SESSION_SECONDS = 30 * 86400
CODE_TTL_SECONDS = 900
_slots = threading.BoundedSemaphore(2)
_attempts = OrderedDict()
_lock = threading.Lock()


def initialize(db):
    db.executescript("""
        CREATE TABLE IF NOT EXISTS accounts (
            email TEXT PRIMARY KEY, player_id TEXT UNIQUE NOT NULL,
            salt BLOB NOT NULL, verifier BLOB NOT NULL,
            verified INTEGER NOT NULL DEFAULT 0
        );
        CREATE TABLE IF NOT EXISTS sessions (
            digest TEXT PRIMARY KEY, player_id TEXT NOT NULL, expires INTEGER NOT NULL
        );
        CREATE TABLE IF NOT EXISTS email_codes (
            email TEXT NOT NULL, purpose TEXT NOT NULL,
            code_hash TEXT NOT NULL, expires INTEGER NOT NULL,
            attempts INTEGER NOT NULL DEFAULT 0,
            PRIMARY KEY(email, purpose)
        );
        CREATE INDEX IF NOT EXISTS session_expiry ON sessions(expires);
    """)
    cols = {r["name"] if isinstance(r, sqlite3.Row) else r[1] for r in db.execute("PRAGMA table_info(accounts)").fetchall()}
    if "verified" not in cols:
        db.execute("ALTER TABLE accounts ADD COLUMN verified INTEGER NOT NULL DEFAULT 0")


def allowed(key, limit, window=300):
    now = time.monotonic()
    with _lock:
        hits = [v for v in _attempts.pop(key, []) if v > now - window]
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
    if not profile:
        return {"error": "unavailable"}, 500
    acct = db.execute("SELECT verified FROM accounts WHERE player_id=?", (player_id,)).fetchone()
    verified = bool(acct["verified"]) if acct else False
    return dict(profile, playerId=player_id, token=token, expires=now + SESSION_SECONDS, verified=verified), 200


def _mail_sender():
    return (os.environ.get("WORDSPACE_MAIL_FROM", "") or os.environ.get("WORDSPACE_SMTP_FROM", "")).strip()


def _webhook_url():
    url = os.environ.get("WORDSPACE_MAIL_WEBHOOK_URL", "").strip()
    return url if url.startswith("https://") else ""


def smtp_configured():
    sender = _mail_sender()
    if _webhook_url():
        return True
    if os.environ.get("WORDSPACE_BREVO_API_KEY", "").strip() and sender:
        return True
    if os.environ.get("WORDSPACE_RESEND_API_KEY", "").strip() and sender:
        return True
    return bool(os.environ.get("WORDSPACE_SMTP_HOST", "").strip() and sender)


def _post_json(url, payload, headers=None):
    data = json.dumps(payload).encode("utf-8")
    req_headers = {"Content-Type": "application/json", "Accept": "application/json", "User-Agent": "Wordspace/1.0"}
    if headers:
        req_headers.update(headers)
    req = urllib.request.Request(url, data=data, headers=req_headers, method="POST")
    ctx = ssl.create_default_context()
    with urllib.request.urlopen(req, timeout=12, context=ctx) as resp:
        if resp.status >= 400:
            raise RuntimeError(f"HTTP {resp.status}")
        return resp.read()


def _send_email(to_addr, subject, body_text):
    webhook = _webhook_url()
    if webhook:
        token = os.environ.get("WORDSPACE_MAIL_WEBHOOK_TOKEN", "").strip()
        raw = _post_json(webhook, {"token": token, "to": to_addr, "subject": subject, "text": body_text})
        try:
            parsed = json.loads(raw.decode("utf-8"))
            if isinstance(parsed, dict) and parsed.get("ok") is False:
                raise RuntimeError(parsed.get("error") or "webhook_rejected")
        except (ValueError, UnicodeDecodeError):
            pass
        return True

    sender = _mail_sender()
    brevo_key = os.environ.get("WORDSPACE_BREVO_API_KEY", "").strip()
    if brevo_key and sender:
        _post_json(
            "https://api.brevo.com/v3/smtp/email",
            {
                "sender": {"name": "Wordspace", "email": sender},
                "to": [{"email": to_addr}],
                "subject": subject,
                "textContent": body_text,
            },
            {"api-key": brevo_key},
        )
        return True

    resend_key = os.environ.get("WORDSPACE_RESEND_API_KEY", "").strip()
    if resend_key and sender:
        _post_json(
            "https://api.resend.com/emails",
            {"from": sender, "to": [to_addr], "subject": subject, "text": body_text},
            {"Authorization": f"Bearer {resend_key}"},
        )
        return True

    host = os.environ.get("WORDSPACE_SMTP_HOST", "").strip()
    if not host or not sender:
        return False
    port = int(os.environ.get("WORDSPACE_SMTP_PORT", "587") or "587")
    user = os.environ.get("WORDSPACE_SMTP_USER", "").strip()
    password = os.environ.get("WORDSPACE_SMTP_PASS", "").strip()
    tls_mode = os.environ.get("WORDSPACE_SMTP_TLS", "").strip().lower()
    msg = EmailMessage()
    msg["From"] = sender
    msg["To"] = to_addr
    msg["Subject"] = subject
    msg.set_content(body_text)
    ctx = ssl.create_default_context()
    if port == 465:
        with smtplib.SMTP_SSL(host, port, timeout=12, context=ctx) as smtp:
            if user:
                smtp.login(user, password)
            smtp.send_message(msg)
    else:
        with smtplib.SMTP(host, port, timeout=12) as smtp:
            if tls_mode not in ("0", "false", "no", "off") and (port != 25 or smtp.has_extn("starttls")):
                smtp.starttls(context=ctx)
            if user:
                smtp.login(user, password)
            smtp.send_message(msg)
    return True


def _valid_email(email):
    email = email.strip().lower() if isinstance(email, str) else ""
    ok = bool(email and len(email) <= 254
              and re.fullmatch(r"[a-z0-9.!#$%&'*+/=?^_~{|}-]{1,64}@[a-z0-9-]+(?:\.[a-z0-9-]+)+", email)
              and ".." not in email and not email.startswith(".") and ".@" not in email)
    return email if ok else ""


def _issue_code(db, email, purpose):
    now = int(time.time())
    code = f"{secrets.randbelow(1000000):06d}"
    code_hash = digest(f"{purpose}:{email}:{code}")
    db.execute("DELETE FROM email_codes WHERE expires<=?", (now,))
    db.execute(
        "INSERT OR REPLACE INTO email_codes(email, purpose, code_hash, expires, attempts) VALUES (?, ?, ?, ?, 0)",
        (email, purpose, code_hash, now + CODE_TTL_SECONDS),
    )
    return code


def _verify_code(db, email, purpose, code, consume=True):
    if not isinstance(code, str) or not re.fullmatch(r"\d{6}", code.strip()):
        return "bad_code"
    now = int(time.time())
    row = db.execute("SELECT code_hash, expires, attempts FROM email_codes WHERE email=? AND purpose=?", (email, purpose)).fetchone()
    if not row or row["expires"] <= now:
        db.execute("DELETE FROM email_codes WHERE email=? AND purpose=?", (email, purpose))
        return "bad_code"
    if row["attempts"] >= 5:
        db.execute("DELETE FROM email_codes WHERE email=? AND purpose=?", (email, purpose))
        return "slow_down"
    expected = digest(f"{purpose}:{email}:{code.strip()}")
    if not hmac.compare_digest(row["code_hash"], expected):
        db.execute("UPDATE email_codes SET attempts=attempts+1 WHERE email=? AND purpose=?", (email, purpose))
        return "bad_code"
    if consume:
        db.execute("DELETE FROM email_codes WHERE email=? AND purpose=?", (email, purpose))
    return None


def handle(action, data, token, ip, db, lock, clean_name, valid_name, taken):
    if action == "logout":
        with lock, db:
            db.execute("DELETE FROM sessions WHERE digest=?", (digest(token),))
        return {"ok": True}, 200
    if action == "send_code":
        email = _valid_email(data.get("email"))
        purpose = data.get("purpose")
        if not email:
            return {"error": "invalid_email"}, 400
        if purpose not in ("verify", "reset"):
            return {"error": "invalid_request"}, 400
        if not allowed(("code_ip", ip), 20) or not allowed(("code_email", email), 5):
            return {"error": "slow_down"}, 429
        if not smtp_configured():
            return {"error": "mail_unavailable"}, 503
        with lock, db:
            account = db.execute("SELECT verified FROM accounts WHERE email=?", (email,)).fetchone()
            if not account:
                return {"ok": True, "delivery": "email"}, 200
            code = _issue_code(db, email, purpose)
        subject = "Wordspace — код подтверждения почты" if purpose == "verify" else "Wordspace — сброс пароля"
        body_text = (f"Твой код для подтверждения почты в Wordspace: {code}\nКод действует 15 минут."
                     if purpose == "verify"
                     else f"Код для сброса пароля в Wordspace: {code}\nКод действует 15 минут. Если это был не ты, просто игнорируй письмо.")
        try:
            _send_email(email, subject, body_text)
        except Exception as exc:
            logging.getLogger("wordspace").warning("SMTP send failed for %s: %s", purpose, exc)
            return {"error": "mail_unavailable"}, 503
        return {"ok": True, "delivery": "email"}, 200
    if action == "verify_email":
        email = _valid_email(data.get("email"))
        if not email:
            return {"error": "invalid_email"}, 400
        if not allowed(("verify_ip", ip), 20) or not allowed(("verify_email", email), 10):
            return {"error": "slow_down"}, 429
        with lock, db:
            err = _verify_code(db, email, "verify", data.get("code"))
            if err:
                return {"error": err}, 429 if err == "slow_down" else 400
            db.execute("UPDATE accounts SET verified=1 WHERE email=?", (email,))
        return {"ok": True, "verified": True}, 200
    if action == "reset_password":
        email = _valid_email(data.get("email"))
        password = data.get("newPassword")
        if not email:
            return {"error": "invalid_email"}, 400
        if not isinstance(password, str) or not 12 <= len(password) <= 128 or not password.strip():
            return {"error": "invalid_password"}, 400
        if not allowed(("reset_ip", ip), 20) or not allowed(("reset_email", email), 10):
            return {"error": "slow_down"}, 429
        with lock, db:
            err = _verify_code(db, email, "reset", data.get("code"), consume=False)
            if err:
                return {"error": err}, 429 if err == "slow_down" else 400
            acct = db.execute("SELECT player_id FROM accounts WHERE email=?", (email,)).fetchone()
            if not acct:
                return {"error": "bad_code"}, 400
        if not _slots.acquire(timeout=3.0):
            return {"error": "slow_down"}, 429
        try:
            salt = secrets.token_bytes(16)
            verifier = hashlib.scrypt(password.encode(), salt=salt, n=2**15, r=8, p=3, maxmem=64*1024*1024)
        finally:
            _slots.release()
        with lock, db:
            err = _verify_code(db, email, "reset", data.get("code"), consume=True)
            if err:
                return {"error": err}, 429 if err == "slow_down" else 400
            acct = db.execute("SELECT player_id FROM accounts WHERE email=?", (email,)).fetchone()
            if not acct:
                return {"error": "bad_code"}, 400
            db.execute("UPDATE accounts SET salt=?, verifier=?, verified=1 WHERE email=?", (salt, verifier, email))
            db.execute("DELETE FROM sessions WHERE player_id=?", (acct["player_id"],))
            return session(db, acct["player_id"])
    if action not in ("login", "register", "link"):
        return {"error": "unknown_action"}, 404
    email = _valid_email(data.get("email"))
    password = data.get("password")
    if not email:
        return {"error": "invalid_email"}, 400
    if not isinstance(password, str) or not 12 <= len(password) <= 128 or not password.strip():
        return {"error": "invalid_password"}, 400
    if action in ("register", "link") and not allowed(("reg_ip", ip), 15, window=3600):
        return {"error": "slow_down"}, 429
    if not allowed(("ip", ip), 40) or not allowed(("account", email), 10) or not _slots.acquire(timeout=3.0):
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
            db.execute("INSERT INTO accounts(email, player_id, salt, verifier, verified) VALUES (?,?,?,?,0)",
                       (email, player_id, salt, verifier))
            return session(db, player_id)
    except sqlite3.IntegrityError:
        return {"error": "unavailable"}, 409
