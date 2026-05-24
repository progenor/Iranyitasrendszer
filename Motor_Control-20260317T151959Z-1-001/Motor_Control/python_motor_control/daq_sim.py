"""Simulated DAQ backend for development without hardware."""
import threading
import time

class SimDAQ:
    def __init__(self):
        self._counter = 0
        self._lock = threading.Lock()
        self._running = False
        self._dir_bit = 0
        self._analog = 0.0

    def start(self):
        self._running = True
        self._thread = threading.Thread(target=self._run, daemon=True)
        self._thread.start()

    def _run(self):
        # increment counter at simulated speed (counts per second)
        last = time.perf_counter()
        speed_cps = 1000
        while self._running:
            now = time.perf_counter()
            dt = now - last
            last = now
            inc = int(speed_cps * dt)
            with self._lock:
                self._counter += inc
            time.sleep(0.005)

    def stop(self):
        self._running = False

    def read_counter(self) -> int:
        with self._lock:
            return int(self._counter)

    def read_digital_port(self) -> int:
        return self._dir_bit

    def write_analog(self, voltage: float):
        self._analog = voltage

    def write_digital(self, port_byte: int):
        # store direction bit (LSB)
        self._dir_bit = port_byte & 0x01
