using System;
using System.Collections.Generic;

namespace JH.Applications
{
    public partial class Upsampling441480 : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        int upFactor;
        int downFactor;
        Calculations calculations;
        Calculations calculations2;
        UpsamplingSetup setup;
        DataObjectElement[] outputData;
        Queue<double> queue;
        Queue<double> queue2;
        double[] inp;

        public Upsampling441480()
        {
            upFactor = 160;
            downFactor = 147;
            calculations = new Calculations(upFactor, downFactor);
            calculations2 = new Calculations(upFactor, downFactor);
            setup = new UpsamplingSetup();
            output = new DataObject();
            outputData = new DataObjectElement[2];
            outputData[0] = new DataObjectElement("", 0);
            outputData[1] = new DataObjectElement("", 1);
            output.dataElements = outputData;
            queue = new Queue<double>();
            queue2 = new Queue<double>();
            inp = new double[4410];
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    double[] input = data.dataElements[dataSelector].data as double[];

                    for (int i = 0; i < input.Length; i++)
                        queue.Enqueue(input[i]);

                    if (data.dataElements[1] != null)
                    {
                        double[] input2 = data.dataElements[1].data as double[];

                        for (int i = 0; i < input2.Length; i++)
                            queue2.Enqueue(input2[i]);
                    }
                    else
                        outputData[1] = null;

                    while (queue.Count > inp.Length)
                    {
                        for (int i = 0; i < inp.Length; i++)
                            inp[i] = queue.Dequeue();

                        calculations.Calculate(inp);

                        if (data.dataElements.Length >= 2)
                        {

                            for (int i = 0; i < inp.Length; i++)
                                inp[i] = queue2.Dequeue();

                            calculations2.Calculate(inp);
                        }

                        ApplyDescriptors(data);
                        TraverseSubscribers();
                    }
                }
                catch
                {
                    error = true;
                    TraverseError();
                }
            }
        }

        public void OnCompleted()
        {
            foreach (IObserver<DataObject> subscriber in subscribers)
                subscriber.OnCompleted();
        }

        public void OnError(Exception e)
        {
            Console.WriteLine(e.Message);
        }

        public override void Reset()
        {
            error = false;
            calculations.Reset();
            calculations2.Reset();
        }

        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                UpsamplingSetup s = value as UpsamplingSetup;

                if (setup == null ||
                    s.length != setup.length)
                {
                    int outputlength = s.length * upFactor / downFactor;

                    calculations.Allocate(outputlength, outputData[0]);
                    calculations2.Allocate(outputlength, outputData[1]);
                }

                setup.Copy(s);
            }
        }

    }

}

