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

namespace SplitStereo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int N = 1000;
            double[] left = new double[N];
            double[] right = new double[N];
            FileStream stream = new FileStream(@"C:\Users\Jens Hee\Desktop\01. Track 1.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            FileStream streamOutL = new FileStream(@"C:\Users\Jens Hee\Desktop\mmonoL.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerL = new BinaryWriter(streamOutL);
            FileStream streamOutR = new FileStream(@"C:\Users\Jens Hee\Desktop\mmonoR.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerR = new BinaryWriter(streamOutR);
            FileStream streamOutM = new FileStream(@"C:\Users\Jens Hee\Desktop\mmonoM.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerM = new BinaryWriter(streamOutM);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);
    
            for (int i = 0; i < waveIO.DataSize / waveIO.BlockAlign/N; i++)
            {
                waveIO.ReadSamples(reader, left, right);
               
                for (int j = 0; j < N; j++)
                {
                    writerL.Write((short)(left[j] / 65536));
                    writerR.Write((short)(right[j] / 65536));
                    writerM.Write((short)((left[j] + right[j]) / 65536 / 2));
                }
            }
            Close();
        }
    }
}
