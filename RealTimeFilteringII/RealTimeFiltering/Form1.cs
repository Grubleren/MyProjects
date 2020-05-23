using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace RealTimeFiltering
{
    public unsafe partial class Form1 : Form
    {
        OpenFileDialog openDialog;
        bool error;
        double[] coef;
        int P;
        int fs;
        int L;

        public Form1()
        {
            InitializeComponent();
            openDialog = new OpenFileDialog();
            coef = new double[200000];
            timer1.Interval = 1000;
            timer1.Start();

            fs = 48000;
            L = 1000;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openDialog.InitialDirectory = "c:/users/jhee";
            DialogResult result = openDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openDialog.FileName;
                StreamReader stream = new StreamReader(path);
                try
                {
                    int i = 0;
                    while (!stream.EndOfStream)
                    {
                        coef[i] = double.Parse(stream.ReadLine(), CultureInfo.InvariantCulture);
                        i++;
                    }
                    P = i;
                }
                catch
                {
                    label4.Text = "File too long or bad format";
                }
                finally
                {
                    stream.Close();
                    double[] h = new double[P];

                    for (int i = 0; i < P; i++)
                    {
                        h[i] = coef[i] * 0.5;
                    }

                    fixed (double* ph = h)
                    {
                        label7.Text = "";
                        Free();
                        error = Init(L, P, ph, fs);
                        if (error)
                            label7.Text = "Could not initialize";
                    }

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            short ovlIn;
            short ovlOut;
            int gap;
            Status(out gap, out ovlIn, out ovlOut);
            label4.Text = "";
            label5.Text = "";
            if (ovlIn > 32700)
                label4.Text = ovlIn.ToString();
            if (ovlOut > 16350)
                label5.Text = ovlOut.ToString();
            label6.Text = gap.ToString();
        }

        [DllImport("RTFiltering.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool Init(int L, int P, double* h, int fs);
        [DllImport("RTFiltering.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern void Free();
        [DllImport("RTFiltering.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern void Start();
        [DllImport("RTFiltering.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern void Stop();
        [DllImport("RTFiltering.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern void Status(out int gap, out short ovlIn, out short ovlOut);


    }
}
