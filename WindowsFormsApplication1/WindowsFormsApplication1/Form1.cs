using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }
        void Go()
        {
            double f = 160;
            int fs = 48000;
            CPBFilterBank cpb = new CPBFilterBank(OctaveFilterType.ThirdOctave, f, 16000, fs);
            cpb.Init();
            double[] input = new double[4];

            cpb.Input = input;
            double[][] output = new double[cpb.filters.Length][];
            double f1 = 800;
            for (int i = 0; i < input.Length; i++)
            {
                input[i] = 00000000000 * Math.Sin(2 * Math.PI / fs * f1 * i);
            }
            cpb.Compute();
            for (int i = 0; i < cpb.filters.Length; i++)
                output[i] = cpb.filters[i].Output;
        }
    }
}
