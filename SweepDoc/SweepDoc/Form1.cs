using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using System.IO;
using System.Threading;
using JH.Applications;

namespace SweepDoc
{
    public partial class Form1 : Form
    {
        class Resonance
        {
            double a1;
            double a2;
            double y_1;
            double y_2;
            double x_1;
            double x_2;
            double gain;

            public Resonance(double fc, double bw, double fs)
            {
                double cosPhi = Math.Cos(bw / 2 / fs * 2 * Math.PI);
                double b = -2 * (2 - cosPhi);
                double r = (-b - Math.Sqrt(b * b - 4)) / 2;
                a1 = 2 * r * Math.Cos(2 * Math.PI / fs * fc);
                a2 = -r * r;
                gain = 2*Math.Sqrt(1 + r * r - 2 * r * Math.Cos(2 * Math.PI / fs * fc)) * Math.Sqrt(1 + r * r - 2 * r) / Math.Sqrt(2 - 2 * Math.Cos(2 * Math.PI / fs * fc));
                y_2 = 0;
                y_1 = 0;
                x_1 = 0;
            }

            public double Filter(double x)
            {
                double y = a1 * y_1 + a2 * y_2 + x - x_1;
                y_2 = y_1;
                y_1 = y;
                x_2 = x_1;
                x_1 = x;
                return gain * y;

            }

        }
        enum GraphType
        {
            Response,
            Imp,
            Frf
        }
        DisplayComponent display;
        double[] input;
        double[] output;
        double[] sin;
        double[] cos;
        Complex[] mixResponse;
        Complex[] mixResponseE;
        int nEx;
        int dispWidth;
        public Form1()
        {
            InitializeComponent();
            display = new DisplayComponent();
            Controls.Add(display);

            display.axisType = DisplayComponent.AxisType.Lin;
            display.frame = 50;
            display.Size = new Size(1200, 600);
            display.Location = new Point(50, 50);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 25;
            double f0 = 2900;
            double T = 8;
            double[] fc = new double[1];
            double[] bw = new double[1];
            fc[0] = 3000;
            bw[0] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            Display(1200, 600, 0, T, 1, -1, 1, output);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 100;
            double f0 = 2900;
            double T = 2;
            double[] fc = new double[1];
            double[] bw = new double[1];
            fc[0] = 3000;
            bw[0] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            Display(1200, 600, 0, T, 0.2, -1, 1, output);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 400;
            double f0 = 2900;
            double T = 0.5;
            double[] fc = new double[1];
            double[] bw = new double[1];
            fc[0] = 3000;
            bw[0] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            Display(1200, 600, 0, T, 0.05, -1, 1, output);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 1000;
            double f0 = 800;
            double T = 5;
            double[] fc = new double[3];
            double[] bw = new double[3];
            fc[0] = 1000;
            bw[0] = 10;
            fc[1] = 2500;
            bw[1] = 10;
            fc[2] = 4000;
            bw[2] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            Display(1200, 600, 0, T, 1, -1, 1, output);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 1000;
            double f0 = 800;
            double T = 5;
            double[] fc = new double[3];
            double[] bw = new double[3];
            fc[0] = 1000;
            bw[0] = 10;
            fc[1] = 2500;
            bw[1] = 10;
            fc[2] = 4000;
            bw[2] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            double deltaF;
            int M;
            MixerLinear(fs, S, f0, T, out deltaF, out M);
            double[] data = new double[mixResponse.Length];
            for (int i = 0; i < data.Length; i++)
                data[i] = mixResponse[i].re;
            Contour(314 + 50 + 50, 614, 0,5000,1000,0,0.2, 12,50,new double[2]);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 1000;
            double f0 = 800;
            double T = 5;
            double[] fc = new double[3];
            double[] bw = new double[3];
            fc[0] = 1000;
            bw[0] = 10;
            fc[1] = 2500;
            bw[1] = 10;
            fc[2] = 4000;
            bw[2] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            double deltaF;
            int M;
            MixerLinear(fs, S, f0, T, out deltaF, out M);
            CompensationLinear(S, deltaF);
            double[] data = new double[mixResponse.Length];
            for (int i = 0; i < data.Length; i++)
                data[i] = mixResponse[i].re;
            Display(314 + 50 + 50, 614, 0, 5000, 1000, 0, 0.5, data);
            Contour(314 + 50 + 50, 614, 0, 5000, 1000, 0, 0.5, 12, 50, new double[2]);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 1000;
            double f0 = 800;
            double T = 5;
            double[] fc = new double[3];
            double[] bw = new double[3];
            fc[0] = 1000;
            bw[0] = 10;
            fc[1] = 2500;
            bw[1] = 10;
            fc[2] = 4000;
            bw[2] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            int M = (int)(Math.Log(input.Length)/Math.Log(2))+1;
            int N = 1 << M;
            double deltaF= 1/((double)N/fs);
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            Complex[] x = new Complex[N];
            for (int i = 0; i < input.Length; i++)
                x[i].re = input[i];
            Complex[] y = new Complex[N];
            for (int i = 0; i < input.Length; i++)
                y[i].re = output[i];
            fft.FftForward(x);
            fft.FftForward(y);
            mixResponse = new Complex[N];
            for (int i = 0; i < y.Length; i++)
                mixResponse[i] = y[i]/x[i];

            int nSkip = (int)(f0 / deltaF);
            double[] spectrum = new double[(int)(1 / deltaF * 5000 - nSkip)];
            for (int i = 0; i < spectrum.Length; i++)
            {
                spectrum[i] = 10 * Math.Log10(mixResponse[i + nSkip].re * mixResponse[i + nSkip].re + mixResponse[i + nSkip].im * mixResponse[i + nSkip].im);
            }
            Display(1200, 600, f0, 5000, 1000, -80, 0, spectrum);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 1000;
            double f0 = 800;
            double T = 5;
            double[] fc = new double[3];
            double[] bw = new double[3];
            fc[0] = 1000;
            bw[0] = 10;
            fc[1] = 2500;
            bw[1] = 10;
            fc[2] = 4000;
            bw[2] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            double deltaF;
            int M;
            MixerLinear(fs, S, f0, T, out deltaF, out M);
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(mixResponse);
            int nSkip = (int)(f0 / deltaF);
            double[] spectrum = new double[(int)(1 / deltaF * 5000 - nSkip)];
            for (int i = 0; i < spectrum.Length; i++)
            {
                spectrum[i] = 10 * Math.Log10(mixResponse[i + nSkip].re * mixResponse[i + nSkip].re + mixResponse[i + nSkip].im * mixResponse[i + nSkip].im);
            }
            Display(1200, 600, f0, 5000, 1000, -80, 0, spectrum);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int fs = 48000;
            double S = 1000;
            double f0 = 800;
            double T = 5;
            double[] fc = new double[3];
            double[] bw = new double[3];
            fc[0] = 1000;
            bw[0] = 10;
            fc[1] = 2500;
            bw[1] = 10;
            fc[2] = 4000;
            bw[2] = 10;

            ResonancesLinear(fs, S, f0, T, fc, bw);
            double deltaF;
            int M;
            MixerLinear(fs, S, f0, T, out deltaF, out M);
            CompensationLinear(S, deltaF);
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(mixResponse);
            int nSkip = (int)(f0 / deltaF);
            double[] spectrum = new double[(int)(1 / deltaF * 5000 - nSkip)];
            for (int i = 0; i < spectrum.Length; i++)
            {
                spectrum[i] = 10 * Math.Log10(mixResponse[i + nSkip].re * mixResponse[i + nSkip].re + mixResponse[i + nSkip].im * mixResponse[i + nSkip].im);
            }
            Display(1200, 600, f0, 5000, 1000, -80, 0, spectrum);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            nEx = 9;
            display.Size = new Size(1200, 600);

        }

