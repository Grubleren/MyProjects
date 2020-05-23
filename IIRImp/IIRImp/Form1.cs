using JH.Applications;
using JH.Applications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IIRImp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int M= 11;
            int N = 1<<M;
            double[] x = new double[10];
            double[] y = new double[10];
            double[] a = new double[10];
            double[] b = new double[10];
            Complex[] data = new Complex[N];

            a[1] = 4.824399;
            a[2] = -10.64609;
            a[3] = 13.73417;
            a[4] = -11.11714;
            a[5] = 5.623224;
            a[6] = -1.641968;
            a[7] = 0.2132024;

            b[0] = 0.3478958e-2;
            b[1] = -0.4541443e-2;
            b[2] = 0.7218781e-2;
            b[3] = -0.1057617e-2;
            b[4] = -0.1057617e-2;
            b[5] = 0.7218781e-2;
            b[6] = -0.4541443e-2;
            b[7] = 0.3478958e-2;

            for (int n = 0; n < N; n++)
            {
                if (n == 0)
                    x[0] = 1;
                else
                    x[0] = 0;
                y[0] = 0;
                for (int i = 1; i < 8; i++)
                    y[0] += a[i] * y[i];
                for (int i = 0; i < 8; i++)
                    y[0] += b[i] * x[i];
                data[n].re = y[0];
                for (int i = 7; i >= 1; i--)
                    y[i] = y[i-1];
                for (int i = 7; i >= 1; i--)
                    x[i] = x[i - 1];
                
            }

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 20000;
            waveIO.SaveRealPart("C:/imp.wav", data, 100000);

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(data);
            waveIO.SamplingFrequency = 1;
            waveIO.SaveMagnitude("C:/freq.wav", data, 60);

            Close();
        }
    }
}
