"""Cloud progress synchronization across Web and Windows devices."""
import json
import re
import time

LEVEL_ORDER = {"A1": 0, "A2": 1, "B1": 2, "B2": 3, "C1": 4, "C2": 5}
THEMES = {"violet", "ocean", "emerald", "sunset", "rose", "amber", "slate"}
WORD_ID_RE = re.compile(r"^[A-Za-z0-9][A-Za-z0-9_'’/().-]{0,63}$")
TOPIC_ID_RE = re.compile(r"^[A-Za-z0-9_-]{1,48}$")
DATE_RE = re.compile(r"^\d{4}-\d{2}-\d{2}$")


def initialize(db):
    db.execute(
        """
        CREATE TABLE IF NOT EXISTS user_progress (
            player_id TEXT PRIMARY KEY,
            revision INTEGER NOT NULL DEFAULT 0,
            data_json TEXT NOT NULL,
            updated_at INTEGER NOT NULL
        );
        """
    )


def resolve_player(db, token_hash):
    if not token_hash:
        return None
    row = db.execute(
        "SELECT player_id FROM sessions WHERE digest=? AND expires>?",
        (token_hash, int(time.time())),
    ).fetchone()
    return row["player_id"] if row else None


def empty_progress():
    return {
        "words": {},
        "days": {},
        "favorites": [],
        "completedTopics": [],
        "passedExams": [],
        "level": "",
        "maxUnlockedLevel": "",
        "answers": 0,
        "correct": 0,
        "dialogueReplies": 0,
        "dailyGoal": 12,
        "autoSpeak": False,
        "theme": "violet",
        "guideDone": False,
    }


def _clamp_int(value, lo, hi, default=0):
    if isinstance(value, bool) or not isinstance(value, (int, float)):
        return default
    v = int(value)
    return max(lo, min(hi, v))


def sanitize_progress(raw):
    out = empty_progress()
    if not isinstance(raw, dict):
        return out

    words_in = raw.get("words")
    if isinstance(words_in, dict):
        words_out = {}
        for k, v in words_in.items():
            if len(words_out) >= 3500:
                break
            if not isinstance(k, str) or not WORD_ID_RE.fullmatch(k) or not isinstance(v, dict):
                continue
            due = v.get("due")
            due_str = due if isinstance(due, str) and DATE_RE.fullmatch(due) else "1970-01-01"
            words_out[k] = {
                "level": _clamp_int(v.get("level"), 0, 10, 0),
                "due": due_str,
                "difficult": bool(v.get("difficult")),
            }
        out["words"] = words_out

    days_in = raw.get("days")
    if isinstance(days_in, dict):
        days_out = {}
        for k, v in days_in.items():
            if len(days_out) >= 2000:
                break
            if isinstance(k, str) and DATE_RE.fullmatch(k):
                cnt = _clamp_int(v, 0, 10000, 0)
                if cnt > 0:
                    days_out[k] = cnt
        out["days"] = days_out

    def _clean_list(key, regex, limit):
        arr = raw.get(key)
        res = []
        seen = set()
        if isinstance(arr, list):
            for item in arr:
                if len(res) >= limit:
                    break
                if isinstance(item, str) and regex.fullmatch(item) and item not in seen:
                    seen.add(item)
                    res.append(item)
        return res

    out["favorites"] = _clean_list("favorites", WORD_ID_RE, 3500)
    out["completedTopics"] = _clean_list("completedTopics", TOPIC_ID_RE, 500)

    exams_in = raw.get("passedExams")
    if isinstance(exams_in, list):
        seen_ex = set()
        out["passedExams"] = [
            lv for lv in exams_in
            if isinstance(lv, str) and lv in LEVEL_ORDER and not (lv in seen_ex or seen_ex.add(lv))
        ]

    lvl = raw.get("level")
    if isinstance(lvl, str) and lvl in LEVEL_ORDER:
        out["level"] = lvl
    max_lvl = raw.get("maxUnlockedLevel")
    if isinstance(max_lvl, str) and max_lvl in LEVEL_ORDER:
        out["maxUnlockedLevel"] = max_lvl

    out["answers"] = _clamp_int(raw.get("answers"), 0, 10_000_000, 0)
    out["correct"] = _clamp_int(raw.get("correct"), 0, 10_000_000, 0)
    out["dialogueReplies"] = _clamp_int(raw.get("dialogueReplies"), 0, 10_000_000, 0)
    out["dailyGoal"] = _clamp_int(raw.get("dailyGoal"), 3, 100, 12)
    out["autoSpeak"] = bool(raw.get("autoSpeak"))
    theme = raw.get("theme")
    out["theme"] = theme if isinstance(theme, str) and theme in THEMES else "violet"
    out["guideDone"] = bool(raw.get("guideDone"))
    return out


def _higher_level(a, b):
    ra = LEVEL_ORDER.get(a, -1)
    rb = LEVEL_ORDER.get(b, -1)
    if ra >= rb:
        return a if ra >= 0 else ""
    return b if rb >= 0 else ""


