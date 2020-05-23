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
using System.Threading;
using NAudio.Wave;

namespace WindowsFormsApplication4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();

        }

        void Go()
        {
            FileStream stream = new FileStream(@"c:/users/jhee/desktop/march/sousa/sxx.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            FileStream streamOut = new FileStream(@"c:/users/jhee/desktop/nf/s06.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);

            string ext = Path.GetExtension(stream.Name);
            int[] dat = new int[10000];
            MusicReader musicReader = null;
            if (ext == ".mp3")
                musicReader = new Mp3Reader(stream);
            else if (ext == ".wav")
                musicReader = new WavReader(reader);
            else
                throw new InvalidDataException();

            WaveIO waveIO = ((WavReader)musicReader).waveIO;
            waveIO.SaveWaveHeader(writer,0,2);

            int fs = 48000;
            List<int> list = new List<int>();
            int pauseStart = 0;
            bool pause = false;
            Queue<int> pQueue = new Queue<int>();
            double sum = 0;
            bool stereo;
            int x;
            int f = 6;
            int old = 0;
            int count = 0;
            while (stream.Position < stream.Length)
            {
                int nInput = musicReader.ReadBuffer(dat, out stereo);
                for (int i1 = 0; i1 < nInput; i1++)
                {
                    if (!stereo)
                    {
                        x = dat[i1];
                        if (!pause)
                            writer.Write((short)x);
                    }
                    else
                    {
                        x = dat[2 * i1];
                        if (!pause)
                        {
                            writer.Write((short)dat[2 * i1]);
                            writer.Write((short)dat[2 * i1+1]);
                        }
                    }
                    int xs = Math.Abs(x);
                    pQueue.Enqueue(xs);
                    sum += xs;

                    if (pQueue.Count > fs)
                    {
                        sum -= pQueue.Dequeue();

                        if (!pause)
                        {
                            if (sum < 20 * fs)
                            {
                                FileStream str = (FileStream)writer.BaseStream;
                                int len = (int)str.Length;
                                str.Seek(4, SeekOrigin.Begin);
                                writer.Write(len - 8);
                                str.Seek(waveIO.DataStart - 4, SeekOrigin.Begin);
                                writer.Write(len - waveIO.DataStart);
                                writer.Close();
                                pause = true;
                                pauseStart = count - fs;
                            }
                        }
                        else
                        {
                            if (sum > 100 * fs)
                            {
                                list.Add((count + pauseStart) / 2/fs);
                                old = (count + pauseStart) / 2 / fs;

                                f++;
                                streamOut = new FileStream(@"c:/users/jhee/desktop/nf/s"+f.ToString("00")+".wav", FileMode.Create, FileAccess.Write);
                                writer = new BinaryWriter(streamOut);
                                waveIO.SaveWaveHeader(writer, 0, 2);

                                pause = false;

                            }
                        }
                    }
                    count++;
                }
            }
            reader.Close();
        }

        abstract class MusicReader
        {
            public abstract int ReadBuffer(int[] data, out bool stereo);
        }

        class Mp3Reader : MusicReader
        {
            IMp3FrameDecompressor decompressor;
            ReadFullyStream RFSt;
            Mp3Frame frame;
            byte[] buffer = new byte[1 << 16];

            public Mp3Reader(FileStream stream)
            {
                RFSt = new ReadFullyStream(stream);
                frame = Mp3Frame.LoadFromStream(RFSt);
                decompressor = CreateFrameDecompressor(frame);
                int nBytes = decompressor.DecompressFrame(frame, buffer, 0);
            }

            public override int ReadBuffer(int[] data, out bool stereo)
            {
                stereo = true;
                int nInput = 0;
                frame = Mp3Frame.LoadFromStream(RFSt);
                if (frame != null)
                {
                    int nBytes = decompressor.DecompressFrame(frame, buffer, 0);

                    nInput = nBytes / 4;

                    for (int i = 0; i < nInput; i++)
                    {
                        data[2 * i] = (short)((buffer[4 * i + 1] << 8) | buffer[4 * i]);
                        data[2 * i+1] = (short)((buffer[4 * i + 3] << 8) | buffer[4 * i+2]);
                    }
                    return nInput;
                }
                else 
                    throw new InvalidDataException();

            }
        }

        private static IMp3FrameDecompressor CreateFrameDecompressor(Mp3Frame frame)
        {
            WaveFormat waveFormat = new Mp3WaveFormat(frame.SampleRate, frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                frame.FrameLength, frame.BitRate);
            return new AcmMp3FrameDecompressor(waveFormat);
        }

        class WavReader : MusicReader
        {
            BinaryReader reader;
            public WaveIO waveIO;
            int[] buffer;

            public WavReader(BinaryReader reader)
            {
                this.reader = reader;
                waveIO = new WaveIO();
                waveIO.ReadWaveFileInfo(reader);
                reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                buffer = new int[1000];
            }

            public override int ReadBuffer(int[] data, out bool stereo)
            {
                stereo = false;
                int nInput;
                int nLeftOver = (int)((waveIO.DataSize - (reader.BaseStream.Position - waveIO.DataStart))/waveIO.BlockAlign);
                if (nLeftOver > 1000)
                    nInput = 1000;
                else
                    nInput = nLeftOver;

                if (waveIO.BlockAlign / waveIO.NumberOfChannels == 2)
                {
                    if (waveIO.NumberOfChannels == 1)
                    {
                        for (int i = 0; i < nInput; i++)
                            data[i] = reader.ReadInt16();
                    }
                    else
                    {
                        stereo = true;
                        for (int i = 0; i < nInput; i++)
                        {
                            data[2*i] = reader.ReadInt16();
                            data[2*i+1]= reader.ReadInt16();
                        }
                    }
                }
                else
                {
                    if (waveIO.NumberOfChannels == 1)
                    {
                        for (int i = 0; i < nInput; i++)
                            data[i] = reader.ReadInt32();
                    }
                    else
                    {
                        stereo = true;
                        for (int i = 0; i < nInput; i++)
                        {
                            data[2*i] = reader.ReadInt32();
                            data[2*i+1]=reader.ReadInt32();
                        }
                    }
                }

                return nInput;
            }
        }
}
}
namespace NAudio.Wave
{
    public class ReadFullyStream : Stream
    {
        private Stream sourceStream;
        private long pos; // psuedo-position 
        private byte[] readAheadBuffer;
        private int readAheadLength;
        private int readAheadOffset;


