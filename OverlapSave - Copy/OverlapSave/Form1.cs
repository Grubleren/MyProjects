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
using JH.Applications;

namespace OverlapSave
{
    public partial class Form1 : Form
    {
        JH.Applications.Random random;
        WaveIO waveIOMusic;
        FileStream streamh;
        BinaryReader readerh;
        FileStream streamIn;
        BinaryReader reader;
        FileStream streamOut;
        BinaryWriter writer;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int M = 19;
            int N = 1 << M; // FFT size
            int L = N/2; // New samples for each loop
            int P = 480000;

            Complex[] buffer = new Complex[N];
            double[] input = new double[N];
            double[] output = new double[L];
            double[] inp = new double[L];
            double[] outp = new double[L];
            double[] h = new double[P];
            Complex[] hBuf = new Complex[N];

            streamh = new FileStream(@"C:\Users\JHee\decay.wav", FileMode.Open, FileAccess.Read);
            readerh = new BinaryReader(streamh);
            streamIn = new FileStream(@"C:\Users\JHee\musicOrg.wav", FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(streamIn);
            streamOut = new FileStream(@"C:\Users\JHee\musicRT.raw", FileMode.Create, FileAccess.Write);
            writer = new BinaryWriter(streamOut);
        
            WaveIO waveIOh = new WaveIO();
            waveIOh.ReadWaveFileInfo(readerh);
            streamh.Seek(waveIOh.DataStart, SeekOrigin.Begin);
            waveIOh.ReadSamples(readerh, h);

            waveIOMusic = new WaveIO();
            waveIOMusic.ReadWaveFileInfo(reader);
            streamIn.Seek(waveIOMusic.DataStart, SeekOrigin.Begin);

            for (int i = 0; i < P; i++)
            {
                hBuf[i].re = h[i];
            }
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(hBuf);

            random = new JH.Applications.Random();

            for (int i = 0; i < N / 2; i++)
                inp[i] = 0;

            for (int i = 0; i < N / 2; i++)
            {
                buffer[i].re = 0;
                buffer[i].im = 0;
            }

            for (int j = 0; j < 84000; j++)
            {
                if(!Generate(inp))
                {
                    Close();
                    return;
                }
            

                for (int i = N / 2; i < N; i++)
                {
                    buffer[i].re = inp[i - N / 2];
                    buffer[i].im = 0;
                }

                fft.FftForward(buffer);
                for (int i = 0; i < N; i++)
                    buffer[i] *= hBuf[i];
                fft.FftInverse(buffer);

                for (int i = 0; i < L; i++)
                    writer.Write((short)(buffer[i + N - L].re*2e-11));

                for (int i = 0; i < N / 2; i++)
                {
                    buffer[i].re = inp[i];
                    buffer[i].im = 0;
                }

            }
            writer.Close();
        }

        private bool Generate(double[] inp)
        {
            try
            {

                for (int i = 0; i < inp.Length; i++)
                    inp[i] = reader.ReadInt16();
            }
            catch
            {
                reader.Close();
                writer.Close();
                return false;
            }
            return true;
        }
    }
}