        private void button10_Click(object sender, EventArgs e)
        {
            nEx = 10;
            display.Size = new Size(314 + 50 + 50, 614);
            dispWidth = (int)display.graphGraphics.VisibleClipBounds.Width;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            nEx = 11;
            display.Size = new Size(314 + 50 + 50, 614);
            dispWidth = (int)display.graphGraphics.VisibleClipBounds.Width;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            nEx = 12;
            display.Size = new Size(1200, 600);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            nEx = 13;
            display.Size = new Size(1200, 600);
        }

        //void Ex9()
        //{
        //    int fs = 48000;
        //    double f0 = 800;
        //    double f1 = 5000;
        //    double T = 5;
        //    double deltaF = 0.25;
        //    double beta = Math.Log(f1 / f0) / T;
        //    double nPeriods = (int)(deltaF * 2 / beta)+1;
        //    beta = deltaF / nPeriods * 2;
        //    T = Math.Log(f1 / f0) / beta;
        //    double[] fc = new double[3];
        //    double[] bw = new double[3];
        //    fc[0] = 1000;
        //    bw[0] = 2;
        //    fc[1] = 2500;
        //    bw[1] = 2;
        //    fc[2] = 4000;
        //    bw[2] = 2;

        //    resE(9, fs, beta, f0, (int)(T * fs), fc, bw);
        //    Display(9, fs, T, 1, output);
        //}

        //void Ex10()
        //{
        //    int fs = 48000;
        //    double f0 = 800;
        //    double f1 = 5000;
        //    double T = 5;
        //    double deltaF = 0.25;
        //    double beta = Math.Log(f1 / f0) / T;
        //    double nPeriods = (int)(deltaF * 2 / beta) + 1;
        //    beta = deltaF / nPeriods * 2;
        //    T = Math.Log(f1 / f0) / beta;
        //    double[] fc = new double[3];
        //    double[] bw = new double[3];
        //    fc[0] = 1000;
        //    bw[0] = 2;
        //    fc[1] = 2500;
        //    bw[1] = 2;
        //    fc[2] = 4000;
        //    bw[2] = 2;

        //    resE(10, fs, beta, f0, (int)(T * fs), fc, bw);
        //    int M;
        //    mixE(10, fs, beta, f0, deltaF, out M);
        //    dispc(10, (int)(mixResponse.Length * deltaF), dispWidth * 16, 1000, 0, 0.5, mixResponse);
        //    Contour(deltaF);
        //}

        //void Ex11()
        //{
        //    int fs = 48000;
        //    double f0 = 800;
        //    double f1 = 5000;
        //    double T = 5;
        //    double deltaF = 0.25;
        //    double beta = Math.Log(f1 / f0) / T;
        //    double nPeriods = (int)(deltaF * 2 / beta) + 2;
        //    beta = deltaF / nPeriods * 2;
        //    T = Math.Log(f1 / f0) / beta;
        //    double[] fc = new double[3];
        //    double[] bw = new double[3];
        //    fc[0] = 1000;
        //    bw[0] = 2;
        //    fc[1] = 2500;
        //    bw[1] = 2;
        //    fc[2] = 4000;
        //    bw[2] = 2;

