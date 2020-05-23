using System;
using System.Windows.Forms;
using System.IO;
using JH.Applications;
using JH.Applications;

namespace FFTCSharp
{
    public partial class FFTCSharp : Form
    {
        int M;
        int N;

        Complex[] W;
        Complex[] Y;
        double[] X;

        public FFTCSharp()
        {
            InitializeComponent();

            M = 14;
            N = 1 << M;
            W = new Complex[N / 2];
            Y = new Complex[N];
            X = new double[N];

            TwidleFactors(N, W);
        } // FFTCSharp

        private void FFTCSharp_Load(object sender, EventArgs e)
        {
            double frequency = 10.0;

            for (int i = 0; i < N; i++)
                X[i] = Math.Sqrt(2.0) * Math.Cos(2 * Math.PI / N * i * frequency); // RMS == 1, 0 dB
            FileStream stream = new FileStream(@"C:\Users\JHee\AndroidEclipse\SweepMethods\Test\frfc.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            for (int i = 0; i < stream.Length / 2 / 8;i++ )
            {
                Y[i].re = reader.ReadDouble();
                Y[i].im = reader.ReadDouble();
            }
                //Uniform(M, X, Y); // or Hanning
             //   Hanning(M, X, Y);
                WaveIO waveIO = new WaveIO();
                waveIO.SamplingFrequency = 2000;
                waveIO.SaveMagnitude(@"C:\Users\JHee\AndroidEclipse\SweepMethods\Test\frffft.wav", Y, 50);
                FFT fft = new FFT();
                fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
                fft.FftInverse(Y);
            //FFTComplexForward(M, Y, W);
                waveIO.SamplingFrequency = 48000;
            waveIO.SaveMagnitude(@"C:\Users\JHee\AndroidEclipse\SweepMethods\Test\impfft.wav", Y, -50);
            waveIO.SaveImagPart(@"C:\Users\JHee\AndroidEclipse\SweepMethods\Test\impfftreal.wav", Y, 1);
            double scale = 2.0 / N / N;
            for (int i = 0; i < 15; i++)
            {
                double power = scale * (Y[i].re * Y[i].re + Y[i].im * Y[i].im);
                if (i == 0)
                    power /= 2;
                Console.WriteLine("{0:0.000}", 10 * Math.Log10(power));
            }
        } // FFTCSharp_Load

        private void Hanning(int M, double[] X, Complex[] Y)
        {
            int N = 1 << M;

            for (int i = 1; i < N / 2; i++)
            {
                Y[BitReverse(M, i)].re = X[i] * (1 - W[i].re);
                Y[BitReverse(M, N - i)].re = X[N - i] * (1 - W[i].re);
                Y[i].im = 0;
                Y[N - i].im = 0;
            }

            Y[0].re = 0;
            Y[1].re = X[N / 2] * 2;
            Y[0].im = 0;
            Y[N / 2].im = 0;
        } // Hanning

        private void Uniform(int M, double[] X, Complex[] Y)
        {
            int N = 1 << M;

            for (int i = 1; i < N / 2; i++)
            {
                Y[BitReverse(M, i)].re = X[i];
                Y[BitReverse(M, N - i)].re = X[N - i];
                Y[i].im = 0;
                Y[N - i].im = 0;
            }

            Y[0].re = X[0];
            Y[1].re = X[N / 2];
            Y[0].im = 0;
            Y[N / 2].im = 0;
        } // Uniform


        private void TwidleFactors(int N, Complex[] W)
        {
            for (int i = 0; i < N / 2; i++)
            {
                W[i].re = Math.Cos(2 * Math.PI / N * i);
                W[i].im = -Math.Sin(2 * Math.PI / N * i);
            }
        } // TwidleFactors

        private int BitReverse(int M, int num)
        {
            int result = 0;

            for (int i = 0; i < M; i++)
            {
                result = (result << 1) + (num & 1);
                num = num >> 1;
            }
            return result;
        } // BitReverse

        private void FFTComplexForward(int M, Complex[] Y, Complex[] W)
        {
            int N = 1 << M;
            int l1;
            int l2 = 1;

            Complex T;
            Complex w;

            int phi = 0;
            int dphi = N >> 1;

            for (int l = 0; l < M; l++)
            {
                l1 = l2;
                l2 <<= 1;
                phi = 0;
                for (int j = 0; j < l1; j++)
                {
                    w = W[phi];
                    for (int i = j; i < N; i += l2)
                    {
                        int i1 = i + l1;

                        T.re = Y[i1].re * w.re - Y[i1].im * w.im;
                        T.im = Y[i1].re * w.im + Y[i1].im * w.re;

                        Y[i1].re = Y[i].re - T.re;
                        Y[i1].im = Y[i].im - T.im;
                        Y[i].re += T.re;
                        Y[i].im += T.im;
                    }
                    phi += dphi;
                }
                dphi >>= 1;
            }
        } // FFTComplexForward

    }
}

