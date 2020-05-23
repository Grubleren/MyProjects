using System;
using System.Windows.Forms;
using System.IO;

using User.Wave_IO;

namespace TachoExtractor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream stream = new FileStream(@"R:\Users\2250\Top.Job\Project002.FFT.Project\Soundrec 1.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            double[] buffer = new double[waveIO.DataSize / 3];

            for (int i = 0; i < waveIO.DataSize / 3; i++)
            {
                buffer[i] = (double)(reader.ReadByte() & 0x01);
                reader.ReadInt16();
            }

            waveIO.SaveRealData("C:/soeren.wav", buffer, 1);

        }
    }
}
