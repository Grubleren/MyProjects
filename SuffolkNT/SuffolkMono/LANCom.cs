using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
namespace suffolk
{
    public class LANCom : ILANCom
    {

        private IntPtr[][] Input;
        private short port = 7913;
        public bool connected;
        public bool readyForConnection;

        TcpListener server;
        TcpClient client;
        NetworkStream stream;
        BinaryWriter writer;

        public LANCom()
        {
            Input = new IntPtr[8][];
            connected = false;
            Console.WriteLine("Not connected");
            readyForConnection = true;
        }


        public bool ReadyForConnection()
        {
            return readyForConnection;
        }

        public void WaitForConnection()
        {
            readyForConnection = false;
            Thread thread = new Thread(new ThreadStart(ConnectToHost));
            thread.Start();
        }

        public bool Connected()
        {
            return connected;
        }

        private void ConnectToHost()
        {
            try
            {
                Console.WriteLine("Waiting for connection");
                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                client = server.AcceptTcpClient();
                stream = client.GetStream();
                writer = new BinaryWriter(stream);
                connected = true;
                Console.WriteLine("Connected");
            }
            catch (IOException e)
            {
                Console.WriteLine(e);
            }
        }

        public void Connect(IntPtr[] input, int i)
        {
            Input[i] = new IntPtr[input.Length];
            for (int j = 0; j < input.Length; j++)
            {
                Input[i][j] = input[j];
            }
        }

        public void Compute()
        {
            byte[] bytes;
            try
            {
                bytes = BitConverter.GetBytes((short)-32768);
                Array.Reverse(bytes);
                writer.Write(bytes);
                for (int i = 0; i < Input.Length; i++)
                {
                    for (int j = 0; j < Input[i].Length; j++)
                    {
                        if (i == 7)
                        {
                            long[] dataL = Allocator.DeRefLong(401, Input[i][j]);
                            for (int k = 0; k < dataL.Length - 1; k++)
                            {
                                short data = (short)(1000 * (Math.Log10(dataL[k])));
                                if (data == short.MinValue)
                                    data = 0;
                                else
                                    data -= 6550;
                                bytes = BitConverter.GetBytes((short)data);
                                Array.Reverse(bytes);
                                writer.Write(bytes);
                            }
                            dataL = null;
                        }
                        else
                        {
                            int[] dataI = Allocator.DeRefInt(1, Input[i][j]);
                            for (int k = 0; k < dataI.Length; k++)
                            {
                                int data = dataI[k];
                                if (data == int.MinValue)
                                    data = 0;
                                else
                                    data += 628;
                                bytes = BitConverter.GetBytes((short)data);
                                Array.Reverse(bytes);
                                writer.Write(bytes);
                            }
                            dataI = null;
                        }
                    }
                }
            }
            catch (IOException e)
            {
                try
                {
                    connected = false;
                    readyForConnection = true;
                    Console.WriteLine("Not connected");
                    stream.Close();
                    server.Stop();
                    Console.WriteLine(e);
                }
                catch (IOException e1)
                {
                    Console.WriteLine(e1);
                }
            }
        }

        public Queue<short[]> GetQueue()
        {
            return null;
        }
    }
}
