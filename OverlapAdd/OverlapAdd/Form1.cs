using JH.Applications;
using System;
using System.IO;
using System.Windows.Forms;
using Rnd = JH.Applications.Random;


namespace OverlapAdd
{
    public partial class Form1 : Form
    {
        Rnd random = new Rnd(1);
        int N;
        int M = 10;
        FFT fft = new FFT();
        FIR fir = new FIR();
        double[] work;
        double[] coeff;
        Complex[] work1;
        double[] drive;
        double[] drive1;
        double[] addBuffer;
        Complex[] profile;
        double[] buffer;
        double[] auto;
        public Form1()
        {
            InitializeComponent();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            N = 1 << M;
            work = new double[N];
            coeff = new double[N];
            work1 = new Complex[N];
            drive = new double[N];
            drive1 = new double[N];
            addBuffer = new double[N];
            profile = new Complex[N];
            buffer = new double[N];
            auto = new double[N];

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream stream = new FileStream(@"C:\Users\JHee\MyData\data.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 48000;

            for (int i = 100; i < 200; i++)
            {
                profile[i].re = 1;
                profile[i] *= new Complex(Math.Cos(-2 * Math.PI / N * i * 256), Math.Sin(-2 * Math.PI / N * i * 256));
            }
            FftInverse(profile, work);

            for (int k = 0; k < N / 2; k++)
                coeff[k] = work[k] *= 0.5 * (1 - Math.Cos(4 * Math.PI / N * k));// 0.5 * (1 - 1.45875575 * Math.Cos(4 * Math.PI / N * k) + 0.54308792 * Math.Cos(8 * Math.PI / N * k) - 0.08816750 * Math.Cos(12 * Math.PI / N * k) + 0.00390256 * Math.Cos(16 * Math.PI / N * k));
            
            for (int k = N / 2; k < N; k++)
                work[k] = 0;

            FftForward(work, profile);

            fir.Init(coeff, 512);
            random = new Rnd(1);
            double err;
            for (int i = 0; i < 10000; i++)
            {
                GetNextBuffer();

                NewDrive();

                fir.Fir(buffer, drive1, N);

                for (int k = 0; k < N; k++)
                {
                    if ((err = Math.Abs((drive[k] - drive1[k]))) > 1)
                        Console.WriteLine("{0}     {1}     {2}", i, k, err); ;
                }

                for (int k = 0; k < N; k++)
                    writer.Write((short)(5000 * drive[k]));

                if (i > 1000)
                {
                    Hanning(drive);
                    FftForward(drive, work1);

                    for (int k = 0; k < N / 2; k++)
                    {
                        double power = Complex.AbsSqr(work1[k]);
                        auto[k] += power;
                    }

                }
            }
                for (int k = 0; k < N / 2; k++)
                {
                    auto[k] = 10 * Math.Log10(auto[k]);
                }
            
            Close();
        }

        void GetNextBuffer()
        {
            int i;

            for (i = 0; i < N; i++)
                buffer[i] = /*Math.Cos(2 * Math.PI / N * i * 15);*/ random.RandomGauss();

        } // GetNextBuffer

        void FirFiltering(int offset)
        {
            int length = N;
            int length_2 = length / 2;

            _memcpy32(work, 0, buffer, offset, length_2);

            for (int i = 0; i < length_2; i++)
                work[i + length_2] = 0;

            FftForward(work, work1);

            for (int i = 0; i < length / 2+1; i++)
            {
                work1[i] *= profile[i];
            }

            FftInverse(work1, work);

            int filterDelay = 0;

            _memcpy32(drive, offset, work, length - filterDelay, filterDelay);

            _memcpy32(drive, offset + filterDelay, work, 0, length_2 - filterDelay);

            for (int i = 0; i < length_2; i++)
                drive[i + offset] += addBuffer[i];

            _memcpy32(addBuffer, 0, work, length_2 - filterDelay, length_2);

        } // FirFiltering

        void NewDrive()
        {
            int length = N;

            FirFiltering(0);
            FirFiltering(length / 2);

        } // NewDrive

        void _memcpy32(double[] output, int offsetOut, double[] input, int offsetIn, int length)
        {
            for (int i = 0; i < length; i++)
                output[i + offsetOut] = input[i + offsetIn];

        }
        void _memcpy32(Complex[] output, int offsetOut, Complex[] input, int offsetIn, int length)
        {
            for (int i = 0; i < length; i++)
                output[i + offsetOut] = input[i + offsetIn];

        }
        void FftForward(double[] work, Complex[] work1)
        {
            for (int i = 0; i < N; i++)
            {
                work1[i].re = work[i];
                work1[i].im = 0;
            }

            fft.FftForward(work1);

        }
        void FftInverse(Complex[] work1, double[] work)
        {
            for (int i = 1; i < N / 2; i++)
            {
                work1[N - i] = Complex.Conjugate(work1[i]);
            }
            fft.FftInverse(work1);
            for (int i = 0; i < N; i++)
            {
                work[i] = work1[i].re;
            }
        }
        void Hanning(double[] buffer)
        {
            for (int i = 0; i < N; i++)
            {
                buffer[i] *= (1 - Math.Cos(2 * Math.PI / N * i));
            }
        }
    }

}
