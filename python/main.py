import os
import sys
from datetime import datetime, timezone
from pathlib import Path

BAR_CAPACITY = 30
START_MARKER = "<!-- PROGRESS:START -->"
END_MARKER = "<!-- PROGRESS:END -->"
WEEKDAYS = ("Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun")
MONTHS = ("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec")


def calculate_progress(now: datetime) -> float:
    now = now.astimezone(timezone.utc)
    start = datetime(now.year, 1, 1, tzinfo=timezone.utc)
    end = datetime(now.year, 12, 31, 23, 59, 59, tzinfo=timezone.utc)
    return max(0.0, min(1.0, (now - start).total_seconds() / (end - start).total_seconds()))


def render(progress: float, now: datetime) -> str:
    progress = max(0.0, min(1.0, progress))
    filled = int(progress * BAR_CAPACITY)
    bar = "█" * filled + "▁" * (BAR_CAPACITY - filled)
    utc_now = now.astimezone(timezone.utc)
    timestamp = (
        f"{WEEKDAYS[utc_now.weekday()]}, {utc_now.day:02d} "
        f"{MONTHS[utc_now.month - 1]} {utc_now.year:04d} "
        f"{utc_now.hour:02d}:{utc_now.minute:02d}:{utc_now.second:02d} GMT"
    )
    return f"{{ {bar} }} {progress * 100:.2f}% — {timestamp}"


def update_readme(existing: str, block: str) -> str:
    generated = f"{START_MARKER}\n{block}\n{END_MARKER}"
    if not existing:
        return f"# Year Progress Bar — Python\n\n{generated}\n"
    start = existing.find(START_MARKER)
    end = existing.find(END_MARKER)
    if start >= 0 and end >= start:
        return existing[:start] + generated + existing[end + len(END_MARKER):]
    return existing.rstrip("\r\n") + f"\n\n{generated}\n"


def main() -> None:
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    target = sys.argv[1] if len(sys.argv) > 1 else os.environ.get("README_PATH", "python/README.md")
    now = datetime.now(timezone.utc)
    block = render(calculate_progress(now), now)
    destination = Path(target)
    destination.parent.mkdir(parents=True, exist_ok=True)
    existing = destination.read_text(encoding="utf-8") if destination.exists() else ""
    destination.write_text(update_readme(existing, block), encoding="utf-8", newline="\n")
    print(block)


if __name__ == "__main__":
    main()
