"""Motor control loop ported from Form1.cs main algorithm.

This is a functional, simplified port: it computes counts -> frequency -> omega/alpha,
and applies a basic control output to analog and digital channels.
"""
import time
import math
from typing import Optional

class MotorController:
    def __init__(self, daq, timer_factory, interval_ms: float = 10.0):
        self.daq = daq
        self.timer = timer_factory(interval_ms, self._tick)
        self.interval = interval_ms / 1000.0

        # state
        self.Counter_In_k = 0
        self.prev_counter = 0
        self.alpha = 0.0
        self.omega = 0.0
        self.frequency = 0.0
        self.position_offset = 0

        # control params (defaults)
        self.mode = 1
        self.setpoint = 100.0
        self.Kp = 0.01
        self.Ti = 0.0
        self.Td = 0.0
        self.command_volts = 0.0
        self.enabled = True

        # internal controller state matching C# variables
        self.e_n = 0.0
        self.e_n_1 = 0.0
        self.u_n = 0.0
        self.u_n_1 = 0.0

        # outputs
        self.analog_out = 0.0
        self.digital_out = 0

        self.running = False

    def start(self):
        self.daq.start()
        self.running = True
        self.prev_counter = self.daq.read_counter()
        self.timer.start()

    def stop(self):
        self.timer.stop()
        self.running = False
        try:
            self.daq.write_analog(0.0)
            self.daq.write_digital(0)
        except Exception:
            pass
        self.daq.stop()

    def reset_position(self):
        self.position_offset = self.daq.read_counter()

    def _tick(self):
        # read counter and compute delta (handle wrap similar to C#)
        try:
            c = self.daq.read_counter()
        except Exception:
            return

        if c >= self.prev_counter:
            delta_count = c - self.prev_counter
        else:
            # counter wrap
            delta_count = c + (2**32 - 1 - self.prev_counter)
        self.prev_counter = c

        # Delta_t — use configured interval as measurement (timer), but protect zero
        dt = max(self.interval, 1e-6)

        # frequency (counts per second)
        self.frequency = delta_count / dt

        # --- DIRECTION ---
        try:
            dir_bit = self.daq.read_digital_port() & 0x01
        except Exception:
            dir_bit = 1
        sign = 1 if dir_bit == 1 else -1

        # --- VELOCITY ---
        N = 500
        self.omega = sign * (360.0 / N) * self.frequency
        self.omega = self.omega / 18.0

        # --- POSITION (trapezoidal integration) ---
        self.alpha = self.alpha + (dt / 2.0) * (self.omega + getattr(self, 'omega_prev', 0.0))
        self.omega_prev = self.omega

        # --- CONTROLLER MODES ---
        if self.mode == 1:
            # Manual command mode
            commandVolts = self.command_volts
            direction = commandVolts < 0
            absVoltage = abs(commandVolts)
            if absVoltage > 10.0:
                absVoltage = 10.0

            isEnabled = self.enabled
            digitalData = 0
            if isEnabled:
                digitalData |= 1
            if direction:
                digitalData |= 2

            try:
                self.daq.write_digital(digitalData)
                self.daq.write_analog(absVoltage)
            except Exception:
                pass

            self.analog_out = absVoltage
            self.digital_out = digitalData

        elif self.mode == 2:
            # Velocity PI-like controller (C# implementation)
            kp = self.Kp
            ti = self.Ti
            vref = self.setpoint

            # Error
            self.e_n_1 = self.e_n
            self.e_n = vref - self.omega

            integralPart = 0.0
            if ti > 0.0:
                integralPart = (dt * self.e_n) / ti

            self.u_n = self.u_n_1 + kp * (self.e_n - self.e_n_1 + integralPart)

            # limit
            if self.u_n > 10.0:
                self.u_n = 10.0
            if self.u_n < -10.0:
                self.u_n = -10.0
            self.u_n_1 = self.u_n
            control = self.u_n

            direction = control < 0
            absVoltage = abs(control)

            isEnabled = self.enabled
            digitalData = 0
            if isEnabled:
                digitalData |= 1
            if direction:
                digitalData |= 2

            try:
                self.daq.write_digital(digitalData)
                self.daq.write_analog(absVoltage)
            except Exception:
                pass

            self.analog_out = absVoltage
            self.digital_out = digitalData

        elif self.mode == 3:
            # Position PD-like controller (C# implementation)
            kp = self.Kp
            td = self.Td
            pref = self.setpoint

            self.e_n_1 = self.e_n
            self.e_n = pref - self.alpha

            ts = dt
            if ts <= 0.0:
                ts = 0.01

            self.u_n = kp * (1.0 + td / ts) * self.e_n - kp * (td / ts) * self.e_n_1

            omega_offset = 1.0
            if self.u_n > 0.0:
                self.u_n += omega_offset
            elif self.u_n < 0.0:
                self.u_n -= omega_offset

            if self.u_n > 10.0:
                self.u_n = 10.0
            if self.u_n < -10.0:
                self.u_n = -10.0
            self.u_n_1 = self.u_n
            control = self.u_n

            direction = control < 0
            absVoltage = abs(control)

            isEnabled = self.enabled
            digitalData = 0
            if isEnabled:
                digitalData |= 1
            if direction:
                digitalData |= 2

            try:
                self.daq.write_digital(digitalData)
                self.daq.write_analog(absVoltage)
            except Exception:
                pass

            self.analog_out = absVoltage
            self.digital_out = digitalData
