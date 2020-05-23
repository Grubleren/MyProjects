using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;

using JH.Applications;
using  JH.Applications;

namespace IR_calculated_from_esweep
{
    public unsafe partial class Form1 : Form
    {
        const string generatorItem = "Generator";
        const string responseItem = "Response";
        const string samplingFrequencyItem = "SampingFrequency";
        const string sweepTimeItem = "SweepTime";
        const string sweepStartItem = "SweepStart";
        const string betaItem = "Beta";
        const string taperStartItem = "TaperStart";
        const string taperStopItem = "TaperStop";
        const string noPeriodsItem = "NoPeriods";
        const string delayItem = "Delay";

        int samplingFrequency;
        double sweepTime;
        double sweepStart;
        double sweepStop;
        double taperStartFrequency;
        double taperStopFrequency;
        double beta;
        double dF;
        int noPeriods;
        double deltaT;
        int dataLength;
        double delay;
        FileStream streamGenerator;
        BinaryReader readerGenerator;
        FileStream streamResponse;
        BinaryReader readerResponse;
        string generatorPath;
        string responsePath;

        public Form1()
        {
            InitializeComponent();
            generatorPath = RegistryEdit.ReadRegistryEntry(generatorItem);
            responsePath = RegistryEdit.ReadRegistryEntry(responseItem);
            string s = RegistryEdit.ReadRegistryEntry(betaItem);
            textBox1.Text = RegistryEdit.ReadRegistryEntry(samplingFrequencyItem);
            textBox2.Text = RegistryEdit.ReadRegistryEntry(sweepTimeItem);
            textBox3.Text = RegistryEdit.ReadRegistryEntry(sweepStartItem);
            textBox4.Text = s;
            textBox5.Text = RegistryEdit.ReadRegistryEntry(taperStartItem);
            textBox6.Text = RegistryEdit.ReadRegistryEntry(taperStopItem);
            textBox7.Text = RegistryEdit.ReadRegistryEntry(noPeriodsItem);
            textBox8.Text = RegistryEdit.ReadRegistryEntry(delayItem);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Initialize();
            FFTMethod();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Initialize();
            MixerMethod();
        }

        private void Initialize()
        {
            label9.Text = "Calculating";
            label9.Refresh();

            sweepStop = sweepStart * Math.Exp(beta * sweepTime);
            dF = beta / 2 * noPeriods;
            deltaT = 1.0 / samplingFrequency;
            dataLength = (int)Math.Round((sweepTime+delay) * samplingFrequency);

            streamResponse = new FileStream(responsePath, FileMode.Open);
            readerResponse = new BinaryReader(streamResponse);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(readerResponse);
            streamResponse.Seek(waveIO.DataStart + (int)Math.Round(delay * samplingFrequency) * 2, SeekOrigin.Begin);
        }