        //    resE(11, fs, beta, f0, (int)(T * fs), fc, bw);
        //    int M;
        //    mixE(11, fs, beta, f0, deltaF, out M);
        //    CompE(11, (int)(mixResponse.Length * deltaF), beta, deltaF);
        //    dispc(111, (int)(mixResponse.Length * deltaF), dispWidth * 16, 1000, 0, 0.5, mixResponse);
        //    Contour(deltaF);
        //}

        //void Ex12()
        //{
        //    int fs = 48000;
        //    double f0 = 800;
        //    double f1 = 5000;
        //    double T = 5;
        //    double deltaF = 0.25;
        //    double beta = Math.Log(f1 / f0) / T;
        //    double nPeriods = (int)(deltaF * 2 / beta) + 1;
        //    beta = deltaF / nPeriods * 2;
        //    T = Math.Log(f1 / f0) / beta;
        //    double[] fc = new double[3];
        //    double[] bw = new double[3];
        //    fc[0] = 1000;
        //    bw[0] = 2;
        //    fc[1] = 2500;
        //    bw[1] = 2;
        //    fc[2] = 4000;
        //    bw[2] = 2;

        //    resE(10, fs, beta, f0, (int)(T * fs), fc, bw);
        //    int M;
        //    mixE(10, fs, beta, f0, deltaF, out M);
        //    FFT fft = new FFT();
        //    fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
        //    fft.FftForward(mixResponse);
        //    double[] spectrum = new double[(int)(1 / deltaF * 5000)];
        //    double max = double.MinValue;
        //    for (int i = (int)(f0 / deltaF); i < spectrum.Length; i++)
        //    {
        //        spectrum[i - (int)(f0 / deltaF)] = 10 * Math.Log10(mixResponse[i].re * mixResponse[i].re + mixResponse[i].im * mixResponse[i].im);
        //        max = Math.Max(max, spectrum[i]);
        //    }
        //    for (int i = 0; i < spectrum.Length; i++)
        //    {
        //        spectrum[i] -= max;
        //        if (spectrum[i] < -1000)
        //            spectrum[i] = -1000;
        //    }
        //    Display(f0,5000, 1000, -80, 0.00001, GraphType.Imp, spectrum);
        //}

        //void Ex13()
        //{
        //    int fs = 48000;
        //    double f0 = 800;
        //    double f1 = 5000;
        //    double T = 5;
        //    double deltaF = 0.25;
        //    double beta = Math.Log(f1 / f0) / T;
        //    double nPeriods = (int)(deltaF * 2 / beta) + 2;
        //    beta = deltaF / nPeriods * 2;
        //    T = Math.Log(f1 / f0) / beta;
        //    double[] fc = new double[3];
        //    double[] bw = new double[3];
        //    fc[0] = 1000;
        //    bw[0] = 2;
        //    fc[1] = 2500;
        //    bw[1] = 2;
        //    fc[2] = 4000;
        //    bw[2] = 2;

        //    resE(13, fs, beta, f0, (int)(T * fs), fc, bw);
        //    int M;
        //    mixE(13, fs, beta, f0, deltaF, out M);
        //    CompE(13, (int)(mixResponse.Length * deltaF), beta, deltaF);
        //    FFT fft = new FFT();
        //    fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
        //    fft.FftForward(mixResponse);
        //    double[] spectrum = new double[(int)(1 / deltaF * 5000)];
        //    double max = double.MinValue;
        //    for (int i = (int)(f0 /deltaF); i < spectrum.Length; i++)
        //    {
        //        spectrum[i - (int)(f0 / deltaF)] = 10 * Math.Log10(mixResponse[i].re * mixResponse[i].re + mixResponse[i].im * mixResponse[i].im);
        //        max = Math.Max(max, spectrum[i]);
        //    }
        //    for (int i = 0; i < spectrum.Length; i++)
        //    {
        //        spectrum[i] -= max;
        //        if (spectrum[i] < -1000)
        //            spectrum[i] = -1000;
        //    }
        //    Display(f0,5000, 1000, -80, 0.00001, GraphType.Imp, spectrum);
        //}

        void ResonancesLinear(int fs, double S, double f0, double T, double[] fc, double[] bw)
        {

            Resonance[] resonance = new Resonance[fc.Length];
            for (int i = 0; i < fc.Length; i++)
                resonance[i] = new Resonance(fc[i], bw[i], fs);

            int nSamples = (int)(T * fs);
            input = new double[nSamples];
            output = new double[nSamples];
            sin = new double[nSamples];
            cos = new double[nSamples];
            for (int i = 0; i < nSamples; i++)
            {
                double t = (double)i / fs;
                double phi = 2 * Math.PI * (0.5 * S * t * t + f0 * t);
                sin[i] = Math.Sin(phi);
                cos[i] = Math.Cos(phi);
                input[i] = sin[i] * Taper(i, nSamples, fs / 5);

                for (int j = 0; j < resonance.Length; j++)
                    output[i] += resonance[j].Filter(input[i]);
            }
        }

