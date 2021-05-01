using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        FolderBrowserDialog folderDialog;
        bool mp3 = true;
        public static int interval;
        public static int resolution = 65536;
        double bf;
        int selectedBf = 120;

        Interpolator interpolLeft;
        Interpolator interpolRight;

        IMp3FrameDecompressor decompressor;
        Mp3Frame frame;

        FFT fft = new FFT();

        public Form1()
        {
            InitializeComponent();
            folderDialog = new FolderBrowserDialog();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            string path;
            DialogResult result = DialogResult.No;
            Invoke(new Action(() => result = folderDialog.ShowDialog()));
            if (result == System.Windows.Forms.DialogResult.OK)
            {
                path = folderDialog.SelectedPath;
            }
            else
                return;

            ProcessDirectory(path);
        }

        void ProcessDirectory(string folderPath)
        {
            WaveIO waveIO = new WaveIO();
            IEnumerable<string> files = Directory.EnumerateFileSystemEntries(folderPath);

            foreach (string path in files)
            {
                FileAttributes attr = File.GetAttributes(path);

                if (attr.HasFlag(FileAttributes.Directory))
                    continue;
                else
                {
                    FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
                    BinaryReader reader = new BinaryReader(stream);
                    string newFolder = Path.GetDirectoryName(path) + "/Resampled";
                    if (!File.Exists(newFolder))
                        Directory.CreateDirectory(newFolder);
                    FileStream streamOut = new FileStream(newFolder + "/" + Path.GetFileNameWithoutExtension(path)+".wav", FileMode.Create, FileAccess.Write);
                    BinaryWriter writer = new BinaryWriter(streamOut);

                    string ext = Path.GetExtension(path);
                    mp3 = ext == ".mp3";
                    int fs = 0;
                    if (mp3)
                    {
                        frame = Mp3Frame.LoadFromStream(stream);
                        decompressor = CreateFrameDecompressor(frame);
                        WaveFormat format = decompressor.OutputFormat;
                        fs = format.SampleRate;
                        waveIO.SamplingFrequency = fs;
                        stream.Seek(0, SeekOrigin.Begin);
                        bf = BeatFrequency(fs, reader, decompressor);
                        interval = (int)System.Math.Round(selectedBf / bf * resolution);
                        decompressor.Dispose();
                        frame = Mp3Frame.LoadFromStream(stream);
                        decompressor = CreateFrameDecompressor(frame);
                        reader.BaseStream.Seek(0, SeekOrigin.Begin);
                        waveIO.SaveWaveHeader(writer, 0, 2);

                        if (fs == 0)
                        {
                            reader.Close();
                            writer.Close();
                            decompressor.Dispose();
                            continue;
                        }

                    }
                    else if (ext == ".wav")
                    {
                        waveIO.ReadWaveFileInfo(reader);
                        stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                        fs = waveIO.SamplingFrequency;
                        bf = BeatFrequency(fs, reader, decompressor);
                        interval = (int)System.Math.Round(selectedBf / bf * resolution);
                        stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                        waveIO.SaveWaveHeader(writer, 0, 2);
                    }
                    else
                    {
                        reader.Close();
                        writer.Close();
                        continue;
                    }

                    if (selectedBf / bf < 0.5 || selectedBf / bf > 2)
                    {
                        reader.Close();
                        writer.Close();
                        decompressor.Dispose();
                        continue;
                    }

                    byte[] buffer = new byte[1 << 16];

                    short[] inBufferLeft = new short[2 * buffer.Length];
                    short[] inBufferRight = new short[2 * buffer.Length];
                    short[] outBufferLeft = new short[inBufferLeft.Length * 2];
                    short[] outBufferRight = new short[inBufferRight.Length * 2];

                    interpolLeft = new Interpolator();
                    interpolRight = new Interpolator();
                    int nOutSamples;

                    while (stream.Position < stream.Length)
                    {
                        ReadBufferLeftRight(reader, decompressor, buffer, inBufferLeft, inBufferRight, out nOutSamples);

                        if (nOutSamples != 0)
                        {
                            int nSamples = interpolLeft.Interpolate(nOutSamples, inBufferLeft, outBufferLeft);
                            nSamples = interpolRight.Interpolate(nOutSamples, inBufferRight, outBufferRight);
                            for (int i = 0; i < nSamples; i++)
                            {
                                writer.Write(outBufferLeft[i]);
                                writer.Write(outBufferRight[i]);
                            }

                        }

                    }
                    waveIO.UpdateWaveHeader(writer, (int)writer.BaseStream.Length, 2);
                    reader.Close();
                    writer.Close();
                    decompressor.Dispose();
                }
            }
        }

        public class Interpolator
        {
            int delta;
            short prevSample;

            public int Interpolate(int nSamples, short[] inBuffer, short[] outBuffer)
            {
                int outCount = 0;
                int inCount = 0;
                short s0 = 0;
                short s1 = 0;
                short firstSample = inBuffer[0];
                outBuffer[outCount] = (short)(prevSample + (((firstSample - prevSample) * delta) >> 16));
                outCount++;
                if (delta + interval < resolution)
                {
                    delta = delta + interval;
                    outBuffer[outCount] = (short)(prevSample + (((firstSample - prevSample) * delta) >> 16));
                    outCount++;
                }
                if (delta + interval > 2 * resolution)
                    inCount++;

                delta = (delta + interval) & 0xffff;

                while (inCount < nSamples - 1)
                {
                    s0 = inBuffer[inCount];
                    s1 = inBuffer[inCount + 1];
                    outBuffer[outCount] = (short)(s0 + (((s1 - s0) * delta) >> 16));
                    outCount++;
                    if (delta < resolution - interval)
                    {
                        delta = delta + interval;
                        outBuffer[outCount] = (short)(s0 + (((s1 - s0) * delta) >> 16));
                        outCount++;
                    }
                    if (delta + interval > 2 * resolution)
                        inCount++;

                    delta = (delta + interval) & 0xffff;
                    inCount++;
                }
                prevSample = s1;
                return outCount;
            }
        }

        double BeatFrequency(int fs, BinaryReader reader, IMp3FrameDecompressor decompressor)
        {

            int M = 12;
            int N = 1 << M;
            int fsnew = 100;
            int delta = fs / fsnew;
            double bf = 120;

            int count = 0;
            int i = 0;
            bool calculated = false;

            byte[] buffer = new byte[1 << 16];
            short[] dataLeft = new short[2*buffer.Length];
            short[] dataRight = new short[2 * buffer.Length];
            Complex[] dataC = new Complex[N];
            for (int k = 0; k < N; k++)
                dataC[k] = new Complex();
            double[] autospec = new double[N];
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            while (!calculated)
            {
                int nInput;

                ReadBufferLeftRight(reader, decompressor, buffer, dataLeft, dataRight, out nInput);

                if (nInput != 0)
                {
                    for (int i1 = 0; i1 < nInput && !calculated; i1++)
                    {
                        double x = dataLeft[i1] * 1e-8;

                        if (count == delta - 1)
                        {
                            dataC[i].re = x;
                            dataC[i].im = 0;


                            if (i == N - 1)
                            {
                                fft.FftForward(dataC);
                                for (int j = N / 2; j < N; j++)
                                {
                                    dataC[j - N / 2].im *= -1;
                                    dataC[j].re = 0;
                                    dataC[j].im = 0;
                                }
                                fft.FftForward(dataC);
                                for (int j = 0; j < N; j++)
                                {
                                    dataC[j].re = System.Math.Sqrt(Complex.AbsSqr(dataC[j]));
                                    dataC[j].im = 0;
                                }
                                fft.FftForward(dataC);
                                for (int j = 0; j < N; j++)
                                {
                                    autospec[j] = (float)(Complex.AbsSqr(dataC[j]));
                                }
                                double max = 0;
                                int maxi = 0;
                                for (int j = 65; j < 100; j++)
                                {
                                    if (autospec[j] > max)
                                    {
                                        max = autospec[j];
                                        maxi = j;
                                    }
                                }
                                for (int j = 130; j < 200; j++)
                                {
                                    if (autospec[j] > max)
                                    {
                                        max = autospec[j];
                                        maxi = j;
                                    }
                                }
                                bf = (double)maxi / N * 100 * 60;
                                if (maxi >= 130)
                                    bf /= 2;
                                calculated = true;
                            }
                            i++;
                            count = -1;
                        }
                        count++;
                    }
                }
            }
            return bf;
        }

        static IMp3FrameDecompressor CreateFrameDecompressor(Mp3Frame frame)
        {
            WaveFormat waveFormat = new Mp3WaveFormat(frame.SampleRate, frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                frame.FrameLength, frame.BitRate);
            return new AcmMp3FrameDecompressor(waveFormat);
        }

        void ReadBufferLeftRight(BinaryReader reader, IMp3FrameDecompressor decompressor, byte[] buffer, short[] inBufferLeft, short[] inBufferRight, out int nOutSamples)
        {
            int nBytes;
            if (mp3)
            {
                frame = Mp3Frame.LoadFromStream(reader.BaseStream);
                nBytes = decompressor.DecompressFrame(frame, buffer, 0);
            }
            else
            {
                nBytes = reader.Read(buffer, 0, buffer.Length);
            }
            Buffer2LeftRight(nBytes, buffer, inBufferLeft, inBufferRight);
            nOutSamples = nBytes / 2 / 2;
        }

        void Buffer2LeftRight(int nBytes, byte[] buffer, short[] inBufferLeft, short[] inBufferRight)
        {
            for (int i = 0; i < nBytes / 2 / 2; i++)
            {
                inBufferLeft[i] = (short)((buffer[4 * i + 1] << 8) | buffer[4 * i]);
                inBufferRight[i] = (short)((buffer[4 * i + 3] << 8) | buffer[4 * i + 2]);
            }
        }
    }

}
