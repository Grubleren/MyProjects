using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using JH.Applications;
using Rnd = JH.Applications;


namespace ShockSimulation
{
    public partial class Form1 : Form
    {
        int M;
        int N;
        Rnd.Random random;
        double y_1 = 0;
        double y_2 = 0;
        double x_1 = 0;
        double x_2 = 0;
        double w_1 = 0;
        double w_2 = 0;
        Complex[] gyx;
        double[] auto;

        public Form1()
        {
            InitializeComponent();
            Q();


        }

        void Q()
        {
            double fs = 8192;
            double fc = 100;
            double r = 0.996;
            double f = 105;

            Complex z_1 = new Complex(Math.Cos(2 * Math.PI * fc / fs), Math.Sin(-2 * Math.PI * fc / fs));
            Complex H0 = 1 / (1 - 2 * r * Math.Cos(2 * Math.PI * fc / fs) * z_1 + r * r * z_1 * z_1);

            z_1 = new Complex(Math.Cos(2 * Math.PI * f / fs), Math.Sin(-2 * Math.PI * f / fs));
            Complex H = 1 / (1 - 2 * r * Math.Cos(2 * Math.PI * fc / fs) * z_1 + r * r * z_1 * z_1);

            double Hsq = Complex.AbsSqr(H / H0);

        }



        private void Form1_Load(object sender, EventArgs e)
        {
            random = new Rnd.Random(1);
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 8192;
            M = 10;
            N = 1 << M;
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            StreamReader reader = new StreamReader("c:/profile.txt");
            Complex[] profile = new Complex[N];
            Complex[] control = new Complex[N];
            Complex[] drive = new Complex[N];
            Complex[] drive0 = new Complex[2 * N];
            Complex[] control0 = new Complex[2 * N];
            Complex[] H = new Complex[N];
            gyx = new Complex[N];
            auto = new double[N];

            int shift = ((M - 10) * 2 - 1) * (1 << 9);
            if (shift < 0)
                shift = 0;
            for (int i = 0; i < 1024; i++)
                drive[i + shift].re = profile[i + shift].re = double.Parse(reader.ReadLine());
            waveIO.SaveRealPart("c:/profile.wav", profile, 1000);
            fft.FftForward(profile);

            int count = 1500;
            for (int i = 0; i < count; i++)
            {
                for (int k = 0; k < N; k++)
                    drive0[k] = drive[k];
                for (int k = 0; k < N; k++)
                    drive0[k + N] = new Complex(0, 0); ;
                Shaker(drive0, control0);
                for (int k = 0; k < N; k++)
                    control[k] = control0[k];
                waveIO.SaveRealPart("c:/drive.wav", drive0, 1000);
                waveIO.SaveRealPart("c:/control.wav", control0, 1000);
                    if (i == count - 1)
                    break;

                fft.FftForward(drive);
                fft.FftForward(control);

                Hinv(drive, control, H);
                waveIO.SaveMagnitude("C:/H.wav", H, 0);

                DriveSpectrum(profile, H, drive);
                drive[0] = new Complex(0, 0);
                fft.FftInverse(drive);
                for (int k = 0; k < N; k++)
                {
                    drive[k].im = 0;
                }
                int taper = (int)(0.05 * N);
                for (int k = 0; k < taper; k++)
                {
                    double factor =  0.5 * (1 - Math.Cos(Math.PI / taper * k));
                    drive[k] *= factor;
                    drive[N - 1 - k] *= factor;
                }
            }
        }

        private void DriveSpectrum(Complex[] profile, Complex[] H, Complex[] drive)
        {
            double sum = 0;
            for (int i = 1; i <= N / 2; i++)
            {
                drive[i] = H[i] * profile[i];
                drive[N - i] = Complex.Conjugate(drive[i]);
                sum += 2 * drive[i].re;
            }
            drive[0] = new Complex(0,0);//-sum + drive[N / 2].re, 0);
        }

        private void Hinv(Complex[] drive, Complex[] control, Complex[] H)
        {
            double b = 2.0 / (4 + 1);
            double a = 1 - b;
            for (int i = 0; i < N; i++)
            {
                Complex yx = drive[i] * Complex.Conjugate(control[i]);
                gyx[i] = a * gyx[i] + b * yx;
                double aut = Complex.AbsSqr(control[i]);
                auto[i] = a * auto[i] + b * aut;
                H[i] = gyx[i] / auto[i];
            }
        }

        private void Shaker(Complex[] drive, Complex[] control)
        {
            double w;
            double r = 1;
            double r1 = 0.993;
            for (int i = 0; i < drive.Length; i++)
            {
                w = 1.829 * y_1 - 0.8324 * y_2 + drive[i].re - 2 * r * x_1 + r * r * x_2;
                y_2 = y_1;
                y_1 = w;
                x_2 = x_1;
                x_1 = drive[i].re;
                control[i].re = 1.9938 * r1 * w_1 - r1 * r1 * w_2 + w * 0.01;
                w_2 = w_1;
                w_1 = control[i].re;

                control[i].im = 0;
            }
        }
        private void Hanning(Complex[] signal)
        {
            for (int i = 0; i < N; i++)
            {
                signal[i] *= (1 - Math.Cos(2 * Math.PI/N *i));
            }


        }
    }
}