        void ResonancesExponential(int fs, double beta, double f0, int nSamples, double[] fc, double[] bw)
        {

            Resonance[] resonance = new Resonance[fc.Length];
            for (int i = 0; i < fc.Length; i++)
                resonance[i] = new Resonance(fc[i], bw[i], fs);

            input = new double[nSamples];
            output = new double[nSamples];
            sin = new double[nSamples];
            cos = new double[nSamples];
            for (int i = 0; i < nSamples; i++)
            {
                double t = (double)i / fs;
                double f = f0 * Math.Exp(beta * t);
                double phi = 2 * Math.PI * (f0 / beta * Math.Exp(beta * t));
                sin[i] = Math.Sin(phi);
                cos[i] = Math.Cos(phi);
                input[i] = sin[i];// *Taper(i, nSamples, fs / 5);

                for (int j = 0; j < resonance.Length; j++)
                    output[i] += resonance[j].Filter(input[i]);
            }
        }

        void Display(int id, int fs, double[] data)
        {

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs;
            waveIO.SaveRealData(@"C:\Users\JHee\MyProjects\SweepDoc\SweepDoc\bin\Release\LinSweepResponse" + id.ToString() + ".wav", data, 30000);
        }
        void dispc(int id, int fs, double[] data)
        {

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs / 10;
            waveIO.SaveRealData(@"C:\Users\JHee\MyProjects\SweepDoc\SweepDoc\bin\Release\LinSweepResponse" + id.ToString() + ".wav", data, 3000000);
        }

        void MixerLinear(int fs, double S, double f0, double T, out double deltaF, out int M)
        {
            int downFactor = 12;
            deltaF = downFactor * S / fs;
            double[] delayLine = new double[coeff.Length * 2];
            int nSamples = (int)(T * fs);

            double[] mixRe = new double[input.Length];
            double[] mixIm = new double[input.Length];
            double[] mixReOut = new double[input.Length / downFactor];
            double[] mixImOut = new double[input.Length / downFactor];
            for (int i = 0; i < input.Length; i++)
            {
                mixRe[i] = output[i] * sin[i];
                mixIm[i] = output[i] * cos[i];
            }

            DownSampling(1, downFactor, delayLine, mixRe, mixReOut);
            DownSampling(1, downFactor, delayLine, mixIm, mixImOut);

            M = (int)(Math.Log(48000 / deltaF) / Math.Log(2)) + 1;
            int N = 1 << M;

            mixResponse = new Complex[N];
            for (int i = 0; i < mixImOut.Length; i++)
            {
                mixResponse[i + (int)(f0 / deltaF)].re = mixReOut[i];
                mixResponse[i + (int)(f0 / deltaF)].im = mixImOut[i];
            }

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftInverse(mixResponse);

        }

        void mixE(int id, int fs, double beta, double f0, double deltaF, out int M)
        {
            double f = f0;
            int frfLine = (int)(f0 / deltaF);
            int nSum = 0;
            double sweepRate = Math.Exp(beta / fs);
            double fNext = f0 + deltaF;
            double mixRe;
            double mixIm;
            Complex[] delayLine = new Complex[100];

            M = (int)(Math.Log(48000 / deltaF) / Math.Log(2)) + 1;
            int N = 1 << M;
            double len;
            mixResponse = new Complex[N];
            for (int i = 0; i < input.Length; i++)
            {
                mixRe = output[i] * sin[i];
                mixIm = output[i] * cos[i];

                if (f < fNext)
                {
                    delayLine[nSum].re = mixRe;
                    delayLine[nSum].im = mixIm;
                    nSum++;
                }
                else
                {
                    double j0 = Math.Log((fNext - deltaF) / f0) / beta * fs;
                    double j1 = Math.Log(fNext / f0) / beta * fs;
                    len = j1 - j0;
                    for (int j = 0; j < nSum; j++)
                    {
                        mixResponse[frfLine].re += delayLine[j].re * (1 - Math.Cos(2 * Math.PI / len * (j + (Math.Ceiling(j0) - j0))));
                        mixResponse[frfLine].im += delayLine[j].im * (1 - Math.Cos(2 * Math.PI / len * (j + (Math.Ceiling(j0) - j0))));
                    }
                    mixResponse[frfLine] /= len;

                    frfLine++;
                    nSum = 1;
                    fNext += deltaF;
                    delayLine[0].re = mixRe;
                    delayLine[0].im = mixIm;
                }
                f *= sweepRate;
            }


            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftInverse(mixResponse);

            //dispc(11, fs, dispWidth * 16, 1000, 0, 0.5, mixResponse);

            //FileStream stream = new FileStream("c:/users/jhee/esweepMixerUncompensatedImpulseResponseReal.wav", FileMode.Open, FileAccess.Read);
            //BinaryReader reader = new BinaryReader(stream);
            //WaveIO waveIO = new WaveIO();
            //waveIO.ReadWaveFileInfo(reader);
            //double[] left = new double[waveIO.DataSize / waveIO.BlockAlign];
            //stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            //waveIO.ReadSamples(reader, left);
            //stream = new FileStream("c:/users/jhee/esweepMixerUncompensatedImpulseResponseImag.wav", FileMode.Open, FileAccess.Read);
            //reader = new BinaryReader(stream);
            //waveIO = new WaveIO();
            //waveIO.ReadWaveFileInfo(reader);
            //double[] right = new double[waveIO.DataSize / waveIO.BlockAlign];
            //stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            //waveIO.ReadSamples(reader, right);
            //mixResponse = new Complex[left.Length];
            //for (int i =0;i<left.Length;i++)
            //{
            //    mixResponse[i].re = left[i]*1e-10;
            //    mixResponse[i].im = right[i]*1e-10;
            //}
        }
        void CompensationLinear(double S, double deltaF)
        {
            for (int i = 0; i < mixResponse.Length; i++)
            {
                double t = (double)i / (mixResponse.Length * deltaF);
                double f = S * t;
                double phi = 2 * Math.PI * (0.5 * S * t * t);
                double c = Math.Cos(phi);
                double s = Math.Sin(-phi);
                double temp = mixResponse[i].re * c - mixResponse[i].im * s;
                mixResponse[i].im = mixResponse[i].re * s + mixResponse[i].im * c;
                mixResponse[i].re = temp;
            }
        }

