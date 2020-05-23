using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        string fileName;
        SaveFileDialog sfd;
        BinaryWriter writer;
        WaveIO waveIO;
        int dataStart;
        bool polling;

        public Form1()
        {
            InitializeComponent();
            sfd = new SaveFileDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = sfd.ShowDialog();
            if (result == DialogResult.OK)
            {
                fileName = sfd.FileName;

                FileStream stream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
                writer = new BinaryWriter(stream);
                waveIO = new WaveIO();
                waveIO.SamplingFrequency = 48000;
                waveIO.SaveWaveHeader(writer, 0, 2);
                dataStart = (int)stream.Length;
                writer.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Init(fileName);
            int error = Start();

            polling = true;
            Thread thread = new Thread(new ThreadStart(Poll));
            thread.Start();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            polling = false;
            int error = Stop();
            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Write);
            writer = new BinaryWriter(stream);
            int length = (int)stream.Length;
            stream.Seek(4, SeekOrigin.Begin);
            writer.Write(length - 8);
            stream.Seek(dataStart - 4, SeekOrigin.Begin);
            writer.Write((int)(length - dataStart));
            writer.Close();
        }

        void Poll()
        {
            int elapsed = 0;
            int max = 0;
            while (polling)
            {
                Status(ref elapsed, ref max);

                Invoke(new Action(() => { label4.Text = elapsed.ToString(); label3.Text = max.ToString(); }));

                Thread.Sleep(1000);
            }
        }

        [DllImport("AudioRecordingFromNet.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void Init(string filename);
        [DllImport("AudioRecordingFromNet.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Start();
        [DllImport("AudioRecordingFromNet.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Stop();
        [DllImport("AudioRecordingFromNet.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void Status(ref int elapsed, ref int max);

    }
}
