from datetime import datetime, timezone
import unittest

from main import render, update_readme


class ProgressBarTests(unittest.TestCase):
    def test_render_zero_half_full(self):
        now = datetime(2026, 1, 1, tzinfo=timezone.utc)
        self.assertEqual(render(0.0, now).count("█"), 0)
        self.assertEqual(render(0.5, now).count("█"), 15)
        self.assertEqual(render(1.0, now).count("█"), 30)

    def test_preserves_content_outside_markers(self):
        result = update_readme(
            "before\n<!-- PROGRESS:START -->\nold\n<!-- PROGRESS:END -->\nafter\n",
            "new",
        )
        self.assertTrue(result.startswith("before\n"))
        self.assertTrue(result.endswith("after\n"))
        self.assertIn("<!-- PROGRESS:START -->\nnew\n<!-- PROGRESS:END -->", result)