        void CompE(int id, double fs, double beta, double deltaF)
        {
            mixResponseE = new Complex[mixResponse.Length];
            double re;
            double im;

            for (int i = 0; i < mixResponse.Length; i++)
            {
                double t = (double)i / (fs);
                double factor = Math.Exp(-beta * t);
                double delta = fs / beta * (1 - factor);
                int index = (int)Math.Floor(delta);
                re = mixResponse[index].re - (mixResponse[index].re - mixResponse[index + 1].re) * (delta - index);
                im = mixResponse[index].im - (mixResponse[index].im - mixResponse[index + 1].im) * (delta - index);
                mixResponseE[i].re = factor * re;
                mixResponseE[i].im = factor * im;
            }
            mixResponse = mixResponseE;
        }

        void PolyCoefs(double delta, int index0, int index1, int index2, out double re, out double im)
        {
            if (index0 < 0)
            {
                re = 0;
                im = 0;
                return;
            }
            double a = 0.5 * (mixResponse[index2].re - 2 * mixResponse[index1].re + mixResponse[index0].re);
            double b = 0.5 * (-mixResponse[index2].re + 4 * mixResponse[index1].re - 3 * mixResponse[index0].re);
            double c = mixResponse[index0].re;
            re = a * (delta - index0) * (delta - index0) + b * (delta - index0) + c;
            a = 0.5 * (mixResponse[index2].im - 2 * mixResponse[index1].im + mixResponse[index0].im);
            b = 0.5 * (-mixResponse[index2].im + 4 * mixResponse[index1].im - 3 * mixResponse[index0].im);
            c = mixResponse[index0].im;
            im = a * (delta - index0) * (delta - index0) + b * (delta - index0) + c;
        }
        void Contour(int width, int height, double x_min, double x_max, double x_tic_intv, double y_min, double y_max, int M, int overlap, double[] data)
        {
            int N = 1 << M;
            Complex[] buffer = new Complex[N];

            Display(width, height, x_min, x_max, x_tic_intv, y_min, y_max, data);
            display.graphType = DisplayComponent.GraphType.Contour;
            display.ClearContour();
            double max = double.MinValue;
            double range = 80;
            double[] graph = new double[N];
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            for (int j = 0; j < 512; j++)
            {
                for (int i = 0; i < N; i++)
                {
                    buffer[i].re = mixResponse[i + j * overlap].re * (1 - Math.Cos(2 * Math.PI / N * i));
                    buffer[i].im = mixResponse[i + j * overlap].im * (1 - Math.Cos(2 * Math.PI / N * i));
                }

                fft.FftForward(buffer);
                for (int i = 0; i < N; i++)
                {
                    graph[i] = 10 * Math.Log10(buffer[i].re * buffer[i].re + buffer[i].im * buffer[i].im);
                    if (j == 0)
                        max = Math.Max(max, graph[i]);

                }
                for (int i = 0; i < N; i++)
                {
                    graph[i] -= max - range;
                    graph[i] /= range;
                    if (graph[i] < 0)
                        graph[i] = 0;
                }
                display.DrawContour(graph);
            }

        }

