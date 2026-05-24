using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

using MccDaq;

namespace Temperature_Control
{
    public partial class Temperature_Control_Form : Form
    {
        Series temperatureSeries, controlSeries;

        const uint max_chart_axis_X = 100;

        Random rand = new Random();

        MccDaq.MccBoard DaqBoard = new MccDaq.MccBoard(0);

        uint pwmCounter = 0;
        int pwmWidth = 0;
        double u = 0;
        double u_tmp = 0;
        double T_sec = 10;
        double ref_time = 0;
        short dout = 0;

        double[] error = new double[2];
        double[] uvector = new double[2];

        public Temperature_Control_Form()
        {
            InitializeComponent();

            MaximumSize = new Size(Screen.PrimaryScreen.WorkingArea.Width, this.Height);
            MinimumSize = new Size(0, this.Height);
        }

        private void Temperature_Control_Form_Load(object sender, EventArgs ea)
        {
            Temperature_chart.Titles.Add("Controlled temperature");
            Temperature_chart.ChartAreas[0].AxisX.Title = "Time (s)";
            Temperature_chart.ChartAreas[0].AxisY.Title = "Temperature (°C)";
            Temperature_chart.ChartAreas[0].AxisY.Minimum = 0;
            Temperature_chart.ChartAreas[0].AxisY.Maximum = 100;

            Temperature_chart.Series.Clear();

            temperatureSeries = Temperature_chart.Series.Add("Temperature");
            temperatureSeries.ChartType = SeriesChartType.FastLine;
            temperatureSeries.Color = Color.ForestGreen;

            ControlSignal_chart.Titles.Add("Control Signal");
            ControlSignal_chart.ChartAreas[0].AxisX.Title = "Time (s)";
            ControlSignal_chart.ChartAreas[0].AxisY.Title = "Control Signal";
            ControlSignal_chart.ChartAreas[0].AxisY.Minimum = -100;
            ControlSignal_chart.ChartAreas[0].AxisY.Maximum = 100;

            ControlSignal_chart.Series.Clear();

            controlSeries = ControlSignal_chart.Series.Add("Control");
            controlSeries.ChartType = SeriesChartType.FastLine;
            controlSeries.Color = Color.Red;

            controlTimer.Interval = 1000; // ms
            controlTimer.Start();

            pwmTimer.Interval = 10;
            pwmTimer.Start();

            DaqBoard.DConfigPort(DigitalPortType.FirstPortA, DigitalPortDirection.DigitalOut);
        }

        private void controlTimer_Tick(object sender, EventArgs ea)
        {
            // AD Conversion
            short ain_AD;
            DaqBoard.AIn(0, Range.Bip10Volts, out ain_AD);
            AD_textBox.Text = ain_AD.ToString();

            // Temperature Calibration 
            //TODO: write calibration method
            double u2 = (20 / 4095.0) * (ain_AD - 2048.5);     // feszültség
            //double Tk = 100 * u - 273;                                // Celsius

            //double Tk_1 = 0;
            //double Tk_2 = 0;

            double temp_k = 100 * u2 - 273;
            // 3-pontos átlag szűrés
            //double T = (Tk + Tk_1 + Tk_2) / 3;


            //Tk_2 = Tk_1;
            //Tk_1 = Tk;

            Temperature_chart.ChartAreas[0].AxisX.Title = u.ToString("F");//Nem kötelező ezt kiirni.


            //Automatanak a variablek
            double e = 0;//Error

            double reference = 0;

            // Manual Control
            if (Manual_radioButton.Checked)
            {
                short dout = 0;

                if (Heat_checkBox.Checked)
                {
                    dout += 1;
                }
                if (Cool_checkBox.Checked)
                {
                    dout += 2;
                }

                DaqBoard.DOut(DigitalPortType.FirstPortA, dout);
            }
            else if (Automat_radioButton.Checked)
            {

                // Read Reference
                // TODO: read the reference from textbox, make sure that it's parsable and parse  it
                if (!double.TryParse(Reference_textBox.Text, out reference))
                {
                    reference = 0; // alapértelmezett referencia, ha nem sikerül olvasni
                }

                // Control Error
                // TODO: calculate the error
                e = reference - temp_k;
                double k_p = 50;
                u = k_p * e;
                //Temperature_chart.ChartAreas[0].AxisX.Title = u.ToString("F");//Nem kötelező ezt kiirni.
                ControlError_textBox.Text = e.ToString("F2");
                
                if (u > 100)
                {
                    u = 100;
                }
                else if (u < -100)
                {
                    u = -100;
                }
                /*
                if (u_tmp > 0)
                {
                    if (u_tmp > pwmCounter)
                    {
                        dout = 0x01;
                    }
                    else
                        dout = 0;
                }
                else if (u_tmp < 0)
                {
                    if (-u_tmp > pwmCounter)
                    {
                        dout = 0x02;
                    }
                    else
                        dout = 0;
                }
                else
                    dout = 0;

                DaqBoard.DOut(DigitalPortType.FirstPortA, dout);
                */

                // ON-OFF Control
                // TODO: implement the on-off control logic
                //short dout = 0;
                //if (e > 0)  // fűtés szükséges
                //{
                //dout = 0x01;
                //ControlSignal_textBox.Text = "Heating";
                //}
                //else if (e < 0) // hűtés szükséges
                //{
                //dout = 0x02;
                //ControlSignal_textBox.Text = "Cooling";
                //}
                //else
                //{
                //dout = 0;
                //ControlSignal_textBox.Text = "Idle";
                //}

                //DaqBoard.DOut(DigitalPortType.FirstPortA, dout);
            }
            //else
            //{
            //DaqBoard.DOut(DigitalPortType.FirstPortA, 0);
            //Heat_checkBox.Checked = false;
            //Cool_checkBox.Checked = false;

            //}


            if (temperatureSeries.Points.Count > max_chart_axis_X)
                temperatureSeries.Points.RemoveAt(0);
            temperatureSeries.Points.Add(temp_k);

            if (controlSeries.Points.Count > max_chart_axis_X)
                controlSeries.Points.RemoveAt(0);
            controlSeries.Points.Add(u);

            Temperature_chart.ResetAutoValues();
            ControlSignal_chart.ResetAutoValues();
        }

        private void Temperature_Control_Form_FormClosed(object sender, FormClosedEventArgs ea)
        {
            DaqBoard.DOut(DigitalPortType.FirstPortA, 0);
        }

        private void pwmTimer_Tick(object sender, EventArgs e)
        {
            if (Automat_radioButton.Checked)
            {
                pwmCounter++;
                if (pwmCounter == 100)
                {
                    pwmCounter = 0;
                    u_tmp = u;
                }
                
                if (u_tmp > 0)
                {
                    if (u_tmp > pwmCounter)
                    {
                        dout = 0x01;
                    }
                    else
                        dout = 0;
                }
                else if (u_tmp < 0)
                {
                    if (-u_tmp > pwmCounter)
                    {
                        dout = 0x02;
                    }
                    else
                        dout = 0;
                }
                else
                    dout = 0;
                
            }
            DaqBoard.DOut(DigitalPortType.FirstPortA, dout);
        }
    }
}
