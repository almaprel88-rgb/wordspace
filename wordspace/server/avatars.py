"""Private trophy wallet. Leaderboard points are lifetime earnings."""
import hmac
import accounts

# Sprite IDs are 1-based, 0 restores initials.
MILESTONES = {1: 25, 2: 100, 3: 300, 4: 600, 5: 1200, 6: 2500,
              13: 0, 14: 50, 15: 150, 16: 450, 17: 900, 18: 1800, 25: 0, 26: 75, 27: 250, 28: 750, 29: 1500, 30: 3000}
PRICES = {7: 100, 8: 200, 9: 350, 10: 500, 11: 800, 12: 1200,
              19: 75, 20: 150, 21: 300, 22: 450, 23: 700, 24: 1000, 31: 125, 32: 250, 33: 400, 34: 650, 35: 950, 36: 1500}


# Keep the original six purchase bits, then allocate six more per sheet.
SHOP_BITS = {item: 1 << bit for bit, item in enumerate(sorted(PRICES), 7)}


def initialize(db):
    db.executescript("""
        CREATE TABLE IF NOT EXISTS collections (
            player_id TEXT PRIMARY KEY, selected INTEGER DEFAULT 0,
            spent INTEGER DEFAULT 0, owned INTEGER DEFAULT 0,
            revision INTEGER DEFAULT 0, renames INTEGER DEFAULT 0
        );
        CREATE TRIGGER IF NOT EXISTS drop_collection AFTER DELETE ON leaderboard
        BEGIN DELETE FROM collections WHERE player_id=OLD.player_id; END;
    """)


def state(db, pid):
    row = db.execute("""SELECT points AS earned, selected, spent, owned, revision, renames
        FROM leaderboard LEFT JOIN collections USING(player_id) WHERE player_id=?""", (pid,)).fetchone()
    if not row:
        return {"earned": 0, "selected": 0, "spent": 0, "owned": 0, "revision": 0, "renames": 0}
    return {key: row[key] or 0 for key in row.keys()}


def rename(db, pid, previous_changes):
    wallet = state(db, pid)
    count = max(wallet['renames'], int(previous_changes is True))
    cost = 100 if count else 0
    if wallet['earned'] - wallet['spent'] < cost:
        return False
    db.execute("INSERT OR IGNORE INTO collections(player_id) VALUES (?)", (pid,))
    db.execute("UPDATE collections SET spent=spent+?,renames=?,revision=revision+1 WHERE player_id=?",
               (cost, count+1, pid))
    return True


def change(db, lock, data, token):
    pid, choice, action = data.get("playerId"), data.get("id"), data.get("action")
    if (not isinstance(pid, str) or type(choice) is not int or (choice != 0 and choice not in MILESTONES and choice not in PRICES)
            or action not in ("equip", "buy") or not token):
        return {"error": "invalid_avatar"}, 400
    with lock, db:
        player = db.execute("SELECT token_hash FROM leaderboard WHERE player_id=?", (pid,)).fetchone()
        digest = accounts.digest(token)
        valid = player and (accounts.authorized(db, pid, digest) if accounts.registered(db, pid)
                            else hmac.compare_digest(player[0], digest))
        if not valid:
            return {"error": "session_expired"}, 401
        wallet = state(db, pid)
        owned = wallet["owned"]
        cost = 0
        if action == "buy":
            if choice not in PRICES:
                return {"error": "invalid_avatar"}, 400
            if not owned & SHOP_BITS[choice]:
                cost = PRICES[choice]
                if wallet["earned"] - wallet["spent"] < cost:
                    return {"error": "insufficient", "collection": wallet}, 409
                owned |= SHOP_BITS[choice]
        elif ((choice in PRICES and not owned & SHOP_BITS[choice])
              or wallet["earned"] < MILESTONES.get(choice, 0)):
            return {"error": "locked", "collection": wallet}, 403
        db.execute("INSERT OR IGNORE INTO collections(player_id) VALUES (?)", (pid,))
        db.execute("""UPDATE collections SET selected=?, owned=?, spent=spent+?, revision=revision+1
                      WHERE player_id=?""", (choice, owned, cost, pid))
        return {"collection": state(db, pid)}, 200
