using JH.Applications;
using JH.Applications;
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

namespace HearingAid
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int fs = 48000;
            int M = 10;
            int N = 1 << M;
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            Complex[] spectrum = new Complex[N];
            double[] coef = new double[N];
            double[] input = new double[N];
            double[] output = new double[N];

            spectrum[0].re = 1;
            for (int i = 1; i <= N / 2; i++)
            {
                double f = (double)fs / N * i;
                if (f < 500)
                {
                    spectrum[i].re = 1;
                    spectrum[N - i].re = spectrum[i].re;
                }
                else if (f < 8000)
                {
                    spectrum[i].re = Math.Pow(10, (f - 500) / 4500 * 0.5);
                    spectrum[N - i].re = spectrum[i].re;
                }
                else
                {
                    spectrum[i].re = Math.Pow(10, (8000.0 - 500) / 4500 * 0.5);
                    spectrum[N - i].re = spectrum[i].re;
                }


            }
            for (int i = 0; i < N; i++)
            {
                spectrum[i] *= new Complex(Math.Cos(Math.PI * i), -Math.Sin(Math.PI * i));
            }

            fft.FftInverse(spectrum);
            fft.Free();
            double sum = 0;
            for (int i = 0; i < N; i++)
            {
                sum += spectrum[i].re;
                coef[i] = spectrum[i].re;
            }

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs;

            waveIO.SaveRealPart("fir.wav", spectrum, 0.00001);

            FIR fir = new FIR();
            fir.Init(coef, coef.Length);

            FileStream streamIn = new FileStream("data.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);
            FileStream streamOut = new FileStream("dataOut.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            waveIO.ReadWaveFileInfo(reader);
            WaveIO waveIOSave = new WaveIO();
            waveIOSave.SamplingFrequency = waveIO.SamplingFrequency;
            waveIOSave.SaveWaveHeader(writer, 50 * 48 * N, 1);
            streamIn.Seek(waveIO.DataStart, SeekOrigin.Begin);

            for (int i = 0; i < 50 * 48; i++)
            {
                waveIO.ReadSamples(reader, input);

                fir.Fir(input, output, input.Length);

                for (int j = 0; j < N; j++)
                {
                    writer.Write((short)(output[j] / 65536/ 10*36));
                }
            }

            writer.Close();
            reader.Close();
            Close();
        }
    }
}
