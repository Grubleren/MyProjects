using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;
using System.Globalization;
using FirFilterOverlapAdd;
using JH.Applications;
using JH.Applications;

namespace FirOverlappAdd_Test
{
    public partial class Form1 : Form
    {
        const string signalItem = "Signal";
        const string filterItem = "Filter";

        FileStream streamSignal;
        BinaryReader readerSignal;
        string signalPath;
        FileStream streamFilter;
        StreamReader readerFilter;
        string filterPath;
        FileStream streamOutput;
        BinaryWriter writerOutput;

        public Form1()
        {
            InitializeComponent();
            openFileDialog = new OpenFileDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(signalItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                signalPath = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(signalItem, signalPath);

                openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(filterItem);
                openFileDialog.FileName = "";
                result = openFileDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    filterPath = openFileDialog.FileName;
                    RegistryEdit.WriteRegistryKey(filterItem, filterPath);

                    streamSignal = new FileStream(signalPath, FileMode.Open, FileAccess.Read);
                    readerSignal = new BinaryReader(streamSignal);

                    streamFilter = new FileStream(filterPath, FileMode.Open, FileAccess.Read);
                    readerFilter = new StreamReader(streamFilter);

                    string outputFileName = Path.GetDirectoryName(signalPath) + "\\" + Path.GetFileNameWithoutExtension(signalPath) + " out" + Path.GetExtension(signalPath);
                    streamOutput = new FileStream(outputFileName, FileMode.Create, FileAccess.Write);
                    writerOutput = new BinaryWriter(streamOutput);

                    int filterSize = 0;
                    while (!readerFilter.EndOfStream)
                    {
                        readerFilter.ReadLine();
                        filterSize++;
                    }
                    int filterLength = 2 * filterSize - 1;
                    int bufferLength = 1000;

                    WaveIO waveIOIn = new WaveIO();
                    waveIOIn.ReadWaveFileInfo(readerSignal);
                    streamSignal.Seek(waveIOIn.DataStart, SeekOrigin.Begin);
                    int numberOfChannels = waveIOIn.NumberOfChannels;
                    int numberOfLoops = (int)(waveIOIn.DataSize / waveIOIn.BlockAlign / bufferLength);

                    WaveIO waveIOOut = new WaveIO();
                    waveIOOut.SamplingFrequency = waveIOIn.SamplingFrequency;
                    waveIOOut.SaveWaveHeader(writerOutput, numberOfLoops * bufferLength, (short)numberOfChannels);


                    int M = (int)Math.Ceiling(Math.Log(filterLength + bufferLength) / Math.Log(2));
                    int N = 1 << M;
                    int addBufferLength = N - bufferLength;

                    double[][] inputBuffer = new double[numberOfChannels][];
                    double[][] outputBuffer = new double[numberOfChannels][];
                    double[] filterCoefficients = new double[filterLength];
                    FirOverlapAdd[] filter = new FirOverlapAdd[numberOfChannels];

                    readerFilter.BaseStream.Position = 0;
                    for (int i = 0; i < filterSize; i++)
                    {
                        filterCoefficients[i] = double.Parse(readerFilter.ReadLine(), CultureInfo.InvariantCulture);
                        filterCoefficients[filterLength - 1 - i] = filterCoefficients[i];
                    }

                    for (int i = 0; i < numberOfChannels; i++)
                    {
                        inputBuffer[i] = new double[bufferLength];
                        filter[i] = new FirOverlapAdd();
                        filter[i].Init(M, bufferLength, filterCoefficients);
                        filter[i].Input = inputBuffer[i];
                        outputBuffer[i] = filter[i].Output;
                    }


                    for (int j = 0; j < numberOfLoops; j++)
                    {
                        for (int i = 0; i < bufferLength; i++)
                            for (int k = 0; k < numberOfChannels; k++)
                                inputBuffer[k][i] = readerSignal.ReadInt16();

                        for (int k = 0; k < numberOfChannels; k++)
                            filter[k].Compute();

                            for (int i = 0; i < bufferLength; i++)
                                for (int k = 0; k < numberOfChannels; k++)
                                    writerOutput.Write((short)Math.Round(outputBuffer[k][i]));
                    }

                    readerSignal.Close();
                    readerFilter.Close();
                    writerOutput.Close();
                }
            }
            Close();
        }
    }
}