        double Taper(int i, int size, int length)
        {
            if (i < length)
                return 0.5 * (1 - Math.Cos(Math.PI / length * i));
            if (i >= size - length)
            {
                double ret = 0.5 * (1 - Math.Cos(Math.PI / length * (size - 1 - i)));
                return ret;
            }
            return 1;
        }
        void DownSampling(int upFactor, int downFactor, double[] delayLine, double[] input, double[] output)
        {

            int subfilterLength = delayLine.Length / 2;

            for (int i = 0; i < subfilterLength; i++)
                delayLine[i + subfilterLength] = input[i];

            double[] data = delayLine;

            bool first = true;

            int m = 0;
            int k = 0;
            int n = 0;
            int dk = downFactor / upFactor + 1;
            int dn = dk * upFactor - downFactor;

            do
            {
                if (first && k >= subfilterLength)
                {
                    data = input;
                    k -= subfilterLength;
                    first = false;
                }

                double sum = 0;
                int offset = n;
                for (int j = 0; j < subfilterLength; j++)
                {
                    sum += coeff[offset] * data[k + j];
                    offset += upFactor;
                }
                output[m] = sum * upFactor;

                m++;
                k += dk;
                n += dn;
                if (n >= upFactor)
                {
                    n -= upFactor;
                    k--;
                }
            } while (m < output.Length);

            for (int i = 0; i < subfilterLength; i++)
                delayLine[i] = input[i + input.Length - subfilterLength];

        }
        void Display(int width, int height, double x_min, double x_max, double x_tic_intv, double y_min, double y_max, double[] data)
        {
            double[,] graph;

            double min_x = x_min;
            double max_x = x_max;
            double min_y = y_min;
            double max_y = y_max;
            double min_tic_x;
            double tic_intv_x;
            double tic_ratio_x;
            int nDecades_x;
            double min_tic_y;
            double tic_intv_y;
            double tic_ratio_y;
            int nDecades_y;

            display.min_x = min_x;
            display.max_x = max_x;
            display.min_y = min_y;
            display.max_y = max_y;

            display.FindDisplayRange(display.axisType, min_x, max_x, out min_tic_x, out tic_intv_x, out tic_ratio_x, out nDecades_x);
            display.FindDisplayRange(DisplayComponent.AxisType.Lin, min_y, max_y, out min_tic_y, out tic_intv_y, out tic_ratio_y, out nDecades_y);

            CalcGraph(max_x, data, out graph);

            display.min_tic_x = min_tic_x;
            display.tic_intv_x = x_tic_intv;
            display.min_tic_y = min_tic_y;
            display.tic_intv_y = tic_intv_y;
            display.backColor = Color.Black;
            display.frameColor = Color.White;
            display.annotationColor = Color.Black;
            display.graphColor = Color.White;
            display.cursorColor = Color.Transparent;
            display.framePen = new Pen(display.frameColor);
            display.graphPen = new Pen(display.graphColor);
            display.graphData = graph;
            display.graphType = DisplayComponent.GraphType.Bar;
            display.Width = width;
            display.Height = height;

            display.SizeChanged();
        }

        void CalcGraph(double max_x, double[] data, out double[,] graph)
        {
            graph = new double[data.Length, 2];
            for (int i = 0; i < graph.GetLength(0); i++)
            {
                graph[i, 1] = data[i];
            }

        }

