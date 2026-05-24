using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PreciseTimer;
using NationalInstruments.DAQmx;


namespace Motor_Control
{
    public partial class Motor_Control_Form : Form
    {
        private mmTimer sTimer;
        //A két kimenet
        AnalogSingleChannelWriter setAOut;
        DigitalSingleChannelWriter setDOut;

        //Meres valtozoi
        UInt32 Counter_In_k = 0;
        UInt32 Counter_In_k_1 = 0;
        UInt32 Delta_Count = 0;
        CounterSingleChannelReader getCIn;

        DateTime t_k, t_k_1 = DateTime.Now;
        double Delta_t = 0;

        DigitalSingleChannelReader getDIn;

        // Számolt ertekek
        double frequency = 0.0;
        double omega = 0.0;
        double omega_prev = 0.0;
        double alpha = 0.0;

        int sampleCounter = 0;
        const int N = 500;

        double e_n = 0.0;
        double e_n_1 = 0.0;
        double u_n = 0.0;
        double u_n_1 = 0.0;

        public Motor_Control_Form()
        {
            InitializeComponent();
        }

        private void Motor_Control_Form_Load(object sender, EventArgs e)
        {
            NationalInstruments.DAQmx.Task DInTask = new NationalInstruments.DAQmx.Task();

            NationalInstruments.DAQmx.Task AOutTask = new NationalInstruments.DAQmx.Task();
            NationalInstruments.DAQmx.Task DOutTask = new NationalInstruments.DAQmx.Task();

            AOutTask.AOChannels.CreateVoltageChannel("Dev1/ao0", "AOut", 0.0, 5.0, AOVoltageUnits.Volts);
            setAOut = new AnalogSingleChannelWriter(AOutTask.Stream);
            //setAOut.WriteSingleSample(bool AutoStart, double AOutVal);

            DOutTask.DOChannels.CreateChannel("Dev1/port0", "DOut", ChannelLineGrouping.OneChannelForAllLines);
            setDOut = new DigitalSingleChannelWriter(DOutTask.Stream);
            //setDOut.WriteSingleSamplePort(bool AutoStart, uint data);

            //Forgatasirany
            DInTask.DIChannels.CreateChannel(
                "Dev1/port1",
                "DIn",
                ChannelLineGrouping.OneChannelForAllLines
            );
            getDIn = new DigitalSingleChannelReader(DInTask.Stream);

            Int32 Dir_Encoder = getDIn.ReadSingleSamplePortByte() & 0x01;


            //Digitalis input, az irany valojaban // Counter
            NationalInstruments.DAQmx.Task CInTask = new NationalInstruments.DAQmx.Task();
            CInTask.CIChannels.CreateCountEdgesChannel("Dev1/ctr0", "CIn", CICountEdgesActiveEdge.Rising, 0, CICountEdgesCountDirection.Up); //Lehet a Falling es Down is
            getCIn = new CounterSingleChannelReader(CInTask.Stream);
            CInTask.Start();

            //Szamlalo register beolvasasa
            getCIn.ReadSingleSampleUInt32();

            KP_trackBar.Scroll += (s, args) => KP_textBox.Text = KP_trackBar.Value.ToString();
            TI_trackBar.Scroll += (s, args) => TI_textBox.Text = TI_trackBar.Value.ToString();
            TD_trackBar.Scroll += (s, args) => TD_textBox.Text = TD_trackBar.Value.ToString();

            KP_textBox.TextChanged += (s, args) => { if (int.TryParse(KP_textBox.Text, out int val) && val >= KP_trackBar.Minimum && val <= KP_trackBar.Maximum) KP_trackBar.Value = val; };
            TI_textBox.TextChanged += (s, args) => { if (int.TryParse(TI_textBox.Text, out int val) && val >= TI_trackBar.Minimum && val <= TI_trackBar.Maximum) TI_trackBar.Value = val; };
            TD_textBox.TextChanged += (s, args) => { if (int.TryParse(TD_textBox.Text, out int val) && val >= TD_trackBar.Minimum && val <= TD_trackBar.Maximum) TD_trackBar.Value = val; };

            KP_textBox.ReadOnly = false;
            TI_textBox.ReadOnly = false;
            TD_textBox.ReadOnly = false;

            KP_textBox.Text = KP_trackBar.Value.ToString();
            TI_textBox.Text = TI_trackBar.Value.ToString();
            TD_textBox.Text = TD_trackBar.Value.ToString();

            sTimer = new mmTimer();
            sTimer.Mode = TimerMode.Periodic;
            sTimer.Resolution = 1;
            sTimer.Period = 10;
            sTimer.Tick += new EventHandler(mmTimer_Tick);
            sTimer.Start();
        }

