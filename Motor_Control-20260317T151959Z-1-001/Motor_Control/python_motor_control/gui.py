"""Minimal PyQt GUI for the MotorController."""
import sys
from PyQt5 import QtWidgets, QtCore

class MainWindow(QtWidgets.QWidget):
    def __init__(self, controller):
        super().__init__()
        self.controller = controller
        self.init_ui()
        self.ui_timer = QtCore.QTimer()
        self.ui_timer.timeout.connect(self.update_ui)
        self.ui_timer.start(200)

    def init_ui(self):
        self.setWindowTitle('Motor Control - Python')
        layout = QtWidgets.QVBoxLayout()

        self.start_btn = QtWidgets.QPushButton('Start')
        self.stop_btn = QtWidgets.QPushButton('Stop')
        self.reset_btn = QtWidgets.QPushButton('Reset Position')

        self.mode_box = QtWidgets.QComboBox()
        self.mode_box.addItems(['Manual', 'Velocity (P)', 'Position (P)'])

        self.setpoint_edit = QtWidgets.QLineEdit('100')
        self.kp_edit = QtWidgets.QLineEdit('0.01')
        self.ti_edit = QtWidgets.QLineEdit('0.0')
        self.td_edit = QtWidgets.QLineEdit('0.0')
        self.command_edit = QtWidgets.QLineEdit('0.0')
        self.enable_check = QtWidgets.QCheckBox('Enable')
        self.enable_check.setChecked(True)
        self.velocity_ref_edit = QtWidgets.QLineEdit('100')
        self.position_ref_edit = QtWidgets.QLineEdit('0.0')

        self.v_label = QtWidgets.QLabel('Voltage: 0.0')
        self.f_label = QtWidgets.QLabel('Frequency: 0.0')
        self.a_label = QtWidgets.QLabel('Position: 0.0')

        btn_layout = QtWidgets.QHBoxLayout()
        btn_layout.addWidget(self.start_btn)
        btn_layout.addWidget(self.stop_btn)
        btn_layout.addWidget(self.reset_btn)

        layout.addLayout(btn_layout)
        layout.addWidget(QtWidgets.QLabel('Mode'))
        layout.addWidget(self.mode_box)
        layout.addWidget(self.enable_check)
        layout.addWidget(QtWidgets.QLabel('Command (Manual Volts)'))
        layout.addWidget(self.command_edit)
        layout.addWidget(QtWidgets.QLabel('Setpoint / Vref / Pref'))
        layout.addWidget(self.setpoint_edit)
        layout.addWidget(QtWidgets.QLabel('Velocity Ref'))
        layout.addWidget(self.velocity_ref_edit)
        layout.addWidget(QtWidgets.QLabel('Position Ref'))
        layout.addWidget(self.position_ref_edit)
        layout.addWidget(QtWidgets.QLabel('Kp'))
        layout.addWidget(self.kp_edit)
        layout.addWidget(QtWidgets.QLabel('Ti (s)'))
        layout.addWidget(self.ti_edit)
        layout.addWidget(QtWidgets.QLabel('Td (s)'))
        layout.addWidget(self.td_edit)
        layout.addWidget(self.v_label)
        layout.addWidget(self.f_label)
        layout.addWidget(self.a_label)

        self.setLayout(layout)

        self.start_btn.clicked.connect(self.on_start)
        self.stop_btn.clicked.connect(self.on_stop)
        self.reset_btn.clicked.connect(self.on_reset)
        self.mode_box.currentIndexChanged.connect(self.on_mode)
        self.setpoint_edit.editingFinished.connect(self.on_setpoint)
        self.kp_edit.editingFinished.connect(self.on_kp)
        self.ti_edit.editingFinished.connect(self.on_ti)
        self.td_edit.editingFinished.connect(self.on_td)
        self.command_edit.editingFinished.connect(self.on_command)
        self.enable_check.stateChanged.connect(self.on_enable)
        self.velocity_ref_edit.editingFinished.connect(self.on_velocity_ref)
        self.position_ref_edit.editingFinished.connect(self.on_position_ref)

    def on_start(self):
        self.controller.start()

    def on_stop(self):
        self.controller.stop()

    def on_reset(self):
        self.controller.reset_position()

    def on_mode(self, idx):
        self.controller.mode = idx + 1

    def on_setpoint(self):
        try:
            v = float(self.setpoint_edit.text())
            self.controller.setpoint = v
        except Exception:
            pass

    def on_velocity_ref(self):
        try:
            v = float(self.velocity_ref_edit.text())
            self.controller.setpoint = v
        except Exception:
            pass

    def on_position_ref(self):
        try:
            v = float(self.position_ref_edit.text())
            self.controller.setpoint = v
        except Exception:
            pass

    def on_kp(self):
        try:
            v = float(self.kp_edit.text())
            self.controller.Kp = v
        except Exception:
            pass

    def on_ti(self):
        try:
            v = float(self.ti_edit.text())
            self.controller.Ti = v
        except Exception:
            pass

    def on_td(self):
        try:
            v = float(self.td_edit.text())
            self.controller.Td = v
        except Exception:
            pass

    def on_command(self):
        try:
            v = float(self.command_edit.text())
            self.controller.command_volts = v
        except Exception:
            pass

    def on_enable(self, state):
        self.controller.enabled = (state == QtCore.Qt.Checked)

    def update_ui(self):
        self.v_label.setText(f'Voltage: {self.controller.analog_out:.3f}')
        self.f_label.setText(f'Frequency: {self.controller.frequency:.2f}')
        self.a_label.setText(f'Position: {self.controller.alpha:.3f}')

def run_gui(controller):
    app = QtWidgets.QApplication(sys.argv)
    w = MainWindow(controller)
    w.show()
    app.exec_()
