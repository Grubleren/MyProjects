using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;

using User.Wave_IO;
using User.Registry_Edit;

namespace Sweep_resonance
{
    public partial class Form1 : Form
    {
        const string pathItem = "Path";
        const string regKey = @"Bruel and Kjaer\Sweep generator";

        string path;

        int samplingFrequency;
        double sweepTime;

        int dataLength;
        double[] dataGenerator;

        WaveIO waveIO;

        public Form1()
        {
            InitializeComponent();
        }

        private void generator_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(pathItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(pathItem, path);

                FileStream streamGenerator = new FileStream(path, FileMode.Open);
                BinaryReader readerGenerator = new BinaryReader(streamGenerator);

                waveIO = new WaveIO();
                waveIO.ReadWaveFileInfo(readerGenerator);
                samplingFrequency = waveIO.SamplingFrequency;
                sweepTime = waveIO.SweepTime;

                dataLength = (int)Math.Round(sweepTime * samplingFrequency);

                dataGenerator = new double[dataLength];

                streamGenerator.Seek(44, SeekOrigin.Begin); // Skip the header
                for (int i = 0; i < dataLength; i++)
                    dataGenerator[i] = readerGenerator.ReadInt16();
                readerGenerator.Close();
            }
        }

        private void resonance_Click(object sender, EventArgs e)
        {
            saveFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(pathItem);
            saveFileDialog.FileName = "";
            saveFileDialog.DefaultExt = "wav";
            DialogResult result = saveFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = saveFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(pathItem, path);

                double[] response = new double[dataLength];
                ResonanceFilter(dataGenerator, response);

                waveIO.SaveRealData(path, response, 30000);
            }
        }

        private void ResonanceFilter(double[] dataGenerator, double[] response)
        {
            double[] frequencies = { 1000, 2500, 4000 };
            int noResonances = frequencies.Length;
            double bandwidth = 2;
            double r = 1 - bandwidth / samplingFrequency * Math.PI;
            double r2 = Math.Pow(r, 2);
            double[] yn = new double[noResonances];
            double[] yn_1 = new double[noResonances];
            double[] yn_2 = new double[noResonances];
            double[] cosOmega = new double[noResonances];
            double[] alpha = new double[noResonances];
            double[] scale = new double[noResonances];

            for (int i = 0; i < noResonances; i++)
            {
                cosOmega[i] = Math.Cos(2 * Math.PI / samplingFrequency * frequencies[i]);
                alpha[i] = 2 * r * cosOmega[i];
                scale[i] = Math.Sqrt(1 + r2 - 2 * r * (2 * Math.Pow(cosOmega[i], 2) - 1));
            }

            double max = double.MinValue;
            for (int i = 0; i < dataGenerator.Length; i++)
            {
                response[i] = 0;
                for (int j = 0; j < noResonances; j++)
                {
                    yn[j] = alpha[j] * yn_1[j] - r2 * yn_2[j] + dataGenerator[i];
                    yn_2[j] = yn_1[j];
                    yn_1[j] = yn[j];
                    response[i] += scale[j] * yn[j];
                }
                max = Math.Max(response[i], max);
            }

            for (int i = 0; i < dataGenerator.Length; i++)
            {
                response[i] /= max;
            }
        }

        private void ResonanceFilterBank(double[] dataGenerator, double[] response)
        {
            Random random = new Random();

            int noFilters = 1;

            double[] yn = new double[noFilters];
            double[] yn_1 = new double[noFilters];
            double[] yn_2 = new double[noFilters];
            double[] r = new double[noFilters];
            double[] r2 = new double[noFilters];
            double[] cos = new double[noFilters];
            double[] alpha = new double[noFilters];
            double B0 = 2;
            double B1 = 2;
            double F0 = 1000;
            for (int i = 0; i < noFilters; i++)
            {
                double B = (B1 - B0) / noFilters * i + B0;
                double b = B * Math.PI / samplingFrequency;
                r[i] = 0.5 * (2 + Math.Pow(b, 2) - b * Math.Sqrt(Math.Pow(b, 2) + 4));
                r2[i] = Math.Pow(r[i], 2);
                cos[i] = Math.Cos(2 * Math.PI / samplingFrequency * (i + F0));
                alpha[i] = 2 * r[i] * cos[i];
                yn_1[i] = 2 * random.RandomDouble() - 1;
                yn_2[i] = 2 * random.RandomDouble() - 1;
            }
            double max = double.MinValue;
            for (int i = 0; i < dataGenerator.Length; i++)
            {
                response[i] = 0;
                for (int j = 0; j < noFilters; j++)
                {
                    yn[j] = alpha[j] * yn_1[j] - r2[j] * yn_2[j] + dataGenerator[i];
                    yn_2[j] = yn_1[j];
                    yn_1[j] = yn[j];
                    response[i] += yn[j];
                }
                max = Math.Max(response[i], max);
            }
            for (int i = 0; i < dataGenerator.Length; i++)
            {
                response[i] /= max;
            }
        }

    }

    /// <summary>
    /// A simple 32 bit random generator
    /// </summary>
    class Random
    {
        /// <summary>
        /// Used to generate a random seed
        /// </summary>
        public Random()
        {
            r = (uint)DateTime.Now.Ticks;
        } // Random

        /// <summary>
        /// Used when a fixed seed is wanted
        /// </summary>
        /// <param name="seed"></param>
        public Random(uint seed)
        {
            r = seed;
        } // Random

        /// <summary>
        /// Here we generate the 32 bit random number
        /// </summary>
        private void rnd()
        {
            r = a * r + b;
        } // rnd

        /// <summary>
        /// Scales the random number to a double between 0 and 1
        /// </summary>
        /// <returns> The random number between 0 and 1</returns>
        public double RandomDouble()
        {
            rnd();
            return r * c;
        } // RandomDouble

        private const uint a = 0x55555555;
        private const uint b = 0x55555555;
        private const double c = 1.0 / 0x100000000;
        private uint r;
    } // Random
}