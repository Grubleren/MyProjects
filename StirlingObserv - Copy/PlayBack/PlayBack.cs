using System;
using System.IO;
using System.Threading;
using NAudio.Wave;

namespace JH.Applications
{
    public unsafe class PlayBack : FunctionBlock, ISoundCardBase, IObservable<DataObject>
    {
        IMp3FrameDecompressor decompressor;
        Mp3Frame frame;

        Stream stream;
        BinaryReader reader;
        WaveIO waveIO;
        SoundCardSetup setup;
        double[][] outputData;
        byte[] buffer;
        byte[] delayLine;
        int nDelayLine;

        public PlayBack()
        {
            output = new DataObject();
            setup = new SoundCardSetup();
        }

        public void Compute()
        {
            try
            {
                while (setup.running)
                {
                    Thread.Sleep(setup.delay);

                    if (!setup.wav)
                    {
                        frame = Mp3Frame.LoadFromStream(stream);

                        int nBytes = decompressor.DecompressFrame(frame, buffer, 0);
                        int nInput = nBytes / 4;
                        double[][] mp3Input = Mp3Delay(nBytes, buffer);
                        if (mp3Input == null)
                            continue;

                        for (int j = 0; j < 2; j++)
                        {
                            for (int i = 0; i < mp3Input[0].Length; i++)
                            {
                                outputData[j][i] = mp3Input[j][i]*(1<<16);
                            }
                        }
                    }
                    else
                    {
                        if (setup.nChannels == 1)
                            waveIO.ReadSamples(reader, outputData[0]);
                        else
                            waveIO.ReadSamples(reader, outputData[0], outputData[1]);
                    }
                    for (int j = 0; j < setup.nChannels; j++)
                        for (int i = 0; i < outputData[0].Length; i++)
                        {
                            outputData[j][i] *= setup.sesitivity / (1 << 16);
                        }
                    if (!setup.paused)
                        TraverseSubscribers();

                    if (reader.BaseStream.Position >= reader.BaseStream.Length - waveIO.BlockAlign * setup.length)
                        setup.running = false;
                }
                reader.Close();
                foreach (IObserver<DataObject> subscriber in subscribers)
                    subscriber.OnCompleted();
            }
            catch
            {
                lock (this)
                {
                    foreach (IObserver<DataObject> subscriber in subscribers)
                        subscriber.OnError(new Exception(ToString()));
                }
            }
        }

        public override void Reset()
        {

        }

        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                SoundCardSetup s = value as SoundCardSetup;

                if (stream != null)
                    stream.Close();

                FileStream stream0 = new FileStream(s.path, FileMode.Open, FileAccess.Read);
                reader = new BinaryReader(stream0);
                waveIO = new WaveIO();
                waveIO.ReadWaveFileInfo(reader);
                if (waveIO.Chuncks.Count < 2)
                {
                    s.wav = false;
                    buffer = new byte[s.length*4];
                    delayLine = new byte[s.length * 4];
                    nDelayLine = 0;
                    stream = new ReadFullyStream(stream0);
                    frame = Mp3Frame.LoadFromStream(stream);
                    decompressor = CreateFrameDecompressor(frame);
                    decompressor.DecompressFrame(frame, buffer, 0);
                    s.nChannels = 2;
                    outputData = new double[s.nChannels][];
                    output.dataElements = new DataObjectElement[s.nChannels];
                }
                else
                {
                    s.wav = true;
                    stream = stream0;
                    reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                    s.nChannels = waveIO.NumberOfChannels;
                    outputData = new double[s.nChannels][];
                    output.dataElements = new DataObjectElement[s.nChannels];
                }
                for (int i = 0; i < s.nChannels; i++)
                {
                    output.dataElements[i] = new DataObjectElement("", i);
                    outputData[i] = new double[s.length];
                    output.dataElements[i].data = outputData[i];
                }
                setup.Copy(s);
            }
        }

        private static IMp3FrameDecompressor CreateFrameDecompressor(Mp3Frame frame)
        {
            WaveFormat waveFormat = new Mp3WaveFormat(frame.SampleRate, frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                frame.FrameLength, frame.BitRate);
            return new AcmMp3FrameDecompressor(waveFormat);
        }
    
        double[][]  Mp3Delay(int nBytes, byte[] buffer)
        {
            double[][] output = new double[2][];
            output[0] = new double[setup.length];
            output[1] = new double[setup.length];
            if (delayLine.Length-nDelayLine>nBytes)
            {
                for (int i = 0; i < nBytes; i++)
                    delayLine[nDelayLine + i] = buffer[i];
                nDelayLine += nBytes;
                return null;
            }

            for (int j = 0; j < 2; j++)
                for (int i = 0; i < nDelayLine / 4; i++)
                    output[j][i] = (short)((delayLine[4 * i + 2 * j + 1] << 8) | delayLine[4 * i + 2 * j]);
            
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < (delayLine.Length-nDelayLine )/ 4; i++)
                    output[j][i+nDelayLine/4] = (short)((buffer[4 * i + 2 * j + 1] << 8) | buffer[4 * i + 2 * j]);
            
            for (int i = 0; i < nBytes - (delayLine.Length - nDelayLine); i++)
                delayLine[i] = buffer[i + delayLine.Length - nDelayLine];
            
            nDelayLine = nBytes - (delayLine.Length - nDelayLine);
            
            return output;
        }

    }
}