        private void MixerMethod()
        {
            beta = 0.25;
            Complex[] generatorData = new Complex[dataLength];
            Complex[] responseData = new Complex[dataLength];
            Complex[] frequencyResponse;

            try
            {
                // Read response
                for (int i = 0; i < dataLength; i++)
                {
                    responseData[i].re = readerResponse.ReadInt16();
                }
            }
            catch { }
            finally
            {
                readerResponse.Close();
            }
            CalculateGeneratorData(generatorData);

            Mixer(generatorData, responseData);

            WaveIO waveIO = new WaveIO(samplingFrequency, WaveIO.SweepTypes.Exponential, sweepTime, sweepStart, beta, -1);

            waveIO.SaveRealPart("c:\\users\\jhee\\esweepMixedReal.wav", responseData, 1);
            waveIO.SaveImagPart("c:\\users\\jhee\\esweepMixedImag.wav", responseData, 1);
            waveIO.SaveMagnitude("c:\\users\\jhee\\esweepMixedMagnitude.wav", responseData, 0.5);

            TrackingFilter(responseData, out frequencyResponse);

            waveIO.SaveRealPart("c:\\users\\jhee\\esweepTrackingFilteredReal.wav", frequencyResponse, 1);
            waveIO.SaveImagPart("c:\\users\\jhee\\esweepTrackingFilteredImag.wav", frequencyResponse, 1);
            waveIO.SaveMagnitude("c:\\users\\jhee\\esweepTrackingFilteredMagnitude.wav", frequencyResponse, 0.5);
            waveIO.SavePhase("c:\\users\\jhee\\esweepTrackingFilteredPhase.wav", frequencyResponse, 1);

            int M = (int)Math.Round(Math.Log(frequencyResponse.Length) / Math.Log(2));
            Complex[] inverseFFTFrequencyResponse = frequencyResponse;

            FFT fft = new FFT();

            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftInverse(inverseFFTFrequencyResponse);
            fft.Free();
            samplingFrequency = (int)(frequencyResponse.Length * dF);
            deltaT = 1.0 / samplingFrequency;
            waveIO.SamplingFrequency = samplingFrequency;
            waveIO.SaveRealPart("c:\\users\\jhee\\esweepMixerUncompensatedImpulseResponseReal.wav", inverseFFTFrequencyResponse, 100);
            waveIO.SaveImagPart("c:\\users\\jhee\\esweepMixerUncompensatedImpulseResponseImag.wav", inverseFFTFrequencyResponse, 100);
            waveIO.SaveMagnitude("c:\\users\\jhee\\esweepMixerUncompensatedImpulseResponseMagnitude.wav", inverseFFTFrequencyResponse, 1);
            waveIO.SavePhase("c:\\users\\jhee\\esweepMixerUncompensatedImpulseResponsePhase.wav", inverseFFTFrequencyResponse, 1);

            Complex[] impulseResponse = new Complex[inverseFFTFrequencyResponse.Length];
            CompensateForSweep(inverseFFTFrequencyResponse, impulseResponse);

            waveIO.SaveRealPart("c:\\users\\jhee\\esweepMixerImpulseResponseReal.wav", impulseResponse, 100);
            waveIO.SaveImagPart("c:\\users\\jhee\\esweepMixerImpulseResponseImag.wav", impulseResponse, 100);
            waveIO.SaveMagnitude("c:\\users\\jhee\\esweepMixerImpulseResponseMagnitude.wav", impulseResponse, 1);
            waveIO.SavePhase("c:\\users\\jhee\\esweepMixerImpulseResponsePhase.wav", impulseResponse,1);

            double[] BackImp;
            BackwardIntegration(impulseResponse, impulseResponse.Length - 15000, 1, out BackImp);

            waveIO.SaveRealData("c:\\users\\jhee\\esweepMixerDecay.wav", BackImp, 1);

            label9.Text = "";
            label9.Refresh();

        }

        private void CompensateForSweep(Complex[] response, Complex[] finalResponse)
        {
            for (int i = 0; i < finalResponse.Length; i++)
            {
                double p = (1 - Math.Exp(-beta * i * deltaT)) / beta * samplingFrequency;
                int j = (int)Math.Floor(p);
                double yl = response[j].re;
                double yu = response[j + 1].re;
                finalResponse[i].re = (yl - (yl - yu) * (p - j)) * Math.Exp(-beta * i * deltaT);
                yl = response[j].im;
                yu = response[j + 1].im;
                finalResponse[i].im = (yl - (yl - yu) * (p - j)) * Math.Exp(-beta * i * deltaT);
            }
        }

        //private void CompensateForSweep(Complex[] response, Complex[] finalResponse)
        //{
        //    for (int i = 0; i < finalResponse.Length; i++)
        //    {
        //        double x = (1 - Math.Exp(-beta * i * deltaT)) / beta * samplingFrequency;
        //         Complex compFilter = CompensationFilter(response, 5, x);
        //         finalResponse[i].re = compFilter.re * Math.Exp(-beta * i * deltaT);
        //         finalResponse[i].im = compFilter.im * Math.Exp(-beta * i * deltaT);
        //     }
        //}

        private Complex CompensationFilter(Complex[] response, int length, double x)
        {
            double scale = 1.0 /(length - 1);
            double ph = 2 * Math.PI / length;
            Complex finalResponse;
            int xStart = (int)Math.Round(x) - length / 2;
            finalResponse.re = 0;
            finalResponse.im = 0;
            for (int i = 0; i < length; i++)
            {
                int j = i + xStart;
                if (j >= 0 && j < response.Length)
                {
                    double filt = scale * (1 + Math.Cos(ph * (x - j)));
                    finalResponse.re += response[j].re * filt;
                    finalResponse.im += response[j].im * filt;
                }
            }

            return finalResponse;
        }

