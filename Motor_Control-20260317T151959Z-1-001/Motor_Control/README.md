# Python port of Motor_Control (NI-DAQmx)

This folder contains a Python reimplementation of the Motor Control app from the original C# project. It supports both a simulated DAQ backend (`SimDAQ`) and a real NI-DAQmx backend via `nidaqmx`.

Quick start (simulated):

```bash
python examples/run_controller.py
```

Quick start (real hardware):

```bash
pip install -r requirements.txt
# Ensure NI-DAQmx drivers are installed and Python bitness matches the driver
python examples/run_controller.py --real
```
