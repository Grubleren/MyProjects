using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

using User.Ipp_Wrapper;

namespace Gibbs
{
    public unsafe partial class Form1 : Form
    {
        int samplingFrequency;

        enum WindowType
        {
            uniform,
            hanning
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            samplingFrequency = 10000;
            int M = 11;
            int fftLength = (int)Math.Pow(2, M);

            const double timeWidth = 50e-3;          //  s
            const double frequencyWidth = 200.0;     //  Hz
            WindowType windowType = WindowType.hanning;


            int nTimeWidth = (int)(timeWidth * samplingFrequency);
            int nFrequencyWidth = (int)(frequencyWidth * fftLength / samplingFrequency);

            IppState ippState;
            ippState.State = IntPtr.Zero;
            IppWrapper.ippsFFTInitAlloc_C_64fc(ref ippState, M, FFTFactor.IPP_FFT_DIV_INV_BY_N, IppHintAlgorithm.ippAlgHintNone);

            Complex[] generatorData = new Complex[fftLength];

            // Generate an impulse of width timeWidth, centered in the FFT record
            for (int i = 0; i < nTimeWidth; i++)
                generatorData[(fftLength - nTimeWidth) / 2 + i].re = 1;

            fixed (Complex* pDataGenerator = generatorData)
            {
                IppWrapper.ippsFFTFwd_CToC_64fc_I(pDataGenerator, ippState, null);
            }

            Complex[] shiftedSpectrum = FrequencyShift(fftLength / 2, generatorData);

            SaveRealPartData(@"C:\FFTReal.wav", shiftedSpectrum, 1.0 / (2 * nTimeWidth) * 20000);
            SaveImagPartData(@"C:\FFTImag.wav", shiftedSpectrum, 1.0 / (2 * nTimeWidth) * 20000);
            SaveMagnitudeData(@"C:\FFTMag.wav", shiftedSpectrum, 2 * nTimeWidth + 1);

            double[] window;

            window = Windowing(windowType, nFrequencyWidth, fftLength);

            for (int i = 0; i < fftLength; i++)
            {
                generatorData[i].re *= window[i];
                generatorData[i].im *= window[i];
            }

            fixed (Complex* pDataGenerator = generatorData)
            {
                IppWrapper.ippsFFTInv_CToC_64fc_I(pDataGenerator, ippState, null);
            }

            SaveRealPartData(@"C:\IMPReal.wav", generatorData, 20000);
            SaveImagPartData(@"C:\IMPImag.wav", generatorData, 20000);
            SaveMagnitudeData(@"C:\IMPMag.wav", generatorData, 1);

            IppWrapper.ippsFFTFree_C_64fc(ippState);

        }

        private Complex[] FrequencyShift(int shift, Complex[] data)
        {
            int length = data.Length;
            Complex[] temp = new Complex[length];

            for (int i = 0; i < length; i++)
            {
                temp[i] = data[((i - shift) + length) % length];
            }
            return temp;
        }

        // If width is even it is extended by one sample
        private double[] Windowing(WindowType windowType, int width, int fftLength)
        {
            double[] window = new double[fftLength];

            switch (windowType)
            {
                case WindowType.uniform:
                    for (int i = fftLength - width / 2; i < fftLength + width / 2 + 1; i++)
                    {
                        window[i % fftLength] = 1;
                    }
                    break;
                case WindowType.hanning:
                    for (int i = -width / 2; i < +width / 2 + 1; i++)
                    {
                        window[(i + fftLength) % fftLength] = 0.5 * (1 + Math.Cos(2 * Math.PI / width * (i % fftLength)));
                    }
                    break;
            }
            return window;
        }

        private void SaveRealData(string path, double[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1, (int)samplingFrequency);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i] * scale));
            writer.Close();
        }

        private void SaveRealPartData(string path, Complex[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1, (int)samplingFrequency);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i].re * scale));
            writer.Close();
        }

        private void SaveImagPartData(string path, Complex[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1, (int)samplingFrequency);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i].im * scale));
            writer.Close();
        }

        private void SaveMagnitudeData(string path, Complex[] data, double scale)
        {
            double[] result = new double[data.Length];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = (10 * Math.Log10(Math.Pow(data[i].re, 2) + Math.Pow(data[i].im, 2)) - 20 * Math.Log10(scale)) * 500 + 20000;
            }

            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1, (int)samplingFrequency);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i]));
            writer.Close();
        }

        private void SavePhaseData(string path, Complex[] data)
        {
            double[] phase = new double[data.Length];
            double pOld = Math.Atan2(data[0].im, data[0].re);
            for (int i = 1; i < phase.Length; i++)
            {
                double p = Math.Atan2(data[i].im, data[i].re);
                phase[i] = phase[i - 1] + (p - pOld);
                if (p - pOld > Math.PI)
                    phase[i] -= 2 * Math.PI;
                if (pOld - p > Math.PI)
                    phase[i] += 2 * Math.PI;
                pOld = p;
            }
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, phase.Length, 1, (int)samplingFrequency);
            for (int i = 0; i < phase.Length; i++)
                writer.Write((short)(((phase[i] - (double)i / phase.Length * 10000)) * 10));
            writer.Close();

        }

        private void SaveWaveHeader(BinaryWriter writer, int dataLength, short noChannels, int samplingFrequency)
        {
            int size = 36 + 2 * dataLength;                 // Total file size - 8, (Header length - 8 = 36)
            short bitsPerSample = 16;
            short blockAllign = (short)(noChannels * bitsPerSample / 8);

            writer.Write((uint)0x46464952);                 // "RIFF"
            writer.Write(size);
            writer.Write((uint)0x45564157);                 // "WAVE"
            writer.Write((uint)0x20746d66);                 // "fmt "
            writer.Write((uint)16);                         // "fmt " chunck size = 16
            writer.Write((ushort)1);                        // Format (no compression = 1)
            writer.Write(noChannels);
            writer.Write(samplingFrequency);
            writer.Write(blockAllign * samplingFrequency);
            writer.Write(blockAllign);
            writer.Write(bitsPerSample);
            writer.Write((uint)0x61746164);                 // "data"
            writer.Write((uint)(blockAllign * dataLength)); // "data" chunck size
        }


    }
}