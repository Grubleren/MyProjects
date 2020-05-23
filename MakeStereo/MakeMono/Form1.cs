using System;
using System.Windows.Forms;
using System.IO;

using JH.Applications;

namespace MakeMono
{
    public partial class Form1 : Form
    {
        string path1;

        public Form1()
        {
            InitializeComponent();
            openFileDialog = new OpenFileDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog.ShowDialog();
            path1 = openFileDialog.FileName;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FileStream stream1 = new FileStream(path1, FileMode.Open, FileAccess.Read);
            BinaryReader reader1 = new BinaryReader(stream1);

            WaveIO waveIO1 = new WaveIO();
            waveIO1.ReadWaveFileInfo(reader1);
            stream1.Seek(waveIO1.DataStart, SeekOrigin.Begin);

            int length = (int)waveIO1.DataSize;
            length = length / waveIO1.BlockAlign;
            FileStream streamOut = new FileStream(@"C:\Users\Jhee\MadeMonoRight.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            WaveIO waveIOOut = new WaveIO();
            waveIOOut.SamplingFrequency = waveIO1.SamplingFrequency;

                waveIOOut.SaveWaveHeader(writer, length, 16, 1);
                for (int i = 0; i < length; i++)
                {
                    short d1 = reader1.ReadInt16();
                    short d2 = reader1.ReadInt16();
                    writer.Write(d2);
                }


            stream1.Close();
            streamOut.Close();
        }
    }
}