        private void mmTimer_Tick(object sender, EventArgs e)
        {
            //Eltelt ido merese
            Counter_In_k = getCIn.ReadSingleSampleUInt32();
            if (Counter_In_k_1 <= Counter_In_k)
            {
                Delta_Count = Counter_In_k - Counter_In_k_1;
            }
            else
            {
                Delta_Count = Counter_In_k + (UInt32.MaxValue - Counter_In_k_1);
            }
            Counter_In_k_1 = Counter_In_k;

            //Az eltelt időt visszaszámolhatjuk, ismerve az időzítő periódusát és a ciklusszámot, illetve meg is mérhetjük:
            t_k = DateTime.Now;
            if (t_k_1 != DateTime.MinValue)
            {
                TimeSpan period = t_k - t_k_1;
                Delta_t = period.TotalSeconds;
            }
            t_k_1 = t_k;

            if (Delta_t > 0)
                frequency = Delta_Count / Delta_t;





            // --- IRÁNY ---
            int dir = getDIn.ReadSingleSamplePortByte() & 0x01;
            int sign = (dir == 1) ? 1 : -1;

            // --- SEBESSÉG ---
            omega = sign * (360.0 / N) * frequency;
            omega = omega / 18;
            // --- POZÍCIÓ (trapéz integrálás) ---
            alpha = alpha + (Delta_t / 2.0) * (omega + omega_prev);
            omega_prev = omega;

            // --- KIÍRÁS ---
            sampleCounter++;
            if (sampleCounter % 10 == 0)
            {
                setTextboxVal("Sampling_Period_textBox", Delta_t.ToString("F4"));
                setTextboxVal("Counter_In_textBox", Counter_In_k.ToString());
                setTextboxVal("Frequency_textBox", frequency.ToString("F2"));
                setTextboxVal("Velocity_textBox", omega.ToString("F2"));
                setTextboxVal("Position_textBox", alpha.ToString("F2"));
            }








            int labTrackBarVal;
            getTextboxVal("Select_Lab_trackBar", out labTrackBarVal);

            if (labTrackBarVal == 1)    //Vagy: if (labTrackBarVal == 0)
            {
                string commandText;
                getTextboxVal("Command_textBox", out commandText);

                double commandVolts = 0.0;
                if (!string.IsNullOrEmpty(commandText))
                {
                    double.TryParse(commandText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out commandVolts);
                }

                bool direction = commandVolts < 0;  //Vagy: bool direction = commandVolts >= 0;
                double absVoltage = Math.Abs(commandVolts);

                if (absVoltage > 10.0)
                {
                    absVoltage = 10.0;
                }

                bool isEnabled = false;
                if (Enable_checkBox.InvokeRequired)
                    Enable_checkBox.Invoke(new Action(() => isEnabled = Enable_checkBox.Checked));
                else
                    isEnabled = Enable_checkBox.Checked;

                uint digitalData = 0;
                if (isEnabled) digitalData |= 1;
                if (direction) digitalData |= 2;

                setDOut.WriteSingleSamplePort(true, digitalData);
                setAOut.WriteSingleSample(true, absVoltage);
            }
            else if (labTrackBarVal == 2)
            {
                // 1. Read KP and T_i values
                int kpRaw, tiRaw;
                getTextboxVal("KP_trackBar", out kpRaw);
                getTextboxVal("TI_trackBar", out tiRaw);
                double kp = kpRaw / 1000.0;
                double ti = tiRaw / 1000.0;

                // 2. Read Vref
                string vrefStr;
                getTextboxVal("Velocity_Ref_textBox", out vrefStr);
                double vref = 0.0;
                if (!string.IsNullOrEmpty(vrefStr))
                {
                    double.TryParse(vrefStr.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out vref);
                }

                // 3. Error calculation
                e_n_1 = e_n;
                e_n = vref - omega;

                // 4. Controller calculation
                double integralPart = 0.0;
                if (ti > 0.0)
                {
                    integralPart = (Delta_t * e_n) / ti;
                }

                u_n = u_n_1 + kp * (e_n - e_n_1 + integralPart);

                // 5. Limit the voltage output to [-10, 10]
                if (u_n > 10.0) u_n = 10.0;
                if (u_n < -10.0) u_n = -10.0;
                u_n_1 = u_n;
                double control = u_n;

                // Output to motor
                bool direction = control < 0;
                double absVoltage = Math.Abs(control);

                bool isEnabled = false;
                if (Enable_checkBox.InvokeRequired)
                    Enable_checkBox.Invoke(new Action(() => isEnabled = Enable_checkBox.Checked));
                else
                    isEnabled = Enable_checkBox.Checked;

                uint digitalData = 0;
                if (isEnabled) digitalData |= 1;
                if (direction) digitalData |= 2;

                setDOut.WriteSingleSamplePort(true, digitalData);
                setAOut.WriteSingleSample(true, absVoltage);
            }
            else if (labTrackBarVal == 3)
            {
                // 1. Read KP and TD values
                int kpRaw, tdRaw;
                getTextboxVal("KP_trackBar", out kpRaw);
                getTextboxVal("TD_trackBar", out tdRaw);
                double kp = kpRaw / 1000.0;
                double td = tdRaw / 1000.0;

                // 2. 
                string prefStr;
                getTextboxVal("Position_Ref_textBox", out prefStr);
                double pref = 0.0;
                if (!string.IsNullOrEmpty(prefStr))
                {
                    double.TryParse(prefStr.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out pref);
                }

                // 3. Error 
                e_n_1 = e_n;
                e_n = pref - alpha; // alpha is POS

                // 4. Controller 
                double ts = Delta_t;
                if(ts <=0.0) ts= 0.01; // prevent division by zero
                u_n = kp * (1.0 + td / ts) * e_n - kp * (td / ts) * e_n_1;

                omega = 1.0;
                if (u_n > 0.0) 
                    u_n += omega;
                else if (u_n < 0.0) 
                    u_n -= omega;

                // constrain
                if (u_n > 10.0) u_n = 10.0;
                if (u_n < -10.0) u_n = -10.0;
                u_n_1 = u_n;
                double control = u_n;

                // Output to motor
                bool direction = control < 0;
                double absVoltage = Math.Abs(control);

                bool isEnabled = false;
                if (Enable_checkBox.InvokeRequired)
                    Enable_checkBox.Invoke(new Action(() => isEnabled = Enable_checkBox.Checked));
                else
                    isEnabled = Enable_checkBox.Checked;

                uint digitalData = 0;
                if (isEnabled) digitalData |= 1;
                if (direction) digitalData |= 2;

                setDOut.WriteSingleSamplePort(true, digitalData);
                setAOut.WriteSingleSample(true, absVoltage);
            }
        }

