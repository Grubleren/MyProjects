using System;
using System.Windows.Forms;
using System.IO;

using JH.Applications;

namespace MakeStereo
{
    public partial class Form1 : Form
    {
        string path1;
        string path2;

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

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog.ShowDialog();
            path2 = openFileDialog.FileName;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FileStream stream1 = new FileStream(path1, FileMode.Open, FileAccess.Read);
            BinaryReader reader1 = new BinaryReader(stream1);
            FileStream stream2 = new FileStream(path2, FileMode.Open, FileAccess.Read);
            BinaryReader reader2 = new BinaryReader(stream2);

            WaveIO waveIO1 = new WaveIO();
            WaveIO waveIO2 = new WaveIO();
            waveIO1.ReadWaveFileInfo(reader1);
            waveIO2.ReadWaveFileInfo(reader2);
            stream1.Seek(waveIO1.DataStart, SeekOrigin.Begin);
            stream2.Seek(waveIO2.DataStart, SeekOrigin.Begin);

            int length = (int)(waveIO1.DataSize > waveIO2.DataSize ? waveIO2.DataSize : waveIO1.DataSize);
            length = length / waveIO1.BlockAlign;
            FileStream streamOut = new FileStream(@"C:\Users\jhee\Documents\MyData\MadeStereo.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            WaveIO waveIOOut = new WaveIO();
            waveIOOut.SamplingFrequency = waveIO1.SamplingFrequency;

            if (waveIO1.BlockAlign == 2 && waveIO2.BlockAlign == 2)
            {
                waveIOOut.SaveWaveHeader(writer, length, 16, 2);
                for (int i = 0; i < length; i++)
                {
                    short d1 = reader1.ReadInt16();
                    short d2 = reader2.ReadInt16();
                    writer.Write(d1);
                    writer.Write(d2);
                }
            }
            else if (waveIO1.BlockAlign == 3 && waveIO2.BlockAlign == 3)
            {
                waveIOOut.SaveWaveHeader(writer, length, 24, 2);
                for (int i = 0; i < length; i++)
                {
                    byte b1 = reader1.ReadByte();
                    short d1 = reader1.ReadInt16();
                    byte b2 = reader2.ReadByte();
                    short d2 = reader2.ReadInt16();
                    writer.Write(b1);
                    writer.Write(d1);
                    writer.Write(b2);
                    writer.Write(d2);
                }
            }
            else if (waveIO1.BlockAlign == 2 && waveIO2.BlockAlign == 3)
            {
                waveIOOut.SaveWaveHeader(writer, length, 24, 2);
                for (int i = 0; i < length; i++)
                {
                    short d1 = reader1.ReadInt16();
                    byte b2 = reader2.ReadByte();
                    short d2 = reader2.ReadInt16();
                    writer.Write((byte)0);
                    writer.Write(d1);
                    writer.Write(b2);
                    writer.Write(d2);
                }
            }
            else if (waveIO1.BlockAlign == 4 && waveIO2.BlockAlign == 4)
            {
                waveIOOut.SaveWaveHeader(writer, length, 16, 2);
                for (int i = 0; i < length; i++)
                {
                    short d1 = (short)(reader1.ReadInt32());
                    short d2 = (short)(reader2.ReadInt32()>>16);
                    writer.Write(d1);
                    writer.Write(d2);
                }
            }
            else
            {
                waveIOOut.SaveWaveHeader(writer, length, 24, 2);
                for (int i = 0; i < length; i++)
                {
                    byte b1 = reader1.ReadByte();
                    short d1 = reader1.ReadInt16();
                    short d2 = reader2.ReadInt16();
                    writer.Write(b1);
                    writer.Write(d1);
                    writer.Write((byte)0);
                    writer.Write(d2);
                }
            }


            stream1.Close();
            stream2.Close();
            streamOut.Close();
        }
    }
}
