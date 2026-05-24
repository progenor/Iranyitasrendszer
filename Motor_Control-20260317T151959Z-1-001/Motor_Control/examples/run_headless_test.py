"""Headless smoke test using SimDAQ to verify control loop runs without GUI or PyQt."""
import time
import sys
import os

sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '..')))

from python_motor_control.daq_sim import SimDAQ
from python_motor_control.control_loop import MotorController
from python_motor_control.timer import HighResTimer

def timer_factory(interval_ms, cb):
    return HighResTimer(interval_ms, cb)

def main():
    daq = SimDAQ()
    controller = MotorController(daq, timer_factory, interval_ms=10.0)
    controller.Kp = 0.02
    controller.Ti = 0.1
    controller.mode = 2
    controller.setpoint = 50.0

    controller.start()
    start = time.time()
    try:
        while time.time() - start < 2.0:
            print(f"freq={controller.frequency:.1f} omega={controller.omega:.2f} alpha={controller.alpha:.2f} out={controller.analog_out:.3f}")
            time.sleep(0.1)
    finally:
        controller.stop()

if __name__ == '__main__':
    main()
