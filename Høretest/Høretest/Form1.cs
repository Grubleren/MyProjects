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
using System.Diagnostics;

namespace Høretest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int duration = 5;
            bool left = true;
            int startFrequency = 125;
            int samplingFrequency = 44100;
            double[] levels = new double[] { 0.01, 0.005, 0.005, 0.001, 0.003, 0.04, 0.5 };

            FileStream stream = new FileStream("C:/hearingtest" + left + ".wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = samplingFrequency;
            waveIO.SaveWaveHeader(writer, samplingFrequency * duration * levels.Length, 2);

            int freq = startFrequency;
            for (int i = 0; i < levels.Length; i++)
            {
                for (int j = 0; j < samplingFrequency * duration; j++)
                {
                    short data = (short)(30000 * levels[i] * Math.Sin(2 * Math.PI / samplingFrequency * j * freq));
                    if (left)
                    {
                        writer.Write(data);
                        writer.Write((short)0);
                    }
                    else
                    {
                        writer.Write((short)0);
                        writer.Write(data);
                    }
                }
                freq *= 2;
            }
            writer.Close();
            Close();
            Process.Start(@"C:\Program Files\Windows Media Player\wmplayer.exe", "C:/hearingtest" + left + ".wav");
        }
    }
}
