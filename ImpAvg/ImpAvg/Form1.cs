using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using JH.Applications;
using System.IO;
using JH.Applications;

namespace ImpAvg
{
    public partial class Form1 : Form
    {
        bool outputFolderSelected;
        string selectedOutputFolder;

        const string musicItem = "Musik";
        string musicPath;
        string impulseResponseMagPath;
        string impulseResponsePath;
        string cepstrumResponsePath;
        string magnitudePath;
        string rmsPath;

        public Form1()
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
                impulseResponsePath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " imp" + Path.GetExtension(musicPath);
                cepstrumResponsePath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " cep" + Path.GetExtension(musicPath);
                magnitudePath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " mag" + Path.GetExtension(musicPath); ;
                rmsPath = selectedOutputFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " rms" + Path.GetExtension(musicPath); ;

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
            int N = (int)Math.Pow(2, M);

            streamIn = new FileStream(musicPath, FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(streamIn);

            waveIOin = new WaveIO();
            waveIOout = new WaveIO();

            waveIOin.ReadWaveFileInfo(reader);
            if (waveIOin.DataSize / waveIOin.BlockAlign < N)
                return false;

            streamIn.Seek(waveIOin.DataStart, SeekOrigin.Begin);

            int blockAlign = waveIOin.BlockAlign;

            double[] buffer1 = new double[N];
            double[] buffer2 = new double[N];
            double[] impResp = new double[N];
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

            while (streamIn.Length - streamIn.Position > blockAlign * N)
            {
                waveIOin.ReadSamples(reader, buffer2);

                FormTimeSignal(N, buffer1, buffer2, timeSignal);

                for (int i = 0; i < N; i++)
                {
                    timeSignal[i].re *= hanning[i];
                    timeSignal[i].im = 0;
                }

                fft.FftForward(timeSignal);

                for (int i = 0; i < N; i++)
                {
                    autoSpectrum[i].re = timeSignal[i].re * timeSignal[i].re + timeSignal[i].im * timeSignal[i].im;
                    autoSpectrum[i].im = 0;
                }


                double min = double.MaxValue;
                for (int i = 0; i < N; i++)
                    if (autoSpectrum[i].re != 0 && autoSpectrum[i].re < min)
                        min = autoSpectrum[i].re;

                for (int i = 0; i < N; i++)
                    if (autoSpectrum[i].re == 0)
                        autoSpectrum[i].re = min;

                for (int i = 0; i < N; i++)
                    autoSpectrum[i].re = Math.Log(autoSpectrum[i].re);

                fft.FftInverse(autoSpectrum);

                for (int i = N / 2 + 1; i < N; i++)
                {
                    autoSpectrum[i] = new Complex(0, 0);
                }

                autoSpectrum[0] *= 0.5;
                autoSpectrum[N / 2] *= 0.5;

                fft.FftForward(autoSpectrum);

                for (int i = 0; i < N / 2; i++)
                {
                    autoSpectrum[i] = Math.Exp(autoSpectrum[i].re) * new Complex(Math.Cos(autoSpectrum[i].im), Math.Sin(autoSpectrum[i].im));
                    autoSpectrum[i + N / 2] = new Complex(0, 0);
                }

                fft.FftInverse(autoSpectrum);

                for (int i = 0; i < N; i++)
                    impResp[i] += autoSpectrum[i].re;


                count++;
                double[] temp = buffer1;
                buffer1 = buffer2;
                buffer2 = temp;
            }

            int skip = 0;// (int)(0.002 * waveIOin.SamplingFrequency);
            double max = double.MinValue;
            for (int i = skip; i < N; i++)
            {
                if (Math.Abs(impResp[i]) > max)
                    max = Math.Abs(impResp[i]);
            }
            double factor = 30000 / max;
            for (int i = skip; i < N; i++)
                impResp[i - skip] = impResp[i] * factor;
            for (int i = N - skip; i < N; i++)
                impResp[i] = 0;

            waveIOout.SamplingFrequency = waveIOin.SamplingFrequency;
            waveIOout.SaveRealData(impulseResponsePath, impResp, 1);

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
