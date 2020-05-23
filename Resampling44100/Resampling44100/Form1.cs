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

namespace Resampling44100
{
    public partial class Form1 : Form
    {
        struct State
        {
            public int downFactor;
            public int upFactor;
            public double[] initialData;
            public double[] delayLine;
            public double[] coefficients;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream streamIn = new FileStream(@"C:\Users\jhee\desktop\beat1.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);

            FileStream streamOut = new FileStream(@"C:\Users\jhee\desktop\beat2.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);

            int downFactor = 44100 / 300;
            int upFactor = 48000 / 300;

            double[] inputL = new double[downFactor * 10];
            double[] outputL = new double[upFactor * 10];
            double[] inputR = new double[downFactor * 10];
            double[] outputR = new double[upFactor * 10];

            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);

            State stateL = Init(downFactor, upFactor, coeff);
            State stateR = Init(downFactor, upFactor, coeff);
            try {
            while (true)
            {
                waveIO.ReadSamples(reader, inputL, inputR);
                Resample(inputL, outputL, stateL);
                Resample(inputR, outputR, stateR);
                for (int j = 0; j < outputL.Length; j++)
                {
                    writer.Write((short)outputL[j]);
                    writer.Write((short)outputR[j]);
                }

            }
        }
            catch{}
            reader.Close();
            writer.Close();
        }

        State Init(int downFactor, int upFactor, double[] coefficients)
        {

            int delayLineLength = coefficients.Length / upFactor;
            State state = new State();
            state.downFactor = downFactor;
            state.upFactor = upFactor;

            state.initialData = new double[2 * delayLineLength];
            state.delayLine = new double[delayLineLength];
            state.coefficients = new double[coefficients.Length];

            for (int i = 0; i < delayLineLength; i++)
            {
                state.delayLine[i] = 0;
            }

            for (int i = 0; i < coefficients.Length; i++)
            {
                state.coefficients[i] = coefficients[i];
            }

            return state;
        }

        void Resample(double[] input, double[] output, State state)
        {

            for (int i = 0; i < state.delayLine.Length; i++)
                state.initialData[i] = state.delayLine[i];

            for (int i = 0; i < state.delayLine.Length; i++)
                state.initialData[i + state.delayLine.Length] = input[i];

            double[] data = state.initialData;

            bool first = true;

            int n = 0;
            int k = 0;
            int m = 0;

            while (m < output.Length)
            {
                if (first && k >= state.delayLine.Length)
                {
                    data = input;
                    k -= state.delayLine.Length;
                    first = false;
                }

                double sum = 0;
                int offset = 0;
                for (int j = 0; j < state.delayLine.Length; j++)
                {
                    sum += state.coefficients[offset + n] * data[k + j];
                    offset += state.upFactor;
                }
                output[m] = sum * 160 / (1 << 16);

                m++;
                n -= state.downFactor;
                if (n < 0)
                {
                    n += state.upFactor;
                    k++;
                }
            }

            for (int i = 0; i < state.delayLine.Length; i++)
                state.delayLine[i] = input[input.Length - state.delayLine.Length + i];

        }

    }
}

