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

namespace DynXGain
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            double[] left = new double[1000];
            double[] right = new double[1000];
            double[] result = new double[1000];
            FileStream stream = new FileStream(@"C:\Users\Jens Hee\Desktop\mstereo.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            FileStream streamOut = new FileStream(@"C:\Users\Jens Hee\Desktop\mmono.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            reader.BaseStream.Seek(waveIO.DataStart,SeekOrigin.Begin);
            //waveIO.ReadSamples(reader, left, right);

            //double sumL = 0;
            //double sumR = 0;
            //for (int i = 0; i < left.Length; i++)
            //{
            //    sumL += left[i] * left[i];
            //    sumR += right[i] * right[i];
            //}
            //double gain = 10 * Math.Log10(sumL / sumR);

            for (int i = 0; i < 48 * 60 * 3.8; i++)
            {
                waveIO.ReadSamples(reader, left, right);
                double max = double.MinValue;
                for (int j = 0; j < left.Length; j++)
                {
                    max = Math.Abs(Math.Max(max, left[j]/65536));
                }
                if (max < 32000)
                {
                    for (int j = 0; j < left.Length; j++)
                    {
                        result[j] = left[j];
                    }
                }
                else
                {
                    for (int j = 0; j < left.Length; j++)
                    {
                        result[j] = right[j] * 37.844;
                    }
                }
                for (int j = 0; j < left.Length; j++)
                {
                    writer. Write((int)(result[j]/37.844*8.9));
                }
            }
            Close();
        }
    }
}
