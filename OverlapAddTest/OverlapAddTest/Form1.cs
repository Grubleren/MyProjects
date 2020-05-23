using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using JH.Applications;
using JH.Applications;
using System.IO;

namespace OverlapAddTest
{
    public partial class Form1 : Form
    {
        int M = 19;
        int filterLength = 10;
        int length;
        Complex[] work;
        Complex[] profile;
        Complex[] addBuffer;
        Complex[] impulseResponse;
        Complex[] frequencyResponse;
        Complex[] drive1;
        Complex[] drive2;
        Complex[] buffer;

        FFT fft;
        double phi = 0;
        JH.Applications.Random random = new JH.Applications.Random ();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            length = 1 << M;

            profile = new Complex[length];
            work = new Complex[length];
            addBuffer = new Complex[length / 2];
            impulseResponse = new Complex[length];
            frequencyResponse = new Complex[length];
            drive1 = new Complex[length];
            drive2 = new Complex[length];
            buffer = new Complex[length + filterLength - 1];


            fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            //impulseResponse[0] = new Complex(1.0, 0);
            //impulseResponse[1] = new Complex(0.9, 0);
            //impulseResponse[2] = new Complex(0.8, 0);
            //impulseResponse[3] = new Complex(0.7, 0);
            //impulseResponse[4] = new Complex(0.6, 0);
            //impulseResponse[5] = new Complex(0.5, 0);
            //impulseResponse[5] = new Complex(0.4, 0);
            //impulseResponse[5] = new Complex(0.3, 0);
            //impulseResponse[5] = new Complex(0.2, 0);
            //impulseResponse[5] = new Complex(0.1, 0);

            //WaveIO waveIO = new WaveIO();
            //waveIO.SamplingFrequency = length;
            //waveIO.SaveRealPart("C:/imp.wav", impulseResponse, 30000);

            FileStream streamIn = new FileStream(@"C:\Users\JHee\hallimp.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            streamIn.Seek(waveIO.DataStart, SeekOrigin.Begin);
            double [] data = new double[waveIO.DataSize/waveIO.BlockAlign];
            waveIO.ReadSamples(reader, data);
            for (int i = 0; i < data.Length; i++)
                impulseResponse[i].re = data[i];
                memcpy(frequencyResponse, impulseResponse, 0, length);

            fft.FftForward(frequencyResponse);
         //   waveIO.SaveMagnitude("C:/fr.wav", frequencyResponse, 1);
            FileStream streamOut = new FileStream(@"c:/users/jhee/hallimpnoise.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            for (int i = 0; i < 200; i++)
            {
                GenerateProfile();
              //  waveIO.SaveRealPart("C:/profile.wav", profile, 30000);

                OverlapAdd();
                for (int j = 0; j < drive1.Length;j++)
                    writer.Write((short)(drive1[j].re*1e-7));


                //waveIO.SaveRealPart("C:/drive1.wav", drive1, 5000);

                //Filtering();
                //waveIO.SaveRealPart("C:/drive2.wav", drive2, 5000);

               // Compare();
            }
            Close();
        }


        void GenerateProfile()
        {
            int i;
            double frequency = 1.25;
            for (i = 0; i < length; i++)
                profile[i].re = random.RandomGauss(); //Complex(Math.Sin(2 * Math.PI / length * frequency * i + phi), 0);
            phi += 2 * Math.PI / length * frequency * i;
        }

        void Compare()
        {
            for (int i = 0; i < length; i++)
                if (Complex.AbsSqr(drive1[i] - drive2[i]) > 1.0e-20)
                    break;

        }

        void FirFiltering(int offset)
        {
            int length_2 = length / 2;

            memcpy(work, profile, offset, length_2);

            memset(work, length_2, new Complex(0, 0), length_2);

            fft.FftForward(work);

            for (int i = 0; i < length; i++)
                work[i] *= frequencyResponse[i];

            fft.FftInverse(work);

            for (int i = 0; i < length_2; i++)
                drive1[i + offset] = work[i] + addBuffer[i];

            memcpy(addBuffer, work, length_2, length_2);

        } // FirFiltering

        void OverlapAdd()
        {
            FirFiltering(0);
            FirFiltering(length / 2);
        }

        void Filtering()
        {
            memcpy(buffer, filterLength - 1, profile, length);
            for (int i = 0; i < length; i++)
            {
                drive2[i] = new Complex(0, 0);
                for (int j = 0; j < filterLength; j++)
                    drive2[i] += impulseResponse[filterLength - j - 1] * buffer[j + i];
            }
            memcpy(buffer, profile, length - filterLength + 1, filterLength - 1);
        }

        void memcpy(Complex[] dest, int offset, Complex[] src, int size)
        {
            for (int i = 0; i < size; i++)
                dest[i + offset] = src[i];
        }

        void memcpy(Complex[] dest, Complex[] src, int offset, int size)
        {
            for (int i = 0; i < size; i++)
                dest[i] = src[i + offset];
        }

        void memset(Complex[] dest, int offset, Complex value, int size)
        {
            for (int i = 0; i < size; i++)
                dest[i + offset] = value;
        }
    }
}