        public void getTextboxVal(string box, out int val)
        {
            if (box.CompareTo("Select_Lab_trackBar") == 0)
                val = (int)Select_Lab_trackBar.Invoke(new Func<int>(() => Select_Lab_trackBar.Value));
            else if (box.CompareTo("KP_trackBar") == 0)
                val = (int)KP_trackBar.Invoke(new Func<int>(() => KP_trackBar.Value));
            else if (box.CompareTo("TD_trackBar") == 0)
                val = (int)TD_trackBar.Invoke(new Func<int>(() => TD_trackBar.Value));
            else if (box.CompareTo("TI_trackBar") == 0)
                val = (int)TI_trackBar.Invoke(new Func<int>(() => TI_trackBar.Value));
            else
                val = 0;

        }

        public void getTextboxVal(string box, out string val)
        {
            if (box.CompareTo("Command_textBox") == 0)
                val = (string)Command_textBox.Invoke(new Func<string>(() => Command_textBox.Text));
            else if (box.CompareTo("Velocity_Ref_textBox") == 0)
                val = (string)Velocity_Ref_textBox.Invoke(new Func<string>(() => Velocity_Ref_textBox.Text));
            else if (box.CompareTo("Position_Ref_textBox") == 0)
                val = (string)Position_Ref_textBox.Invoke(new Func<string>(() => Position_Ref_textBox.Text));
            else
                val = null;
        }

        public void setTextboxVal(string box, string val)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action<string, string>(setTextboxVal), new object[] { box, val });
                return;
            }

            if (box.CompareTo("Sampling_Period_textBox") == 0)
            {
                Sampling_Period_textBox.Text = val;
            }
            if (box.CompareTo("Counter_In_textBox") == 0)
            {
                Counter_In_textBox.Text = val;
            }
            if (box.CompareTo("Frequency_textBox") == 0)
            {
                Frequency_textBox.Text = val;
            }
            if (box.CompareTo("Velocity_textBox") == 0)
            {
                Velocity_textBox.Text = val;
            }
            if (box.CompareTo("Position_textBox") == 0)
            {
                Position_textBox.Text = val;
            }
            if (box.CompareTo("Current_In_textBox") == 0)
            {
                Current_In_textBox.Text = val;
            }
            if (box.CompareTo("KP_textBox") == 0)
            {
                KP_textBox.Text = val;
            }
            if (box.CompareTo("TI_textBox") == 0)
            {
                TI_textBox.Text = val;
            }
            if (box.CompareTo("TD_textBox") == 0)
            {
                TD_textBox.Text = val;
            }
            if (box.CompareTo("Command_textBox") == 0)
            {
                Command_textBox.Text = val;
            }
            if (box.CompareTo("Acceleration_Ref_textBox") == 0)
            {
                Acceleration_Ref_textBox.Text = val;
            }
            if (box.CompareTo("Velocity_Ref_textBox") == 0)
            {
                Velocity_Ref_textBox.Text = val;
            }
            if (box.CompareTo("Position_Ref_textBox") == 0)
            {
                Position_Ref_textBox.Text = val;
            }
        }

        private void Reset_Position_button_Click(object sender, EventArgs e)
        {
            alpha = 0.0;
            e_n = 0.0;
            e_n_1 = 0.0;
        }

        private void Motor_Control_Form_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Motor leállítása
            if (setAOut != null)
                setAOut.WriteSingleSample(true, 0.0);

            if (setDOut != null)
                setDOut.WriteSingleSamplePort(true, 0);

            // Timer leállítása
            if (sTimer != null)
                sTimer.Stop();
        }
    }
}
