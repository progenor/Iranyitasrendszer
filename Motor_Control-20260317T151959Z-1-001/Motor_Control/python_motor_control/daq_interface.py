"""DAQ interface wrapper. Tries to use nidaqmx; can be used with SimDAQ from daq_sim.py for testing.

Implements a minimal API used by the controller:
- start()
- stop()
- read_counter() -> int
- read_digital_port() -> int
- write_analog(voltage: float)
- write_digital(port_byte: int)
"""
from typing import Optional

class NIDAQInterface:
    def __init__(self, device_name: str = "Dev1"):
        try:
            import nidaqmx
            from nidaqmx.constants import Edge
            from nidaqmx.stream_writers import AnalogSingleChannelWriter
            from nidaqmx.stream_readers import CounterSingleChannelReader
        except Exception as e:
            raise RuntimeError("nidaqmx import failed; ensure NI-DAQmx and nidaqmx package are installed") from e

        self.nidaqmx = nidaqmx
        self.device = device_name
        self._ao_task = None
        self._do_task = None
        self._ci_task = None

    def start(self):
        # Create tasks and channels used by the original C# app
        self._ao_task = self.nidaqmx.Task()
        self._ao_task.ao_channels.add_ao_voltage_chan(f"{self.device}/ao0")

        self._do_task = self.nidaqmx.Task()
        # write to whole port (port0) as digital lines
        self._do_task.do_channels.add_do_chan(f"{self.device}/port0", line_grouping=self.nidaqmx.constants.LineGrouping.CHAN_FOR_ALL_LINES)

        self._ci_task = self.nidaqmx.Task()
        # counter that counts edges
        self._ci_task.ci_channels.add_ci_count_edges_chan(f"{self.device}/ctr0")
        self._ci_task.start()

    def stop(self):
        try:
            if self._ci_task:
                self._ci_task.stop()
                self._ci_task.close()
            if self._ao_task:
                self._ao_task.close()
            if self._do_task:
                self._do_task.close()
        except Exception:
            pass

    def read_counter(self) -> int:
        if not self._ci_task:
            raise RuntimeError("CI task not started")
        # return a snapshot by reading the counter value property
        return int(self._ci_task.ci_channels.all_ci_count())

    def read_digital_port(self) -> int:
        if not self._do_task:
            raise RuntimeError("DO task not started")
        # nidaqmx does not provide direct Read on DO task; in real hardware you'd read DI instead
        return 0

    def write_analog(self, voltage: float):
        if not self._ao_task:
            raise RuntimeError("AO task not started")
        writer = self.nidaqmx.stream_writers.AnalogSingleChannelWriter(self._ao_task.out_stream)
        writer.write_one_sample_double(voltage)

    def write_digital(self, port_byte: int):
        if not self._do_task:
            raise RuntimeError("DO task not started")
        # write a single sample to the port
        writer = self.nidaqmx.stream_writers.DigitalSingleChannelWriter(self._do_task.out_stream)
        # writer expects array-like
        writer.write_one_sample_port_byte(port_byte)