        private void TrackingFilter(Complex[] filteredData, out Complex[] frequencyResponse)
        {
            int indexStart = (int)Math.Ceiling(sweepStart / dF);
            int indexTaperStart = (int)Math.Floor(taperStartFrequency / dF);
            int indexTaperStop = (int)Math.Floor(taperStopFrequency / dF);
            int M= (int)(Math.Log(48000 / dF) / Math.Log(2))+1;
            int fftLength = 1 << M;
            frequencyResponse = new Complex[fftLength];

            double a = samplingFrequency / beta;
            double b = dF / sweepStart;
            for (int j = indexStart; j < indexTaperStart; j++)
            {
                FilterLogToLin(a, b, j, filteredData, frequencyResponse);
            }
            for (int j = indexTaperStart; j < indexTaperStop; j++)
            {
                FilterLogToLin(a, b, j, filteredData, frequencyResponse);
                double hanningTaper = 0.5 * (1 + Math.Cos(Math.PI * (j - indexTaperStart) / (indexTaperStop - indexTaperStart)));
                frequencyResponse[j].re *= hanningTaper;
                frequencyResponse[j].im *= hanningTaper;
            }
        }

        private void FilterLogToLin(double a, double b, int j, Complex[] filteredData, Complex[] frequencyResponse)
        {
            double i1 = a * Math.Log(b * j);
            double i2 = a * Math.Log(b * (j + 1));
            frequencyResponse[j].re = 0;
            frequencyResponse[j].im = 0;
            int ceil1 = (int)Math.Ceiling(i1);
            int ceil2 = (int)Math.Ceiling(i2);
            double N = i2 - i1;
            double omega = 2 * Math.PI / (i2 - i1);
            for (int i = ceil1; i < ceil2; i++)
            {
                double hanning = 1 - Math.Cos(omega * (i - i1));

                frequencyResponse[j].re += filteredData[i].re * hanning;
                frequencyResponse[j].im += filteredData[i].im * hanning;
            }
            frequencyResponse[j] /= N;
        }

        private void Mixer(Complex[] generatorData, Complex[] responseData)
        {
            for (int i = 0; i < generatorData.Length; i++)
            {
                responseData[i].im = responseData[i].re * generatorData[i].im;
                responseData[i].re *= generatorData[i].re;
            }
        }

        private void CalculateGeneratorData(Complex[] dataGenerator)
        {
            for (int i = 0; i < dataLength; i++)
            {
                double phi = 2 * Math.PI * sweepStart / beta * (Math.Exp(beta * i * deltaT) - 1);
                dataGenerator[i].re = Math.Sin(phi);
                dataGenerator[i].im = Math.Cos(phi);
            }
        }

        private void BackwardIntegration(Complex[] TimeResponse, int length, int stop, out double[] BackImp)
        {
            BackImp = new double[TimeResponse.Length];

            for (int i = stop * length - 2; i >= 0; i--)
                BackImp[i] = Math.Pow(TimeResponse[i].re, 2) + BackImp[i + 1];

            for (int i = stop * length - 2; i >= 0; i--)
                BackImp[i] = 10 * Math.Log10(BackImp[i] / BackImp[0]) * 500 + 30000;
        }

