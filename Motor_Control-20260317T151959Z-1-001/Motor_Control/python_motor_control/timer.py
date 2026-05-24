"""Simple high-resolution periodic timer using threading and perf_counter with drift correction."""
import threading
import time
from typing import Callable

class HighResTimer:
    def __init__(self, interval_ms: float, callback: Callable):
        self.interval = interval_ms / 1000.0
        self.callback = callback
        self._running = False
        self._thread = None

    def start(self):
        if self._running:
            return
        self._running = True
        self._thread = threading.Thread(target=self._run, daemon=True)
        self._thread.start()

    def _run(self):
        next_t = time.perf_counter()
        while self._running:
            now = time.perf_counter()
            if now >= next_t:
                try:
                    self.callback()
                except Exception:
                    pass
                next_t += self.interval
                # catch up if we're behind
                if now > next_t:
                    next_t = now + self.interval
            time.sleep(min(0.001, max(0, next_t - now)))

    def stop(self):
        self._running = False
