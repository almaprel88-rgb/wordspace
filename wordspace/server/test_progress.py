import hashlib
import sqlite3
import threading
import unittest

import accounts
import progress_sync


class ProgressSyncTests(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:")
        self.addCleanup(self.db.close)
        self.db.row_factory = sqlite3.Row
        self.lock = threading.RLock()
        self.db.execute("CREATE TABLE leaderboard(player_id PRIMARY KEY, token_hash, name, level, points, updated_at)")
        accounts.initialize(self.db)
        progress_sync.initialize(self.db)
        self.pid = "a" * 32
        self.db.execute("INSERT INTO leaderboard VALUES (?,?, 'Alex','B1',200,0)", (self.pid, "h"))
        self.db.execute("INSERT INTO accounts(email, player_id, salt, verifier, verified) VALUES ('a@example.org',?,1,1,1)", (self.pid,))
        self.session = accounts.session(self.db, self.pid)[0]
        self.token_hash = hashlib.sha256(self.session["token"].encode()).hexdigest()

    def test_resolve_and_empty(self):
        self.assertEqual(progress_sync.resolve_player(self.db, self.token_hash), self.pid)
        self.assertIsNone(progress_sync.resolve_player(self.db, "0" * 64))
        res = progress_sync.get_progress(self.db, self.lock, self.pid)
        self.assertEqual(res["revision"], 0)
        self.assertEqual(res["progress"]["words"], {})

    def test_exact_update_and_conflict_merge(self):
        # Device A uploads initial words
        res1, st1 = progress_sync.put_progress(self.db, self.lock, self.pid, {
            "baseRevision": 0,
            "progress": {
                "words": {
                    "waiter": {"level": 2, "due": "2026-12-23", "difficult": False},
                    "menu": {"level": 1, "due": "2026-12-22", "difficult": False},
                },
                "days": {"2026-12-22": 5},
                "favorites": ["waiter"],
                "completedTopics": ["restaurant_a1"],
                "passedExams": ["A1"],
                "level": "A2",
                "maxUnlockedLevel": "A2",
                "answers": 10,
                "correct": 9,
            },
        })
        self.assertEqual(st1, 200)
        self.assertEqual(res1["revision"], 1)

        # Device A (same revision) drops 'menu' back to level 0 due to mistake and removes favorite
        res2, st2 = progress_sync.put_progress(self.db, self.lock, self.pid, {
            "baseRevision": 1,
            "progress": {
                "words": {
                    "waiter": {"level": 3, "due": "2026-12-29", "difficult": False},
                    "menu": {"level": 0, "due": "2026-12-22", "difficult": True},
                },
                "days": {"2026-12-22": 7},
                "favorites": [],
                "completedTopics": ["restaurant_a1"],
                "passedExams": ["A1"],
                "level": "A2",
                "maxUnlockedLevel": "A2",
                "answers": 12,
                "correct": 10,
            },
        })
        self.assertEqual(st2, 200)
        self.assertEqual(res2["revision"], 2)
        self.assertEqual(res2["progress"]["words"]["menu"]["level"], 0)
        self.assertEqual(res2["progress"]["favorites"], [])

        # Device B had offline revision 0 with a different word 'ticket' and higher level on 'menu'
        res3, st3 = progress_sync.put_progress(self.db, self.lock, self.pid, {
            "baseRevision": 0,
            "progress": {
                "words": {
                    "ticket": {"level": 3, "due": "2026-12-30", "difficult": False},
                    "waiter": {"level": 1, "due": "2026-12-22", "difficult": False},
                },
                "days": {"2026-12-22": 4, "2026-12-21": 3},
                "favorites": ["ticket"],
                "completedTopics": ["travel_a1"],
                "passedExams": ["A1", "A2"],
                "level": "B1",
                "maxUnlockedLevel": "B1",
                "answers": 8,
                "correct": 8,
            },
        })
        self.assertEqual(st3, 200)
        self.assertEqual(res3["revision"], 3)
        p = res3["progress"]
        # Waiter stayed at level 3 (from Device A), ticket added (from Device B)
        self.assertEqual(p["words"]["waiter"]["level"], 3)
        self.assertEqual(p["words"]["ticket"]["level"], 3)
        self.assertEqual(p["days"], {"2026-12-22": 7, "2026-12-21": 3})
        self.assertEqual(set(p["completedTopics"]), {"restaurant_a1", "travel_a1"})
        self.assertEqual(p["passedExams"], ["A1", "A2"])
        self.assertEqual(p["level"], "B1")


if __name__ == "__main__":
    unittest.main()