        double[] coeff = new double[]{
      0.000028415103,
      0.000018919006,
      0.000024691378,
      0.000031176743,
      0.000038301495,
      0.000045951208,
      0.000053980716,
      0.000062206241,
      0.000070419403,
      0.000078379319,
      0.000085825604,
      0.000092470872,
      0.000098021842,
      0.000102181585,
      0.000104676674,
      0.000105250636,
      0.000103678321,
      0.000099756572,
      0.000093341297,
      0.000084356317,
      0.000072815627,
      0.000058779006,
      0.000042375977,
      0.000023829466,
      0.000003500663,
     -0.000018257096,
     -0.000041014162,
     -0.000064161804,
     -0.000087223473,
     -0.000109525695,
     -0.000130479703,
     -0.000149436571,
     -0.000165801596,
     -0.000179002293,
     -0.000188544184,
     -0.000193998605,
     -0.000195047234,
     -0.000191480556,
     -0.000183232731,
     -0.000170368058,
     -0.000153100405,
     -0.000131781935,
     -0.000106921579,
     -0.000079157184,
     -0.000049249213,
     -0.000018052768,
      0.000013480650,
      0.000044356277,
      0.000073560266,
      0.000100088419,
      0.000122958724,
      0.000141303969,
      0.000154345025,
      0.000161443177,
      0.000162154471,
      0.000156193459,
      0.000143520969,
      0.000124297572,
      0.000098927758,
      0.000068028418,
      0.000032439443,
     -0.000006808673,
     -0.000048512285,
     -0.000091338404,
     -0.000133853905,
     -0.000174577000,
     -0.000212022197,
     -0.000244758538,
     -0.000271449833,
     -0.000290911119,
     -0.000302156785,
     -0.000304447264,
     -0.000297310837,
     -0.000280583563,
     -0.000254427945,
     -0.000219336379,
     -0.000176123174,
     -0.000125931143,
     -0.000070173419,
     -0.000010524330,
      0.000051138865,
      0.000112801333,
      0.000172354195,
      0.000227687521,
      0.000276741216,
      0.000317598767,
      0.000348543925,
      0.000368138461,
      0.000375274993,
      0.000369238811,
      0.000349739983,
      0.000316943688,
      0.000271478402,
      0.000214440570,
      0.000147366164,
      0.000072197963,
     -0.000008767481,
     -0.000092941582,
     -0.000177532090,
     -0.000259623257,
     -0.000336276248,
     -0.000404632403,
     -0.000462015352,
     -0.000506023535,
     -0.000534642123,
     -0.000546305216,
     -0.000539984676,
     -0.000515237140,
     -0.000472242854,
     -0.000411826032,
     -0.000335440808,
     -0.000245153130,
     -0.000143584121,
     -0.000033843556,
      0.000080566941,
      0.000195856132,
      0.000308068383,
      0.000413215090,
      0.000507414509,
      0.000587026524,
      0.000648792481,
      0.000689960964,
      0.000708401430,
      0.000702698924,
      0.000672232471,
      0.000617218437,
      0.000538735534,
      0.000438718400,
      0.000319915252,
      0.000185819731,
      0.000040581018,
     -0.000111129952,
     -0.000264253710,
     -0.000413517122,
     -0.000553602244,
     -0.000679333499,
     -0.000785865007,
     -0.000868857489,
     -0.000924649322,
     -0.000950403728,
     -0.000944239900,
     -0.000905325765,
     -0.000833943808,
     -0.000731516553,
     -0.000600595923,
     -0.000444808080,
     -0.000268765185,
     -0.000077933933,
      0.000121527279,
      0.000322961285,
      0.000519425629,
      0.000703931180,
      0.000869680396,
      0.001010311371,
      0.001120136037,
      0.001194358960,
      0.001229271838,
      0.001222421834,
      0.001172729587,
      0.001080580448,
      0.000947847958,
      0.000777881676,
      0.000575433242,
      0.000346537082,
      0.000098338732,
     -0.000161119634,
     -0.000423150543,
     -0.000678705776,
     -0.000918679869,
     -0.001134225749,
     -0.001317071897,
     -0.001459829401,
     -0.001556275491,
     -0.001601607975,
     -0.001592657766,
     -0.001528048757,
     -0.001408300826,
     -0.001235873534,
     -0.001015138041,
     -0.000752284927,
     -0.000455165666,
     -0.000133068586,
      0.000203557772,
      0.000543433464,
      0.000874816474,
      0.001185892385,
      0.001465189374,
      0.001701982987,
      0.001886696908,
      0.002011268516,
      0.002069479133,
      0.002057226274,
      0.001972732523,
      0.001816680817,
      0.001592266424,
      0.001305164283,
      0.000963410056,
      0.000577195376,
      0.000158579794,
     -0.000278868423,
     -0.000720495509,
     -0.001151037307,
     -0.001555130116,
     -0.001917839029,
     -0.002225191913,
     -0.002464692260,
     -0.002625800881,
     -0.002700364014,
     -0.002682970576,
     -0.002571229372,
     -0.002365949250,
     -0.002071212864,
     -0.001694345018,
     -0.001245760838,
     -0.000738710854,
     -0.000188912432,
      0.000385907850,
      0.000966563415,
      0.001533019061,
      0.002065054327,
      0.002542953795,
      0.002948204655,
      0.003264173421,
      0.003476743007,
      0.003574884226,
      0.003551141418,
      0.003402011102,
      0.003128200931,
      0.002734751626,
      0.002231017367,
      0.001630498854,
      0.000950527723,
      0.000211812848,
     -0.000562145107,
     -0.001345754872,
     -0.002112128392,
     -0.002833950566,
     -0.003484391557,
     -0.004038036230,
     -0.004471801456,
     -0.004765806277,
     -0.004904170323,
     -0.004875703491,
     -0.004674471085,
     -0.004300200271,
     -0.003758517257,
     -0.003060996640,
     -0.002225017912,
     -0.001273423764,
     -0.000233986932,
      0.000861306121,
      0.001977136917,
      0.003075880562,
      0.004118746456,
      0.005067004806,
      0.005883259617,
      0.006532732172,
      0.006984515610,
      0.007212756921,
      0.007197732951,
      0.006926777526,
      0.006395029573,
      0.005605973662,
      0.004571746582,
      0.003313195253,
      0.001859675308,
      0.000248587598,
     -0.001475340491,
     -0.003261020178,
     -0.005052184084,
     -0.006788768754,
     -0.008408452187,
     -0.009848315417,
     -0.011046576407,
     -0.011944354282,
     -0.012487408726,
     -0.012627809708,
     -0.012325483631,
     -0.011549593296,
     -0.010279704424,
     -0.008506706761,
     -0.006233451975,
     -0.003475091125,
     -0.000259090275,
      0.003375078870,
      0.007376571117,
      0.011684114052,
      0.016227245397,
      0.020927813133,
      0.025701703080,
      0.030460748400,
      0.035114775081,
      0.039573726591,
      0.043749815624,
      0.047559642892,
      0.050926226969,
      0.053780893172,
      0.056064965084,
      0.057731218987,
      0.058745056577,
      0.059085367751,
      0.058745056577,
      0.057731218987,
      0.056064965084,
      0.053780893172,
      0.050926226969,
      0.047559642892,
      0.043749815624,
      0.039573726591,
      0.035114775081,
      0.030460748400,
      0.025701703080,
      0.020927813133,
      0.016227245397,
      0.011684114052,
      0.007376571117,
      0.003375078870,
     -0.000259090275,
     -0.003475091125,
     -0.006233451975,
     -0.008506706761,
     -0.010279704424,
     -0.011549593296,
     -0.012325483631,
     -0.012627809708,
     -0.012487408726,
     -0.011944354282,
     -0.011046576407,
     -0.009848315417,
     -0.008408452187,
     -0.006788768754,
     -0.005052184084,
     -0.003261020178,
     -0.001475340491,
      0.000248587598,
      0.001859675308,
      0.003313195253,
      0.004571746582,
      0.005605973662,
      0.006395029573,
      0.006926777526,
      0.007197732951,
      0.007212756921,
      0.006984515610,
      0.006532732172,
      0.005883259617,
      0.005067004806,
      0.004118746456,
      0.003075880562,
      0.001977136917,
      0.000861306121,
     -0.000233986932,
     -0.001273423764,
     -0.002225017912,
     -0.003060996640,
     -0.003758517257,
     -0.004300200271,
     -0.004674471085,
     -0.004875703491,
     -0.004904170323,
     -0.004765806277,
     -0.004471801456,
     -0.004038036230,
     -0.003484391557,
     -0.002833950566,
     -0.002112128392,
     -0.001345754872,
     -0.000562145107,
      0.000211812848,
      0.000950527723,
      0.001630498854,
      0.002231017367,
      0.002734751626,
      0.003128200931,
      0.003402011102,
      0.003551141418,
      0.003574884226,
      0.003476743007,
      0.003264173421,
      0.002948204655,
      0.002542953795,
      0.002065054327,
      0.001533019061,
      0.000966563415,
      0.000385907850,
     -0.000188912432,
     -0.000738710854,
     -0.001245760838,
     -0.001694345018,
     -0.002071212864,
     -0.002365949250,
     -0.002571229372,
     -0.002682970576,
     -0.002700364014,
     -0.002625800881,
     -0.002464692260,
     -0.002225191913,
     -0.001917839029,
     -0.001555130116,
     -0.001151037307,
     -0.000720495509,
     -0.000278868423,
      0.000158579794,
      0.000577195376,
      0.000963410056,
      0.001305164283,
      0.001592266424,
      0.001816680817,
      0.001972732523,
      0.002057226274,
      0.002069479133,
      0.002011268516,
      0.001886696908,
      0.001701982987,
      0.001465189374,
      0.001185892385,
      0.000874816474,
      0.000543433464,
      0.000203557772,
     -0.000133068586,
     -0.000455165666,
     -0.000752284927,
     -0.001015138041,
     -0.001235873534,
     -0.001408300826,
     -0.001528048757,
     -0.001592657766,
     -0.001601607975,
     -0.001556275491,
     -0.001459829401,
     -0.001317071897,
     -0.001134225749,
     -0.000918679869,
     -0.000678705776,
     -0.000423150543,
     -0.000161119634,
      0.000098338732,
      0.000346537082,
      0.000575433242,
      0.000777881676,
      0.000947847958,
      0.001080580448,
      0.001172729587,
      0.001222421834,
      0.001229271838,
      0.001194358960,
      0.001120136037,
      0.001010311371,
      0.000869680396,
      0.000703931180,
      0.000519425629,
      0.000322961285,
      0.000121527279,
     -0.000077933933,
     -0.000268765185,
     -0.000444808080,
     -0.000600595923,
     -0.000731516553,
     -0.000833943808,
     -0.000905325765,
     -0.000944239900,
     -0.000950403728,
     -0.000924649322,
     -0.000868857489,
     -0.000785865007,
     -0.000679333499,
     -0.000553602244,
     -0.000413517122,
     -0.000264253710,
     -0.000111129952,
      0.000040581018,
      0.000185819731,
      0.000319915252,
      0.000438718400,
      0.000538735534,
      0.000617218437,
      0.000672232471,
      0.000702698924,
      0.000708401430,
      0.000689960964,
      0.000648792481,
      0.000587026524,
      0.000507414509,
      0.000413215090,
      0.000308068383,
      0.000195856132,
      0.000080566941,
     -0.000033843556,
     -0.000143584121,
     -0.000245153130,
     -0.000335440808,
     -0.000411826032,
     -0.000472242854,
     -0.000515237140,
     -0.000539984676,
     -0.000546305216,
     -0.000534642123,
     -0.000506023535,
     -0.000462015352,
     -0.000404632403,
     -0.000336276248,
     -0.000259623257,
     -0.000177532090,
     -0.000092941582,
     -0.000008767481,
      0.000072197963,
      0.000147366164,
      0.000214440570,
      0.000271478402,
      0.000316943688,
      0.000349739983,
      0.000369238811,
      0.000375274993,
      0.000368138461,
      0.000348543925,
      0.000317598767,
      0.000276741216,
      0.000227687521,
      0.000172354195,
      0.000112801333,
      0.000051138865,
     -0.000010524330,
     -0.000070173419,
     -0.000125931143,
     -0.000176123174,
     -0.000219336379,
     -0.000254427945,
     -0.000280583563,
     -0.000297310837,
     -0.000304447264,
     -0.000302156785,
     -0.000290911119,
     -0.000271449833,
     -0.000244758538,
     -0.000212022197,
     -0.000174577000,
     -0.000133853905,
     -0.000091338404,
     -0.000048512285,
     -0.000006808673,
      0.000032439443,
      0.000068028418,
      0.000098927758,
      0.000124297572,
      0.000143520969,
      0.000156193459,
      0.000162154471,
      0.000161443177,
      0.000154345025,
      0.000141303969,
      0.000122958724,
      0.000100088419,
      0.000073560266,
      0.000044356277,
      0.000013480650,
     -0.000018052768,
     -0.000049249213,
     -0.000079157184,
     -0.000106921579,
     -0.000131781935,
     -0.000153100405,
     -0.000170368058,
     -0.000183232731,
     -0.000191480556,
     -0.000195047234,
     -0.000193998605,
     -0.000188544184,
     -0.000179002293,
     -0.000165801596,
     -0.000149436571,
     -0.000130479703,
     -0.000109525695,
     -0.000087223473,
     -0.000064161804,
     -0.000041014162,
     -0.000018257096,
      0.000003500663,
      0.000023829466,
      0.000042375977,
      0.000058779006,
      0.000072815627,
      0.000084356317,
      0.000093341297,
      0.000099756572,
      0.000103678321,
      0.000105250636,
      0.000104676674,
      0.000102181585,
      0.000098021842,
      0.000092470872,
      0.000085825604,
      0.000078379319,
      0.000070419403,
      0.000062206241,
      0.000053980716,
      0.000045951208,
      0.000038301495,
      0.000031176743,
      0.000024691378,
      0.000018919006,
      0.000028415103
          };





    }

}
