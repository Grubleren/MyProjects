using System;
using System.Windows.Forms;
using System.IO;
using System.ComponentModel;

using JH.Applications;
using JH.Applications;

namespace JH.Applications
{
    public partial class MinimumPhaseImpForm : Form
    {
        bool outputFolderSelected;
        string selectedOutputFolder;

        const string musicItem = "Musik";
        string musicPath;
        string impulseResponseMagPath;
        string impulseResponseMagPathB;
        string impulseResponsePath;
        string cepstrumResponsePath;
        string magnitudePath;
        string magnitudePath1;
        string rmsPath;

        public MinimumPhaseImpForm()
        {
            InitializeComponent();
            openFileDialog = new OpenFileDialog();
            folderBrowserDialog = new FolderBrowserDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                selectedOutputFolder = folderBrowserDialog.SelectedPath;
                outputFolderSelected = true;
            }
            else
                outputFolderSelected = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!outputFolderSelected)
            {
                MessageBox.Show("No output folder selected");
                return;
            }

            const string musicItem = "Musik";

            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(musicItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                musicPath = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(musicItem, musicPath);
                impulseResponseMagPath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " impMag" + Path.GetExtension(musicPath);
                impulseResponseMagPathB = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " impMagB" + Path.GetExtension(musicPath);
                impulseResponsePath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " imp" + Path.GetExtension(musicPath);
                cepstrumResponsePath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " cep" + Path.GetExtension(musicPath);
                magnitudePath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " mag" + Path.GetExtension(musicPath);
                magnitudePath1 = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " mag1" + Path.GetExtension(musicPath);
                rmsPath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " rms" + Path.GetExtension(musicPath);

                if (CalculateMinimumPhaseImp())
                    MessageBox.Show("Calculation OK");
                else
                    MessageBox.Show("Music duration too short");
            }
            else
                MessageBox.Show("No music selected");
        }

        private bool CalculateMinimumPhaseImp()
        {

            FileStream streamIn;
            BinaryReader reader;
            WaveIO waveIOin;
            WaveIO waveIOout;
            int M = 18;
            int N = 1 << M;

            streamIn = new FileStream(musicPath, FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(streamIn);

            waveIOin = new WaveIO();
            waveIOout = new WaveIO();

            waveIOin.ReadWaveFileInfo(reader);
            if (waveIOin.DataSize / waveIOin.BlockAlign < N)
                return false;

            streamIn.Seek(waveIOin.DataStart, SeekOrigin.Begin);

            int overlapFactor = 4;
            int shift = N / overlapFactor;
            int blockAlign = waveIOin.BlockAlign;

            double[] buffer1 = new double[N];
            double[] buffer2 = new double[N];
            Complex[] timeSignal = new Complex[N];
            Complex[] autoSpectrum = new Complex[N];
            double[] hanning = new double[N];

            for (int i = 0; i < N; i++)
            {
                hanning[i] = 1 - Math.Cos(2 * Math.PI / N * i);
            }

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            int count = 0;

            waveIOin.ReadSamples(reader, buffer1);
            waveIOin.ReadSamples(reader, buffer1);

            double max1 = double.MinValue;
            double min1 = double.MaxValue;
            double sum;
            while ((streamIn.Length - streamIn.Position) / blockAlign > N)
            {
                waveIOin.ReadSamples(reader, buffer2);

                for (int j = 0; j < overlapFactor; j++)
                {
                    int delay = shift * j;

                    FormTimeSignal(delay, buffer1, buffer2, timeSignal);

                    for (int i = 0; i < N; i++)
                    {
                        timeSignal[i].re *= hanning[i];
                        timeSignal[i].im = 0;
                    }

                    fft.FftForward(timeSignal);

                    sum = 0;
                    for (int i = 0; i <= N / 2; i++)
                        sum += Math.Sqrt(timeSignal[i].re * timeSignal[i].re + timeSignal[i].im * timeSignal[i].im);
                    sum = sum * 2 / N;
                    max1 = Math.Max(max1, sum);
                    min1 = Math.Min(min1, sum);

                    for (int i = 0; i <= N / 2; i++)
                    {
                        double ampl = Math.Sqrt(timeSignal[i].re * timeSignal[i].re + timeSignal[i].im * timeSignal[i].im);
                        autoSpectrum[i].re += ampl / sum;
                    }

                    count++;
                }

                double[] temp = buffer1;
                buffer1 = buffer2;
                buffer2 = temp;

            }
            int n0, n1, n2, n3, n4, n5;

            for (int i = 0; i <= N / 2; i++)
                autoSpectrum[i].re /= count;

            double min = double.MaxValue;
            for (int i = 0; i <= N/2; i++)
                if (autoSpectrum[i].re > 0 && autoSpectrum[i].re < min)
                    min = autoSpectrum[i].re;

            for (int i = 0; i <= N/2; i++)
                if (autoSpectrum[i].re == 0)
                    autoSpectrum[i].re = min;

            waveIOout.SamplingFrequency = (int)Math.Round((double)N / waveIOin.SamplingFrequency);
            waveIOout.SaveRealPart(rmsPath, autoSpectrum, 1e-9);
            waveIOout.SaveMagnitude(magnitudePath, autoSpectrum, 0);

            for (int i = 0; i <= N/2; i++)
                autoSpectrum[i].re = 2 * Math.Log(autoSpectrum[i].re);
  
            n0 = (int)(20.0 / waveIOin.SamplingFrequency * N);
            for (int i = 0; i <= n0; i++)
                autoSpectrum[i].re *= 0.5 * (1 - Math.Cos(Math.PI / n0 * i));

            n1 = (int)(10000.0 / waveIOin.SamplingFrequency * N);
            for (int i = n1; i <= N/2; i++)
                autoSpectrum[i].re *= 0.5 * (1 + Math.Cos(Math.PI / (N/2-n1) * (i - n1)));

            for (int i = 1; i < N / 2; i++)
                autoSpectrum[N - i].re = autoSpectrum[i].re;

            waveIOout.SamplingFrequency = (int)Math.Round((double)N / waveIOin.SamplingFrequency);
            waveIOout.SaveRealPart(magnitudePath1, autoSpectrum, 1000);


            fft.FftInverse(autoSpectrum);
            autoSpectrum[0] *= 0.5;
            n2 = 00;
            n3 = 0000;
            n4 = 125000;
            n5 = 130000;
            for (int i = 0; i < n2; i++)
            {
                autoSpectrum[i] = new Complex(0, 0);
            }
            for (int i = n2; i < n3; i++)
            {
                autoSpectrum[i] *= 0.5 * (1 - Math.Cos(Math.PI /(n3-n2) * (i-n2)));
            }
            for (int i = n4; i < n5; i++)
            {
                autoSpectrum[i] *= 0.5 * (1 + Math.Cos(Math.PI / (n5-n4) * (i-n4)));
            }
            for (int i = n5; i < N; i++)
                autoSpectrum[i] = new Complex(0,0);

            waveIOout.SamplingFrequency = waveIOin.SamplingFrequency;
            waveIOout.SaveRealPart(cepstrumResponsePath, autoSpectrum, 100000);

            fft.FftForward(autoSpectrum);

            for (int i = 0; i < N / 2; i++)
            {
                autoSpectrum[i] = Math.Exp(autoSpectrum[i].re) *new Complex(Math.Cos(autoSpectrum[i].im), Math.Sin(autoSpectrum[i].im));
                autoSpectrum[i + N / 2] = new Complex(0, 0);
            }

            for (int i = 0; i <= n0; i++)
                autoSpectrum[i] = new Complex(0,0);

            for (int i = n1; i < N; i++)
                autoSpectrum[i] = new Complex(0, 0);


            waveIOout.SamplingFrequency = (int)Math.Round((double)N / waveIOin.SamplingFrequency);
            waveIOout.SaveMagnitude(magnitudePath, autoSpectrum, 0);
            fft.FftInverse(autoSpectrum);

            int skip = (int)(0.005 * waveIOin.SamplingFrequency);
            double max = double.MinValue;
            for (int i = skip; i < N; i++)
            {
                if (Math.Abs(autoSpectrum[i].re) > max)
                    max = Math.Abs(autoSpectrum[i].re);
            }
            double factor = 30000 / max;
            for (int i = skip; i < N; i++)
                autoSpectrum[i - skip] = autoSpectrum[i] * factor;
            for (int i = N - skip; i < N; i++)
                autoSpectrum[i] = new Complex(0, 0);

            waveIOout.SamplingFrequency = waveIOin.SamplingFrequency;
            waveIOout.SaveRealPart(impulseResponsePath, autoSpectrum, 1);
            waveIOout.SaveMagnitude(impulseResponseMagPath, autoSpectrum, -30);

            timeSignal = new Complex[N];
            for (int i = 0; i < N / 2 - 1; i++)
            {
                timeSignal[N / 2 - i - 2].re = timeSignal[N / 2 - i - 1].re + autoSpectrum[N / 2 - i - 1].re * autoSpectrum[N / 2 - i - 1].re;
            }
            for (int i = 0; i < N / 2 - 1; i++)
            {
                timeSignal[i].re = Math.Sqrt(timeSignal[i].re);
            }
            waveIOout.SaveMagnitude(impulseResponseMagPathB, timeSignal, 30);

            return true;
        }

        private void FormTimeSignal(int delay, double[] buffer1, double[] buffer2, Complex[] timeSignal)
        {
            int delay_N = buffer1.Length - delay;

            for (int i = delay; i < buffer1.Length; i++)
                timeSignal[i - delay].re = buffer1[i];

            for (int i = 0; i < delay; i++)
                timeSignal[i + delay_N].re = buffer2[i];
        }


    }
}
