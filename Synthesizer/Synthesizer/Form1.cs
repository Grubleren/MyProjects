using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;


namespace JH.Applications
{
    public partial class Form1 : Form
    {
        Complex[] toneColor;
        int nColors = 10;
        double[] tone;
        int length=480000;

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
            Init();
            Generate();
        }

        private void Generate()
        {
            int fs = 48000;
            double f = 110;
            double halfTone = Math.Pow(2, 1.0 / 12);

            tone = new double[length];
            double[] y = new double[nColors];
            double[] y_1 = new double[nColors];
            double[] y_2 = new double[nColors];
            double[] a = new double[nColors];
            int k = 0;
            double [] freq = new double[10];
            freq[0] = 110;
            freq[1] = freq[0]*halfTone*halfTone;
            freq[2] = freq[1] * halfTone * halfTone;
            freq[3] = freq[2] * halfTone;
            freq[4] = freq[3] * halfTone * halfTone;
            freq[5] = freq[4] * halfTone * halfTone;
            freq[6] = freq[5] / halfTone / halfTone;
            freq[7] = freq[6] / halfTone / halfTone;
            freq[8] = freq[7];
            freq[9] = freq[8] / halfTone; 
            for (int j = 0; j < length; j++)
            {
                if (j % 48000 == 0)
                {
                    f = freq[k];
                    k++;
                    for (int i = 0; i < nColors; i++)
                    {
                        a[i] = 2 * Math.Cos(2 * Math.PI / fs * f * (i + 1));
                        y_1[i] = Math.Cos(Math.Atan2(toneColor[i].im, toneColor[i].re) - 2 * Math.PI / fs * f * (i + 1));
                        y_2[i] = Math.Cos(Math.Atan2(toneColor[i].im, toneColor[i].re) - 2 * 2 * Math.PI / fs * f * (i + 1));
                    }
                }
                double sum = 0;
                for (int i = 0; i < nColors; i++)
                {
                    y[i] = a[i] * y_1[i] - y_2[i];
                    y_2[i] = y_1[i];
                    y_1[i] = y[i];
                    sum += Math.Sqrt(Complex.AbsSqr(toneColor[i])) * y[i];
                }
                tone[j] = sum * Weight(j);
            }

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs;
            waveIO.SaveRealData("c:/users/jhee/tone.wav", tone, 1e-8);
            Invoke(new Action( Close));
        }

        double Weight(int i)
        {
            int j = i % 48000;
            return Math.Exp(-j/48000.0*4);
        }

        private void Init()
        {
            FileStream stream = new FileStream("c:/users/jhee/desktop/sam.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            double[] sample = new double[waveIO.DataSize / waveIO.BlockAlign];

            int M = 14;
            int N = 1 << M;
            Complex[] spectrum = new Complex[N];
            waveIO.ReadSamples(reader, sample);
            for (int i = 0; i < N; i++)
                spectrum[i].re = sample[i];

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(spectrum);
            fft.Free();

            toneColor = new Complex[nColors];
            for (int i = 0; i < nColors; i++)
                toneColor[i] = spectrum[(int)((i+1)*178.6)]*(Math.Cos(Math.PI/nColors*i)+1);
        }
    }
}