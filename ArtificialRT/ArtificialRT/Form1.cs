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

namespace ArtificialRT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            JH.Applications.Random random = new JH.Applications.Random();
            FileStream stream = new FileStream("c:/users/jhee/decay.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 48000;

            waveIO.SaveWaveHeader(writer, 48000 * 10, 1);
            double rt = 2.5;

            for (int i=0;i< 48000*10;i++)
            {
                writer.Write((short)(8000*random.RandomGauss()*Math.Exp(-i*Math.Log(1000)/(rt*48000))));
            }

            writer.Close();
        }
    }
}
