using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace JH.Applications
{
    public unsafe class PlayBack : SoundCardBase
    {
        private BufferData output;
        private FileStream stream;
        private BinaryReader reader;
        private WaveIO waveIO;

        public PlayBack(DataType dataType)
        {
            waveIO = new WaveIO();
            output = new BufferData(dataType);
        }

        public void SetDataRequested(bool dataRequested)
        {
            this.dataRequested = dataRequested;
        }

        public override void Compute()
        {
            output.newData = false;
            if (dataRequested && reader.BaseStream.Length - reader.BaseStream.Position > 2 * setup.bufferSize)
            {
                dataRequested = false;
                waveIO.ReadSamples(reader, output.buffer);
                output.newData = true;
            }
            else
            {
                dataRequested = false;
            }
        }

        public override void Reset()
        {
            reader.BaseStream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            dataRequested = true;
            output.newData = false;
        }

        public override void UpdateSettings()
        {
            output.Allocate(setup.bufferSize);

            if (stream != null)
                stream.Close();
            stream = new FileStream(setup.path, FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(stream);
            waveIO.ReadWaveFileInfo(reader);
        }

        public override void SetInput(FunctionBlockData measureData)
        {
        }

        public override FunctionBlockData GetOutput()
        {
            return output;
        }

        public void SetSetup(SoundCardSetup setup)
        {
            this.setup = setup;
        }

    }

}
