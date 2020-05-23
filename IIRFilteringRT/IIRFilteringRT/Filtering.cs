using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Drawing;

namespace IIRFilteringRT
{
    public partial class Filtering : Form
    {
        public struct ResonanceSetup
        {
            public float frequency;
            public float Q;
            public float level;
        }

        ResonanceSetup[] setup;
        float[] graph;
        float fs;
        bool startup;

        public Filtering()
        {
            InitializeComponent();
            graph = new float[1000];
            fs = 48000;

            setup = new ResonanceSetup[5];
            startup = true;
            numericUpDown_ValueChanged(numericUpDown1, null);
            numericUpDown_ValueChanged(numericUpDown2, null);
            numericUpDown_ValueChanged(numericUpDown3, null);
            numericUpDown_ValueChanged(numericUpDown4, null);
            numericUpDown_ValueChanged(numericUpDown5, null);
            numericUpDown_ValueChanged(numericUpDown6, null);
            numericUpDown_ValueChanged(numericUpDown7, null);
            numericUpDown_ValueChanged(numericUpDown8, null);
            numericUpDown_ValueChanged(numericUpDown9, null);
            numericUpDown_ValueChanged(numericUpDown10, null);
            numericUpDown_ValueChanged(numericUpDown11, null);
            numericUpDown_ValueChanged(numericUpDown12, null);
            numericUpDown_ValueChanged(numericUpDown13, null);
            numericUpDown_ValueChanged(numericUpDown14, null);
            numericUpDown_ValueChanged(numericUpDown15, null);
            startup = false;
            UpdateGraph();
        }

        private void Filtering_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Stop();
            Close();
        }

        private void numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown num = (NumericUpDown)sender;
            string name = num.Name;
            int pos = name.IndexOf("Down");
            int numCtrl = int.Parse(name.Substring(pos + 4)) - 1;
            int resonance = numCtrl / 3;
            int control = numCtrl % 3;

            switch (control)
            {
                case 0:
                    setup[resonance].frequency = (float)num.Value;
                    break;
                case 1:
                    setup[resonance].Q = (float)num.Value;
                    break;
                case 2:
                    setup[resonance].level = (float)num.Value * 0.0001f;
                    break;
            }
            float[] a = Coefficients(fs, setup[resonance].frequency, setup[resonance].Q);
            SetResonance(resonance, a[0], a[1], setup[resonance].level);
            if (!startup)
                UpdateGraph();
        }

        private void UpdateGraph()
        {
            float[] a;
            Complex z = new Complex(0, 0);
            for (int i = 0; i < graph.Length; i++)
            {
                Complex H = new Complex(0, 0);
                float omega = (float)(Math.PI / 1000 * i);
                for (int j = 0; j < 5; j++)
                {
                    a = Coefficients(fs, setup[j].frequency, setup[j].Q);
                    H = H + setup[j].level * FrequencyResponse(omega, a, out z);
                }
                H = H * (z - 1);
                double abs = Complex.AbsSqr(H);
                if (abs == 0)
                    abs = 0.0001f;
                graph[i] = (float)(10 * Math.Log10(abs));
            }
            pictureBox1.Invalidate();
        }

        private float[] Coefficients(float fs, float frequency, float Q)
        {
            float[] a = new float[2];
            float phi0 = (float)(frequency / fs * 2 * Math.PI);
            float phi03 = (float)(0.5 * phi0 / Q);
            float r = (float)(1 - 0.5 * Math.Sin(phi03));
            a[0] = (float)(-2 * r * Math.Cos(phi0));
            a[1] = r * r;
            return a;
        }

        private Complex FrequencyResponse(float omega, float[] a, out Complex z)
        {
            Complex H;
            z = new Complex(Math.Cos(omega), Math.Sin(omega));
            H = (z + 1) * (z + 1) / (z * z + a[0] * z + a[1]);
            return H;
        }

        public void OnPaint(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            RectangleF rect = canvas.VisibleClipBounds;
            float range = 80;
            float buttom = -80f;
            float height = rect.Height;
            float width = rect.Width;
            float xScale = width / graph.Length;
            float yScale = height / range;
            float yTop = (buttom + range) * yScale;
            float lineWidth1 = (int)xScale - 1;
            float lineWidth2 = (int)xScale - 2;
            float x;
            float y;
            float xLast = 0;
            float yLast = height;

            for (int i = 0; i < graph.Length; i++)
            {
                x = i * xScale;

                y = (int)(yTop - graph[i] * yScale);
                canvas.DrawLine(new Pen(Color.Black), xLast, yLast, x, y);
                xLast = x;
                yLast = y;
            }

            canvas.DrawRectangle(new Pen(Color.Black), rect.Left, rect.Top + 1, rect.Width - 1, rect.Height - 2);

        }


        [DllImport("Filtering.dll", EntryPoint = "Start", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Start();

        [DllImport("Filtering.dll", EntryPoint = "Stop", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Stop();

        [DllImport("Filtering.dll", EntryPoint = "SetResonance", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetResonance(int resonance, float a1, float a2, float level);


    }

    public struct Complex
    {
        public double re;
        public double im;

        public Complex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public static Complex Conjugate(Complex c)
        {
            return new Complex(c.re, -c.im);
        }

        public static double AbsSqr(Complex c)
        {
            return c.re * c.re + c.im * c.im;
        }

        public static Complex operator +(Complex c1, Complex c2)
        {
            return new Complex(c1.re + c2.re, c1.im + c2.im);
        }

        public static Complex operator +(double d, Complex c)
        {
            return new Complex(d, 0) + c;
        }

        public static Complex operator +(Complex c, double d)
        {
            return d + c;
        }

        public static Complex operator -(Complex c1, Complex c2)
        {
            return new Complex(c1.re - c2.re, c1.im - c2.im);
        }

        public static Complex operator -(double d, Complex c)
        {
            return new Complex(d, 0) - c;
        }

        public static Complex operator -(Complex c, double d)
        {
            return c - new Complex(d, 0);
        }

        public static Complex operator -(Complex c)
        {
            return new Complex(-c.re, -c.im);
        }

        public static Complex operator *(Complex c1, Complex c2)
        {
            return new Complex(c1.re * c2.re - c1.im * c2.im, c1.re * c2.im + c1.im * c2.re);
        }

        public static Complex operator *(double d, Complex c)
        {
            return new Complex(c.re * d, c.im * d);
        }

        public static Complex operator *(Complex c, double d)
        {
            return new Complex(c.re * d, c.im * d);
        }

        public static Complex operator /(Complex c1, Complex c2)
        {
            Complex n = c1 * Complex.Conjugate(c2);

            return n / (c2.re * c2.re + c2.im * c2.im);
        }

        public static Complex operator /(double d, Complex c)
        {
            return Complex.Conjugate(c) * d / (c.re * c.re + c.im * c.im);
        }

        public static Complex operator /(Complex c, double d)
        {
            return new Complex(c.re / d, c.im / d);
        }
    }

}
