using System;

using System.Collections.Generic;
using System.Threading;

namespace JH.Applications
{
    public class FftAdaptor: IFunctionBlock
    {
        public enum AveragingType
        {
            Linear,
            Exponential
        }

        private BufferData input;
        private BufferData output;
        public AdaptorSetup setup;

        private Queue<double[]> queue;
        private double[] extraBuffer;

        AutoResetEvent resetEvent = new AutoResetEvent(false);

        public FftAdaptor(DataType dataType)
        {
            output = new BufferData(dataType);
            queue = new Queue<double[]>();
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
                QueueInput(input.buffer);
            }

            if (queue.Count > 0)
            {
                if (queue.Count > 500)
                    Console.WriteLine("FFT Gap");

                output.buffer = queue.Dequeue();
                output.newData = true;
            }
            else
                Thread.Sleep(1);
        }

        private void QueueInput(double[] buffer)
        {
            double[] vector;

            int bufferLength = buffer.Length;
            int extraBufferLength = extraBuffer.Length;
            int length = extraBufferLength + bufferLength;
            int index;
            int vectorLength;

            int offset = 0;
            while (bufferLength - (offset - extraBufferLength) >= setup.length)
            {
                vector = new double[setup.length];
                vectorLength = vector.Length;
                index = Math.Max(0, extraBufferLength - offset);
                for (int j = 0; j < index; j++)
                {
                    vector[j] = extraBuffer[offset + j];
                }
                for (int j = index; j < vectorLength; j++)
                {
                    vector[j] = buffer[offset - extraBufferLength + j];
                }
                queue.Enqueue(vector);
                offset += setup.overlap;
            }

            vector = new double[bufferLength - (offset - extraBufferLength)];
            vectorLength = vector.Length;
            index = Math.Max(0, extraBufferLength - offset);
            for (int j = 0; j < index; j++)
            {
                vector[j] = extraBuffer[offset + j];
            }
            for (int j = index; j < vectorLength; j++)
            {
                vector[j] = buffer[offset - extraBufferLength + j];
            }
            extraBuffer = vector;
        }

        public void Reset()
        {
            extraBuffer = new double[0];
            output.buffer = new double[setup.length];
            queue.Clear();
        }

        public void UpdateSettings()
        {
            output.Allocate(setup.length);
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input = (BufferData)measureData;
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }
    }

    public class AdaptorSetup
    {
        public int length;
        public int overlap;
    }
}
