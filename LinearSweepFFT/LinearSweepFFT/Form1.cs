using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

using User.Wave_IO;
using User.Ipp_Wrapper;
using User.Registry_Edit;

namespace LinearSweepFFT
{
    public unsafe partial class Form1 : Form
    {
        const string pathItem = "Path";
        const string regKey = @"Bruel and Kjaer\Sweep generator";

        string path;

        public Form1()
        {
            InitializeComponent();
            saveFileDialog = new SaveFileDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int samplingFrequency = 65536;
            double sweepTime = 10;
            double startFrequency = 500;
            double stopFrequency = 10500;
            double sweepRate = (stopFrequency - startFrequency) / sweepTime;
            double deltaT = 1.0 / samplingFrequency;
            int noSamples = (int)(sweepTime * samplingFrequency);
            int M = (int)Math.Round(Math.Log10(noSamples) / Math.Log10(2));
            int N = (int)Math.Pow(2, M);
            if (N < noSamples)
            {
                M += 1;
                N *= 2;
            }

            M += 1;
            N *= 2;

            double maxLevel = 30000;

            Complex[] dataIn = new Complex[N];
            Complex[] dataOut = new Complex[N];
            Complex[] response = new Complex[N];

            int fadeInSamples = 10000;
            int fadeOutSamples = 10000;

            for (int i = 0; i < noSamples; i++)
            {
                double t = i * deltaT;
                dataIn[i].re = maxLevel * Math.Sin(2 * Math.PI * t * (0.5 * sweepRate * t + startFrequency));
                if (i < fadeInSamples)
                    dataIn[i].re *= 0.5 * (1 - Math.Cos(Math.PI / fadeInSamples * i));
                if (i >= noSamples - fadeOutSamples)
                    dataIn[i].re *= 0.5 * (1 - Math.Cos(Math.PI / fadeOutSamples * (i - noSamples)));
            }
            for (int i = 0; i < noSamples; i++)
            {
                double t = i * deltaT;
                dataOut[i].re = maxLevel * Math.Sin(0.5 * 2 * Math.PI * t * (0.5 * sweepRate * t + startFrequency));
                if (i < fadeInSamples)
                    dataOut[i].re *= 0.5 * (1 - Math.Cos(Math.PI / fadeInSamples * i));
                if (i >= noSamples - fadeOutSamples)
                    dataOut[i].re *= 0.5 * (1 - Math.Cos(Math.PI / fadeOutSamples * (i - noSamples)));
            }

            WaveIO waveIO = new WaveIO(samplingFrequency, WaveIO.SweepTypes.Linear, sweepTime, startFrequency, -1, stopFrequency);
            waveIO.SaveRealPart("C:/1Intime.wav", dataIn, 0.1);
            waveIO.SaveRealPart("C:/1Outtime.wav", dataOut, 0.1);

            IppState ippState;
            ippState.State = IntPtr.Zero;
            IppWrapper.ippsFFTInitAlloc_C_64fc(ref ippState, M, FFTFactor.IPP_FFT_DIV_INV_BY_N, IppHintAlgorithm.ippAlgHintNone);

            fixed (Complex* pDataGenerator = dataIn)
            {
                IppWrapper.ippsFFTFwd_CToC_64fc_I(pDataGenerator, ippState, null);
            }
            fixed (Complex* pDataResponse = dataOut)
            {
                IppWrapper.ippsFFTFwd_CToC_64fc_I(pDataResponse, ippState, null);
            }

            waveIO.SaveMagnitude("C:/1In.wav", dataIn, 0.1);
            waveIO.SaveMagnitude("C:/1Out.wav", dataOut, 0.1);

            fadeInSamples = (int)Math.Round(2 * startFrequency / samplingFrequency * N);
            fadeOutSamples = fadeInSamples;
            int endResponse = (int)Math.Round(0.5*0.9*stopFrequency / samplingFrequency * N);

            for (int i = 0; i < N; i++)
            {
                double crossRe = dataOut[i].re * dataIn[i].re + dataOut[i].im * dataIn[i].im;
                double crossIm = -dataOut[i].re * dataIn[i].im + dataOut[i].im * dataIn[i].re;
                double autoIn = dataIn[i].re * dataIn[i].re + dataIn[i].im * dataIn[i].im;
                response[i].re = crossRe / autoIn;
                response[i].im = crossIm / autoIn;
                if (i < fadeInSamples)
                {
                    response[i].re = 0.0001;
                    response[i].im = 0;
                }
                if (i >= endResponse)
                {
                    response[i].re = 0.0001;
                    response[i].im = 0;
                }
            }

            saveFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(pathItem);
            saveFileDialog.FileName = "";
            saveFileDialog.DefaultExt = "wav";
            DialogResult result = saveFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = saveFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(pathItem, path);

                waveIO.SaveMagnitude(path, response, 0.1);
            }

            fixed (Complex* pResponse = response)
            {
                IppWrapper.ippsFFTInv_CToC_64fc_I(pResponse, ippState, null);
            }


            saveFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(pathItem);
            saveFileDialog.FileName = "";
            saveFileDialog.DefaultExt = "wav";
            result = saveFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = saveFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(pathItem, path);

                waveIO.SaveRealPart(path, response, 10000000);
            }


        }

    }
}