        private void FFTMethod()
        {
            int M = (int)(Math.Ceiling(Math.Log(dataLength) / Math.Log(2)) + 1);
            int fftLength = (int)Math.Pow(2, M);


            Complex[] generatorData = new Complex[fftLength];
            Complex[] responseData = new Complex[fftLength];

            CalculateGeneratorData(generatorData);

            for (int i = 0; i < dataLength; i++)
            {
                generatorData[i].im = 0;
                responseData[i].re = readerResponse.ReadInt16();
            }
            readerResponse.Close();

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(generatorData);
            fft.FftForward(responseData);

            Complex[] frequencyResponse = new Complex[fftLength];

            int indexStart = (int)(sweepStart / samplingFrequency * fftLength);
            int indexTaperStart = (int)(taperStartFrequency / samplingFrequency * fftLength);
            int indexTaperStop = (int)(taperStopFrequency / samplingFrequency * fftLength);

            for (int i = indexStart; i < indexTaperStart; i++)
            {
                double d = generatorData[i].re * generatorData[i].re + generatorData[i].im * generatorData[i].im;
                frequencyResponse[i].re = (responseData[i].re * generatorData[i].re + responseData[i].im * generatorData[i].im) / d;
                frequencyResponse[i].im = (-responseData[i].re * generatorData[i].im + responseData[i].im * generatorData[i].re) / d;
            }
            for (int i = indexTaperStart; i < indexTaperStop; i++)
            {
                double hanningTaper = 0.5 * (1 + Math.Cos(Math.PI * (i - indexTaperStart) / (indexTaperStop - indexTaperStart)));
                double d = (generatorData[i].re * generatorData[i].re + generatorData[i].im * generatorData[i].im);
                frequencyResponse[i].re = (responseData[i].re * generatorData[i].re + responseData[i].im * generatorData[i].im) / d * hanningTaper;
                frequencyResponse[i].im = (-responseData[i].re * generatorData[i].im + responseData[i].im * generatorData[i].re) / d * hanningTaper;
            }

            Complex[] impulseResponse = frequencyResponse;
            fft.FftInverse(impulseResponse);
            fft.Free();

            WaveIO waveIO = new WaveIO(samplingFrequency, WaveIO.SweepTypes.Exponential, sweepTime, sweepStart, beta, -1);

            waveIO.SaveRealPart("c:\\users\\jhee\\esweepFFTImpulseResponseReal.wav", impulseResponse, 500);
            waveIO.SaveImagPart("c:\\users\\jhee\\esweepFFTImpulseResponseImag.wav", impulseResponse, 500);
            waveIO.SaveMagnitude("c:\\users\\jhee\\esweepFFTImpulseResponseMagnitude.wav", impulseResponse, 1);
            waveIO.SavePhase("c:\\users\\jhee\\esweepFFTImpulseResponsePhase.wav", impulseResponse,1);

            double[] BackImp;
            BackwardIntegration(impulseResponse, 65536, 1, out BackImp);

            waveIO.SaveRealData("c:\\users\\jhee\\esweepFFTDecay.wav", BackImp, 1);

            label9.Text = " ";
            label9.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            WaveIO waveIO = new WaveIO(samplingFrequency, WaveIO.SweepTypes.Exponential, sweepTime, sweepStart, beta, -1);

            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(generatorItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                generatorPath = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(generatorItem, generatorPath);
                streamGenerator = new FileStream(generatorPath, FileMode.Open);
                readerGenerator = new BinaryReader(streamGenerator);
                waveIO.ReadWaveFileInfo(readerGenerator);
                samplingFrequency = waveIO.SamplingFrequency;
                sweepTime = waveIO.SweepTime;
                sweepStart = waveIO.SweepStart;
                beta = waveIO.Beta;
               
                readerGenerator.Close();
                textBox1.Text = waveIO.SamplingFrequency.ToString();
                textBox2.Text = waveIO.SweepTime.ToString();
                textBox3.Text = waveIO.SweepStart.ToString();
                UpdateBeta();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(responseItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                responsePath = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(responseItem, responsePath);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox1.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(samplingFrequencyItem, s);
                samplingFrequency = int.Parse(s);
                UpdateBeta();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox2.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(sweepTimeItem, s);
                sweepTime = double.Parse(s);
                UpdateSweepStop();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox3.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(sweepStartItem, s);
                sweepStart = double.Parse(s);
                UpdateSweepStop();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void UpdateSweepStop()
        {
            label11.Text = (sweepStart * Math.Exp(beta * sweepTime)).ToString("#");
        }

        private void UpdateBeta()
        {
            if (samplingFrequency == 0)
                textBox4.Text = 0.ToString();
            else
                textBox4.Text = beta.ToString();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox4.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(betaItem, s);
                beta = double.Parse(s);
                UpdateSweepStop();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox5.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(taperStartItem, s);
                taperStartFrequency = double.Parse(s);
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox6.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(taperStopItem, s);
                taperStopFrequency = double.Parse(s);
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox7.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(noPeriodsItem, s);
                noPeriods = int.Parse(s);
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            string s = textBox8.Text;
            if (s == "")
                return;
            try
            {
                RegistryEdit.WriteRegistryKey(delayItem, s);
                delay = double.Parse(s);
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }


    }
}