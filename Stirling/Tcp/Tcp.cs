using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace JH.Applications
{
    public class Tcp : SoundCardBase
    {

        private BufferData output;
        TcpClient client;
        private NetworkStream stream;
        private BinaryReader reader;
        private StreamWriter streamWriter;

        public Tcp(DataType dataType)
        {
            output = new BufferData(dataType);
        }

        public void SetDataRequested(bool dataRequested)
        {
            this.dataRequested = dataRequested;
        }

        public override void Compute()
        {
            output.newData = false;
            if (dataRequested)
            {
                dataRequested = false;
                for (int i = 0; i < setup.bufferSize; i++)
                {
                    byte b0 = reader.ReadByte();
                    byte b1 = reader.ReadByte();
                    byte b2 = reader.ReadByte();
                    int v = (int)(b0 << 8 | b1 << 16 | b2 << 24);
                    output.buffer[i] = 0.008087048 * v;
                }
                output.newData = true;
            }
        }

        public override void Reset()
        {
            client = new TcpClient();
            client.Connect("192.168.0.9", 1812);
            stream = client.GetStream();
            reader = new BinaryReader(stream);
            streamWriter = new StreamWriter(stream);
            streamWriter.WriteLine();
            streamWriter.Flush();
            byte b;
            for (int i = 0; i < 13; i++)
            {
                b = 0;
                while (b != 10)
                    b = reader.ReadByte();
            }
            for (int i = 0; i < 44; i++)
                reader.ReadByte();
            Console.WriteLine("{0}   {1}   {2}", reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
            dataRequested = true;
            output.newData = false;
        }

        public override void UpdateSettings()
        {
            output.Allocate(setup.bufferSize);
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

