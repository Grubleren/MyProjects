using System;
using System.IO;
using System.Windows.Forms;
using User.Wave_IO;

namespace TachoGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int samplingFrequency = 48000;
            int duration = 60 * samplingFrequency;

            FileStream stream = new FileStream("C:/24bitSweep.snd", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);

            int t = 0;
            for (int i = 0; i < duration; i++)
            {
                if (i >= t)
                {

                    double f = 1.0 + 199.0 * i / (duration - 1);
                    t += (int)(1 / f * samplingFrequency);
                    writer.Write((byte)1);

                }
                else
                    writer.Write((byte)0);

                writer.Write((short)0);
            }

            stream.Close();

            //WaveIO waveIO = new WaveIO();
            //waveIO.SamplingFrequency = samplingFrequency;
            //waveIO.SaveRealData(@"C:\Documents and Settings\jhee\My Documents\sinus.wav", generator, 1);

        }
    }
}