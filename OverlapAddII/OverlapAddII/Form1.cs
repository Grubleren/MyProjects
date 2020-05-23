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

namespace OverlapAddII
{
    public partial class Form1 : Form
    {
        Random random;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int L = 512; // New samples for each loop
            int M = 10;
            int N = 1 << M; // FFT size
            int P = N - L + 1; // Filter langth must be P <= N - L + 1

            Complex[] buffer = new Complex[N];
            double[] output = new double[L];
            double[] inp = new double[L];
            double[] outp = new double[L];
            double[] addBuffer = new double[N - L];
            double[] h = new double[P];
            Complex[] hBuf = new Complex[N];

            for (int i = 0; i < P; i++)
            {
                h[i] = Math.Exp(-(double)i / P);
                hBuf[i].re = h[i];
            }
            FFT fft = new FFT();
            FIR fir = new FIR();
            fir.Init(h, P);
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(hBuf);
            random = new Random(1);

            for (int j = 0; j < 1000; j++)
            {
                Generate(inp);

                fir.Fir(inp, outp, L);

                for (int i = 0; i < L; i++)
                {
                    buffer[i].re = inp[i];
                    buffer[i].im = 0;
                }

                for (int i = L; i < N; i++)
                {
                    buffer[i].re = 0;
                    buffer[i].im = 0;
                }

                fft.FftForward(buffer);
                for (int i = 0; i < N; i++)
                    buffer[i] *= hBuf[i];
                fft.FftInverse(buffer);

                for (int i = 0; i < N - L; i++)
                    buffer[i].re += addBuffer[i];

                for (int i = 0; i < N - L; i++)
                    addBuffer[i] = buffer[i + L].re;

                for (int i = 0; i < L; i++)
                    output[i] = buffer[i].re;

                for (int i = 0; i < L; i++)
                {
                    if (Math.Abs(output[i] - outp[i]) > 1e-11)
                        Console.WriteLine(output[i] - outp[i]);
                }
            }

            // Only valid for L = N / 2, buffer input is thus not used
            fir.Init(h, P);
            random = new Random(1);

            for (int i = 0; i < N / 2; i++)
                inp[i] = 0;

            for (int i = N / 2; i < N; i++)
            {
                buffer[i].re = 0;
                buffer[i].im = 0;
                addBuffer[i - N / 2] = 0;
            }

            for (int j = 0; j < 1000; j++)
            {
                Generate(inp);

                fir.Fir(inp, outp, L);

                for (int i = 0; i < N / 2; i++)
                {
                    buffer[i].re = inp[i];
                    buffer[i].im = 0;
                }

                fft.FftForward(buffer);
                for (int i = 0; i < N; i++)
                    buffer[i] *= hBuf[i];
                fft.FftInverse(buffer);

                for (int i = 0; i < N / 2; i++)
                    output[i] = buffer[i].re + addBuffer[i];

                for (int i = 0; i < N / 2; i++)
                    addBuffer[i] = buffer[i + N / 2].re;

                for (int i = N / 2; i < N; i++)
                {
                    buffer[i].re = 0;
                    buffer[i].im = 0;
                }

                for (int i = 0; i < L; i++)
                {
                    if (Math.Abs(output[i] - outp[i]) > 1e-11)
                        Console.WriteLine(output[i] - outp[i]);
                }
            }
        }

        private void Generate(double[] inp)
        {
            for (int i = 0; i < inp.Length; i++)
                inp[i] = random.NextDouble();
        }
    }
}
