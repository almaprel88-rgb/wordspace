import sqlite3
import threading
import unittest
import analytics


class AnalyticsTests(unittest.TestCase):
    def setUp(self):
        self.db = sqlite3.connect(":memory:", check_same_thread=False)
        self.db.row_factory = sqlite3.Row
        self.lock = threading.RLock()
        analytics.initialize(self.db)

    def tearDown(self):
        self.db.close()

    def test_parse_user_agent(self):
        self.assertEqual(
            analytics.parse_user_agent("Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1"),
            ("Телефон", "iOS", "Safari"),
        )
        self.assertEqual(
            analytics.parse_user_agent("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36 Edg/125.0.0.0"),
            ("Компьютер", "Windows", "Edge"),
        )
        self.assertEqual(
            analytics.parse_user_agent("Mozilla/5.0 (iPad; CPU OS 16_0 like Mac OS X) AppleWebKit/605.1.15 Mobile/15E148 Safari/604.1"),
            ("Планшет", "iOS", "Safari"),
        )

    def test_extract_source(self):
        self.assertEqual(analytics.extract_source("https://t.me/channel", "", ""), "Telegram")
        self.assertEqual(analytics.extract_source("https://www.google.com/search?q=wordspace", "", ""), "Google")
        self.assertEqual(analytics.extract_source("", "https://almaprel88-rgb.github.io/wordspace/", ""), "Прямой вход (GitHub Pages)")
        self.assertEqual(analytics.extract_source("https://example.org/post", "", "promo"), "promo")

    def test_record_and_summary_dedup(self):
        ua_mob = "Mozilla/5.0 (Linux; Android 14; Pixel 8) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/124.0.0.0 Mobile Safari/537.36"
        analytics.record_visit(
            self.db, self.lock, "1.2.3.4", ua_mob,
            {"referrer": "https://t.me/wordspace", "screen": "390x844", "playerName": "Alex"},
            cf_country="RU", trigger_geo=False, notify_tg=False,
        )
        # Rapid repeat from same IP+device+source should deduplicate
        analytics.record_visit(
            self.db, self.lock, "1.2.3.4", ua_mob,
            {"referrer": "https://t.me/wordspace", "screen": "390x844", "playerName": "Alex"},
            cf_country="RU", trigger_geo=False, notify_tg=False,
        )
        analytics.record_visit(
            self.db, self.lock, "127.0.0.1", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/125.0",
            {"pageUrl": "https://almaprel88-rgb.github.io/wordspace/"},
            trigger_geo=False, notify_tg=False,
        )
        s = analytics.summary(self.db, self.lock)
        self.assertEqual(s["totalVisits"], 2)
        self.assertEqual(s["uniqueIps"], 2)
        self.assertEqual(s["recent"][0]["country"], "Локальная сеть")
        self.assertEqual(s["recent"][1]["source"], "Telegram")
        self.assertEqual(s["recent"][1]["device_type"], "Телефон")
        self.assertEqual(s["recent"][1]["os"], "Android")
        msg = analytics.format_visit_message(s["recent"][1])
        self.assertIn("Telegram", msg)
        self.assertIn("Alex", msg)
        self.assertIn("Всего визитов: 2", analytics.format_stats_message(s))
        self.assertIn("Последние заходы", analytics.format_last_message(s))


if __name__ == "__main__":
    unittest.main()
