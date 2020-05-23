using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading;
using NAudio.Wave;
using System.Net;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        string fileName;
        SaveFileDialog sfd;
        BinaryWriter writer;
        WaveIO waveIO;
        int dataStart;
        WebResponse response;
        Stream streamNet;
        bool running;
        Upsampling441480[] upsampling = new Upsampling441480[2];
        double[][] input = new double[2][];
        double[][] output = new double[2][];
        Thread thread;

        public Form1()
        {
            InitializeComponent();
            sfd = new SaveFileDialog();
            for (int i = 0; i < 2; i++)
            {
                upsampling[i] = new Upsampling441480(160, 147);
                input[i] = new double[10000];
                output[i] = new double[11000];
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (running)
                return;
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
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (running)
                return;
            if (writer == null)
                return;

            WebRequest request = WebRequest.Create("http://live-icy.gss.dr.dk/A/A04H.mp3");
            response = request.GetResponse();
            streamNet = response.GetResponseStream();

            thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            IMp3FrameDecompressor decompressor;
            Mp3Frame frame;
            byte[] buffer = new byte[1 << 16];

            running = true;
            ReadFullyStream stNet = new ReadFullyStream(streamNet);
            frame = Mp3Frame.LoadFromStream(stNet);
            decompressor = CreateFrameDecompressor(frame);
            int nBytes = decompressor.DecompressFrame(frame, buffer, 0);

            int count = 0;
            int sec = 0;
            int nOutput = 0;
            double max = double.MinValue;

            while (running)
            {
                frame = Mp3Frame.LoadFromStream(stNet);
                if (frame != null)
                {
                    nBytes = decompressor.DecompressFrame(frame, buffer, 0);

                    int nInput = nBytes / 4;

                    for (int j = 0; j < 2; j++)
                    {
                        for (int i = 0; i < nInput; i++)
                        {
                            input[j][i] = (short)((buffer[4 * i + 2 * j + 1] << 8) | buffer[4 * i + 2 * j]);
                            max = Math.Max(max, Math.Abs(input[j][i]));
                        }

                        nOutput = upsampling[j].Calculate(input[j], nInput, output[j]);
                    }

                    for (int i = 0; i < nOutput; i++)
                    {
                        writer.Write((short)output[0][i]);
                        writer.Write((short)output[1][i]);
                        count++;
                    }

                    if (count > 48000)
                    {
                        sec++;
                        count -= 48000;
                        double mx = max;
                        label1.BeginInvoke(new Action(() => { label1.Text = mx.ToString(); label2.Text = sec.ToString(); }));
                        max = double.MinValue;
                    }
                }
                else
                {
                    Console.WriteLine("Frame error");
                    Thread.Sleep(1000);

                    streamNet.Close();
                    response.Close();

                    WebRequest request = WebRequest.Create("http://live-icy.gss.dr.dk/A/A04H.mp3");
                    response = request.GetResponse();
                    streamNet = response.GetResponseStream();
                 
                    stNet = new ReadFullyStream(streamNet);
                    frame = Mp3Frame.LoadFromStream(stNet);
                    decompressor = CreateFrameDecompressor(frame);
                    nBytes = decompressor.DecompressFrame(frame, buffer, 0);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (writer == null)
                return;

            running = false;
            thread.Join();
            int length = (int)writer.BaseStream.Length;
            writer.BaseStream.Seek(4, SeekOrigin.Begin);
            writer.Write(length - 8);
            writer.BaseStream.Seek(dataStart - 4, SeekOrigin.Begin);
            writer.Write((int)(length - dataStart));
            writer.Close();
            writer = null;
            streamNet.Close();
            response.Close();
        }

        private static IMp3FrameDecompressor CreateFrameDecompressor(Mp3Frame frame)
        {
            WaveFormat waveFormat = new Mp3WaveFormat(frame.SampleRate, frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                frame.FrameLength, frame.BitRate);
            return new AcmMp3FrameDecompressor(waveFormat);
        }

    }
}
