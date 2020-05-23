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
using JH.Applications;
using System.Threading;
using System.IO;

namespace StereoAnalysis
{
    public partial class Form1 : Form
    {
        int M = 10;
        int N;

        public Form1()
        {
            InitializeComponent();
            N = 1 << M;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Start));
            thread.Start();
        }

        private void Start()
        {
            double[] left = new double[N];
            double[] right = new double[N];
            Complex[] instL = new Complex[N];
            Complex[] instR = new Complex[N];
            Complex[] cross = new Complex[N];
            Complex[] autoR = new Complex[N];
            Complex[] autoL = new Complex[N];
            double[] phase = new double[N];
            Complex[] frf = new Complex[N];

            FileStream stream = new FileStream(@"C:\Users\Jens Hee\Desktop\MadeStereo.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            long K = waveIO.DataSize / waveIO.BlockAlign / N;
            reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            for (int i = 0; i < K; i++)
            {
                waveIO.ReadSamples(reader, left, right);
                Hanning(left, instL);
                Hanning(right, instR);
                fft.FftForward(instL);
                fft.FftForward(instR);
                Cross(instL, instR, cross);
                Cross(instL, instL, autoL);
                Cross(instR, instR, autoR);
            }
            Frf(cross, autoR, frf);
            waveIO.SamplingFrequency = 21;
            waveIO.SaveMagnitude("C:/frf.wav", frf, 0);
            Phase(cross, phase);
            fft.FftInverse(cross);

            fft.Free();

        }

        private void Phase(Complex[] cross, double[] phase)
        {
            for (int i = 0; i < N; i++)
            {
                phase[i] = Math.Atan2(cross[i].im, cross[i].re) * 180 / Math.PI;
            }
        }

        private void Frf(Complex[] cross, Complex[] auto, Complex[] frf)
        {
            for (int i = 0; i < N; i++)
            {
                frf[i] = cross[i] / auto[i];
            }
        }

        private void Cross(Complex[] instL, Complex[] instR, Complex[] cross)
        {
            for (int i = 0; i < N; i++)
            {
                cross[i] += instL[i] * Complex.Conjugate(instR[i]);
            }
        }

        private void Hanning(double[] right, Complex[] cmplx)
        {
            for (int i = 0; i < N; i++)
            {
                cmplx[i].re = right[i] * (1 - Math.Cos(2 * Math.PI / N * i));
                cmplx[i].im = 0;
            }
        }
    }
}
