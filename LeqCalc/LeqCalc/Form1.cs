using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using JH.Applications;

namespace LeqCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream stream = new FileStream(@"C:\Users\JHee\AndroidEclipse\SoundRecording\SoundRecorderJava\SoundRecordings\soundrecording22.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            double[] data = new double[waveIO.DataSize / waveIO.BlockAlign];
            waveIO.ReadSamples(reader, data);

            double sum = 0;
            for (int i = 0; i < data.Length; i++)
                sum += data[i] * data[i];
            sum = Math.Sqrt(sum / data.Length);
            Console.WriteLine("Leq: {0}", sum);
            Console.WriteLine("Leq: {0}", 20 * Math.Log10(sum / (1 << 16)));

            reader.Close();
            Close();
        }
    }
}
