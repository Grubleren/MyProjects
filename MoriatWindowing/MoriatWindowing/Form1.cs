using System;
using System.Windows.Forms;
using System.IO;
using JH.Applications;
using JH.Applications;

namespace MoriatWindowing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            double width = 32.458;
            int M = 13;
            int N = (int)Math.Pow(2, M);
            Complex[] X = new Complex[N];
            int length = 488;

            StreamReader stream = new StreamReader(@"C:\My Projects\Publish\48-51.2 filtercoefficients.txt");

            for (int i = 0; i < length; i++)
                X[i].re = /*double.Parse(stream.ReadLine()); //*/Sinx_x(2 * Math.PI * (i - length / 2) / width) * Moriat(i, length, 1);

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(X);
            fft.Free();

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 11;
            waveIO.SaveMagnitude("c:/X.wav", X, 30);
        }

        private double Sinx_x(double t)
        {
            if (t == 0)
                return 1;
            else
                return Math.Sin(t) / t;
        }

        private double Moriat(double t, int N, int order)
        {
            double[][] coef = new double[6][];
            coef[0] = new double[]{-1};
            coef[1] = new double[]{-1.3333333333, 0.3333333333};
            coef[2] = new double[] { -1.5, 0.6, -0.1 };
            coef[3] = new double[]{-1.6, 0.8, -0.228571429, 0.028571429};
            coef[4] = new double[] {-1.17213698, 0.18462471};
            coef[5] = new double[] { -1.34550893, 0.37578780, -0.02928336 };
            double w = 1;
            for (int i = 0; i < coef[order].Length; i++)
                w += coef[order][i] * Math.Cos(2 * Math.PI / N * (i + 1) * t);

            return w;
        }
    }
}
