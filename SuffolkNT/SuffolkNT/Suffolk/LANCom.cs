using System.Collections.Generic;
using System.Threading;
using System;
namespace suffolk
{
    public class LANCom : ILANCom
    {

        private IntPtr[][] Input;
        public bool connected;
        public bool readyForConnection;

        Queue<short[]> queue;

        public LANCom()
        {
            Input = new IntPtr[8][];
            connected = false;
            readyForConnection = true;
            queue = new Queue<short[]>(5);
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
            connected = true;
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
            short[] buffer = new short[500];
            int count = 0;
            for (int i = 0; i < Input.Length; i++)
            {
                for (int j = 0; j < Input[i].Length; j++)
                {
                    if (i == 7)
                    {
                        long[] dataL = Allocator.DeRefLong(401, Input[i][j]);
                        for (int k = 0; k < dataL.Length; k++)
                        {
                            short data = (short)(1000 * Math.Log10(dataL[k]));
                            if (data == short.MinValue)
                                data = 0;
                            else
                                data -= 5700;
                            buffer[count] = data;
                            count++;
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
                                data += 420;
                            buffer[count] = (short)data;
                            count++;
                        }
                        dataI = null;
                    }
                }
            }
            queue.Enqueue(buffer);
        }

        public Queue<short[]> GetQueue()
        {
            return queue;
        }
    }
}