        public ReadFullyStream(Stream sourceStream)
        {
            this.sourceStream = sourceStream;
            this.readAheadBuffer = new byte[4096];
        }
        public override bool CanRead
        {
            get { return true; }
        }


        public override bool CanSeek
        {
            get { return false; }
        }


        public override bool CanWrite
        {
            get { return false; }
        }


        public override void Flush()
        {
            throw new InvalidOperationException();
        }


        public override long Length
        {
            get { return pos; }
        }


        public override long Position
        {
            get
            {
                return pos;
            }
            set
            {
                throw new InvalidOperationException();
            }
        }




        public override int Read(byte[] buffer, int offset, int count)
        {
            int bytesRead = 0;
            while (bytesRead < count)
            {
                int readAheadAvailableBytes = readAheadLength - readAheadOffset;
                int bytesRequired = count - bytesRead;
                if (readAheadAvailableBytes > 0)
                {
                    int toCopy = Math.Min(readAheadAvailableBytes, bytesRequired);
                    Array.Copy(readAheadBuffer, readAheadOffset, buffer, offset + bytesRead, toCopy);
                    bytesRead += toCopy;
                    readAheadOffset += toCopy;
                }
                else
                {
                    readAheadOffset = 0;
                    readAheadLength = sourceStream.Read(readAheadBuffer, 0, readAheadBuffer.Length);
                    //Debug.WriteLine(String.Format("Read {0} bytes (requested {1})", readAheadLength, readAheadBuffer.Length)); 
                    if (readAheadLength == 0)
                    {
                        break;
                    }
                }
            }
            this.pos += bytesRead;
            return bytesRead;
        }


        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new InvalidOperationException();
        }


        public override void SetLength(long value)
        {
            throw new InvalidOperationException();
        }


        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new InvalidOperationException();
        }


        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }
    }
}
