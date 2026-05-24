"""Example runner for the Python Motor Controller. Defaults to simulated DAQ."""
import argparse
import sys
import os

sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '..')))

from python_motor_control.daq_sim import SimDAQ
from python_motor_control.control_loop import MotorController
from python_motor_control.timer import HighResTimer
from python_motor_control.gui import run_gui

def timer_factory(interval_ms, cb):
    return HighResTimer(interval_ms, cb)

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--real', action='store_true', help='Use real NI DAQ via nidaqmx')
    args = parser.parse_args()

    if args.real:
        from python_motor_control.daq_interface import NIDAQInterface
        daq = NIDAQInterface()
    else:
        daq = SimDAQ()

    controller = MotorController(daq, timer_factory, interval_ms=10.0)
    run_gui(controller)

if __name__ == '__main__':
    main()
