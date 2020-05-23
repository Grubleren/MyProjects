using System;
using System.Windows.Forms;
using System.IO;

using JH.Applications;

namespace JH.Applications
{
    public partial class ButterworthFilterTestForm : Form
    {
        public ButterworthFilterTestForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            double H;
            ButterworthFilter filter;

            double fs = 48000;
            double f0 = 707.1;
            double f1 = 1414.2;

            //// Low pass filter
            //filter = new ButterworthFilter(FilterType.LP, 3, f0, fs);
            //H = filter.FrequencyResponse(f0, fs);
            //H = 20 * Math.Log10(H);

            //// High pass filter
            //filter = new ButterworthFilter(FilterType.HP, 3, f0, fs);
            //H = filter.FrequencyResponse(f0, fs);
            //H = 20 * Math.Log10(H);

            // Band pass filter
            filter = new ButterworthFilter(FilterType.HP, 6, 250, fs);
            double f2 = fs / Math.PI * Math.Atan(Math.Sqrt(Math.Tan(Math.PI * f0 / fs) * Math.Tan(Math.PI * f1 / fs)));
            H = filter.FrequencyResponse(8000, fs);
            H = 20 * Math.Log10(H);

            //H = filter.FrequencyResponse(f1, fs);
            //H = 20 * Math.Log10(H);

            //GenerateTestFile(filter, fs);

            FilterFile(filter, fs);

            this.Close();

        }
        private void GenerateTestFile(ButterworthFilter filter, double samplingFrequency)
        {
            int noBlocks = 10000;

            double[] input = new double[1000];
            filter.Input = input;
            filter.Init();

            double[] data = new double[noBlocks * input.Length];

            JH.Applications.Random random = new JH.Applications.Random();


            for (int k = 0; k < noBlocks; k++)
            {
                for (int i = 0; i < input.Length; i++)
                {
                    input[i] = random.RandomGauss();
                }

                filter.Compute();

                for (int i = 0; i < input.Length; i++)
                    data[i + input.Length * k] = filter.Output[i];
            }

            filter.Free();

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = (int)samplingFrequency;

            waveIO.SaveRealData("C:/users/jhee/Filter.wav", data, 20000);

        }
        private void FilterFile(ButterworthFilter filter, double samplingFrequency)
        {
            int nBlocks = 280;
            double[] input = new double[48000];
            filter.Input = input;
            filter.Init();

            FileStream streamIn = new FileStream("c:/users/jhee/mademonoleft.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);
            FileStream streamOut = new FileStream("c:/users/jhee/mose.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            streamIn.Seek(waveIO.DataStart, SeekOrigin.Begin);

            waveIO.SaveWaveHeader(writer, nBlocks*input.Length, 1);

            for (int k = 0; k < nBlocks; k++)
            {

                for (int j = 0; j < input.Length; j++)
                    input[j] = reader.ReadInt16();

                filter.Compute();

                for (int i = 0; i < input.Length; i++)
                   writer.Write((short)filter.Output[i]);
            }
            reader.Close();
            writer.Close();
            filter.Free();


        }
    }
}