def _union_lists(a, b, limit):
    out = []
    seen = set()
    for item in (a or []) + (b or []):
        if len(out) >= limit:
            break
        if item not in seen:
            seen.add(item)
            out.append(item)
    return out


def merge_progress(server_data, client_data, exact_base=False):
    if exact_base:
        merged = dict(client_data)
        merged["passedExams"] = _union_lists(server_data.get("passedExams"), client_data.get("passedExams"), 12)
        if server_data.get("dialogueReplies", 0) > merged.get("dialogueReplies", 0):
            merged["dialogueReplies"] = server_data["dialogueReplies"]
        if server_data.get("guideDone"):
            merged["guideDone"] = True
        return merged

    merged = empty_progress()

    # Words: union, preferring higher mastery level then newer due date
    words = dict(server_data.get("words") or {})
    for wid, cw in (client_data.get("words") or {}).items():
        if len(words) >= 3500 and wid not in words:
            continue
        sw = words.get(wid)
        if not sw:
            words[wid] = cw
            continue
        if cw["level"] > sw["level"] or (cw["level"] == sw["level"] and cw["due"] > sw["due"]):
            words[wid] = cw
        elif cw["level"] == sw["level"] and cw["due"] == sw["due"] and not cw["difficult"]:
            words[wid] = cw
    merged["words"] = words

    days = dict(server_data.get("days") or {})
    for dk, cnt in (client_data.get("days") or {}).items():
        if len(days) >= 2000 and dk not in days:
            continue
        days[dk] = max(days.get(dk, 0), cnt)
    merged["days"] = days

    merged["favorites"] = _union_lists(server_data.get("favorites"), client_data.get("favorites"), 3500)
    merged["completedTopics"] = _union_lists(server_data.get("completedTopics"), client_data.get("completedTopics"), 500)
    merged["passedExams"] = _union_lists(server_data.get("passedExams"), client_data.get("passedExams"), 12)

    merged["level"] = _higher_level(server_data.get("level", ""), client_data.get("level", ""))
    merged["maxUnlockedLevel"] = _higher_level(
        server_data.get("maxUnlockedLevel", ""),
        _higher_level(client_data.get("maxUnlockedLevel", ""), merged["level"]),
    )

    merged["answers"] = max(server_data.get("answers", 0), client_data.get("answers", 0))
    merged["correct"] = max(server_data.get("correct", 0), client_data.get("correct", 0))
    merged["dialogueReplies"] = max(server_data.get("dialogueReplies", 0), client_data.get("dialogueReplies", 0))

    merged["dailyGoal"] = server_data.get("dailyGoal") or client_data.get("dailyGoal", 12)
    merged["autoSpeak"] = bool(server_data.get("autoSpeak")) or bool(client_data.get("autoSpeak"))
    merged["theme"] = server_data.get("theme") or client_data.get("theme", "violet")
    merged["guideDone"] = bool(server_data.get("guideDone")) or bool(client_data.get("guideDone"))
    return merged


def get_progress(db, lock, player_id):
    with lock:
        row = db.execute(
            "SELECT revision, data_json, updated_at FROM user_progress WHERE player_id=?",
            (player_id,),
        ).fetchone()
    if not row:
        return {"revision": 0, "updatedAt": 0, "progress": empty_progress()}
    try:
        parsed = sanitize_progress(json.loads(row["data_json"]))
    except Exception:
        parsed = empty_progress()
    return {"revision": row["revision"], "updatedAt": row["updated_at"], "progress": parsed}


def put_progress(db, lock, player_id, body):
    if not isinstance(body, dict) or not isinstance(body.get("progress"), dict):
        return {"error": "invalid_progress"}, 400
    base_rev = _clamp_int(body.get("baseRevision"), 0, 10_000_000, 0)
    incoming = sanitize_progress(body.get("progress"))
    now_ms = int(time.time() * 1000)

    with lock, db:
        row = db.execute(
            "SELECT revision, data_json FROM user_progress WHERE player_id=?",
            (player_id,),
        ).fetchone()
        if row:
            server_rev = int(row["revision"])
            try:
                server_data = sanitize_progress(json.loads(row["data_json"]))
            except Exception:
                server_data = empty_progress()
            merged = merge_progress(server_data, incoming, exact_base=(base_rev == server_rev))
            new_rev = server_rev + 1
        else:
            merged = incoming
            new_rev = 1

        encoded = json.dumps(merged, ensure_ascii=False, separators=(",", ":"))
        db.execute(
            """
            INSERT INTO user_progress (player_id, revision, data_json, updated_at)
            VALUES (?, ?, ?, ?)
            ON CONFLICT(player_id) DO UPDATE SET
                revision = excluded.revision,
                data_json = excluded.data_json,
                updated_at = excluded.updated_at
            """,
            (player_id, new_rev, encoded, now_ms),
        )
        db.commit()
    return {"revision": new_rev, "updatedAt": now_ms, "progress": merged}, 200
