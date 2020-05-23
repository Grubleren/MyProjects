using System;
using System.Windows.Forms;
using System.IO;
using JH.Applications;
using JH.Applications;
using System.Threading;


namespace MinPhase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFile = new OpenFileDialog();
            openFile.ShowDialog();
            string path = openFile.FileName;
            string impPath = Path.GetDirectoryName(path) + @"\" + Path.GetFileNameWithoutExtension(path) + ".imp" + Path.GetExtension(path);
            FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);

            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);

            int M = int.Parse(textBox1.Text);
            int N = (int)Math.Pow(2, M);
            Complex[] data = new Complex[N];
            Complex[] magnitudeSq = new Complex[N];

            for (int i = 0; i < waveIO.DataSize / 2; i++)
            {
                data[i].re = reader.ReadInt16();
            }

            stream.Close();

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(data);

            for (int i = 0; i < N; i++)
            {
                magnitudeSq[i].re = Math.Log(Math.Pow(data[i].re, 2) + Math.Pow(data[i].im, 2));
            }

            fft.FftInverse(magnitudeSq);

            for (int i = N / 2 + 1; i < N; i++)
            {
                magnitudeSq[i].re = 0;
            }
            magnitudeSq[0] *= 0.5;
            magnitudeSq[N / 2] *= 0.5;

            fft.FftForward(magnitudeSq);

            Complex[] imp = new Complex[N];

            for (int i = 0; i < N; i++)
            {
                imp[i] = Math.Exp(magnitudeSq[i].re) * new Complex(Math.Cos(magnitudeSq[i].im), Math.Sin(magnitudeSq[i].im));
            }

            fft.FftInverse(imp);
            fft.Free();
            waveIO.SaveRealPart(impPath, imp, 0.1);
            Close();
        }
    }
}
