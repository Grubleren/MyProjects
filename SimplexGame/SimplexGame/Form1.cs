using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace SimplexGame
{
    public partial class Form1 : Form
    {
        double[] v;
        double[] o;
        double[,] t;
        public Form1()
        {
            InitializeComponent();
            trackBar1.Maximum = 5000;
            trackBar1.TickFrequency = 1;
            trackBar2.Maximum = 5000;
            trackBar2.TickFrequency = 1;
            trackBar3.Maximum = 5000;
            trackBar3.TickFrequency = 1;
            trackBar4.Maximum = 5000;
            trackBar4.TickFrequency = 1;
            const int l = 4;
            const int tl = 5;
            v = new double[l];
            t = new double[4, tl]
                             {{ 1, 2, 1,  1,  75},
                              { 2, 1, 1,  1,  65},
                              { 1, 1, 1,  2,  70},
                              { 1, 1, 2,  1,  80}};
            o = new double[l] { 2, 2.5, 2,  2.1};


        }

        private void textBox_TextChanged(object sender, KeyEventArgs e)
        {
            string name = ((TextBox)sender).Name;
            int ordinal = int.Parse(name.Substring(name.Length - 1)) - 1;

            if (e.KeyValue != 13)
                return;
            double val;
            try
            {
                val = double.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
            }
            catch { return; }
            double last = v[ordinal];
            v[ordinal] = val;
            double max;
            if (!Constraints(ordinal, out max))
                v[ordinal] = max;
            ((TextBox)sender).Text = v[ordinal].ToString();
            label1.Text = ObjectFunction().ToString("0.000000");
            switch (ordinal)
            {
                case 0:
                    trackBar1.Value = (int)(v[ordinal]*100);
                    break;
                case 1:
                    trackBar2.Value = (int)(v[ordinal]*100);
                    break;
                case 2:
                    trackBar3.Value = (int)(v[ordinal]*100);
                    break;
                case 3:
                    trackBar4.Value = (int)(v[ordinal]*100);
                    break;
            }
        }

        private void trackBar_Scroll(object sender, EventArgs e)
        {
            string name = ((TrackBar)sender).Name;
            int ordinal = int.Parse(name.Substring(name.Length - 1)) - 1;

            double val;
            try
            {
                val = ((TrackBar)sender).Value / 100.0;
            }
            catch { return; }
            double last = v[ordinal];
            v[ordinal] = val;
            double max;
            if (!Constraints(ordinal, out max))
            {
                v[ordinal] = max;
                ((TrackBar)sender).Value = (int)(max * 100);
            }
            label1.Text = ObjectFunction().ToString("0.000000");
            switch (ordinal)
            {
                case 0:
                    textBox1.Text = v[ordinal].ToString("0.00");
                    break;
                case 1:
                    textBox2.Text = v[ordinal].ToString("0.00");
                    break;
                case 2:
                    textBox3.Text = v[ordinal].ToString("0.00");
                    break;
                case 3:
                    textBox4.Text = v[ordinal].ToString("0.00");
                    break;
            }
        }

        bool Constraints(int c, out double max)
        {
            max = 0;
            max = double.MaxValue;
            double[] sum = new double[t.GetLength(0)];
            for (int i = 0; i < t.GetLength(0); i++)
            {
                for (int j = 0; j < t.GetLength(1) - 1; j++)
                    sum[i] += t[i, j] * v[j];
                if (sum[i] > t[i, t.GetLength(1) - 1])
                {
                    double mx = (t[i, t.GetLength(1) - 1] - sum[i] + t[i, c] * v[c]) / t[i, c];
                    if (mx < max)
                        max = mx;
                }
            }

            return max == double.MaxValue ? true : false;

        }

        double ObjectFunction()
        {
            double sum = 0;
            for (int i = 0; i < v.Length; i++)
                sum += o[i] * v[i];
            return sum;
        }

    }
}