using System;
using System.Collections;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace JH.Applications
{
    public class Launchpad : IGenerator
    {
        GeneratorAbstraction abstraction;
        TcpClient client;
        NetworkStream stream;
        BinaryReader reader;

        public Launchpad()
        {
        }

        public GeneratorAbstraction BaseClass
        {
            set { abstraction = value; }
        }

        public void GenerateNextBuffer()
        {

            for (int i = 0; i < abstraction.buffer.Length; i++)
            {
                short l0 = reader.ReadInt16();
                short l1 = reader.ReadInt16();
                abstraction.buffer[i] = l0 *10.85;
            }
        }

        public void Init()
        {
            client = new TcpClient();
            client.Connect("192.168.1.1", 7913);
            stream = client.GetStream();
            reader = new BinaryReader(stream);
         }

        public void Stop()
        {
            if (stream != null)
            {
                BinaryWriter writer = new BinaryWriter(stream);
                writer.Write('0');
                byte[] b = new byte[1000];
                int l;
                do
                {
                    l = reader.Read(b, 0, b.Length);
                }
                while (l == b.Length);
                client.Close();
                stream = null;
            }
        }

    }
}
