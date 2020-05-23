using System;

namespace JH.Applications
{
    public partial class Upsampling : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        int upFactor;
        int downFactor;
        Calculations calculations;
        Calculations calculations2;
        UpsamplingSetup setup;
        DataObjectElement[] outputData;

        public Upsampling()
        {
            upFactor = 16;
            downFactor = 15;
            calculations = new Calculations(upFactor, downFactor);
            calculations2 = new Calculations(upFactor, downFactor);
            setup = new UpsamplingSetup();
            output = new DataObject();
            outputData = new DataObjectElement[2];
            outputData[0] = new DataObjectElement("", 0);
            outputData[1] = new DataObjectElement("", 1);
            output.dataElements = outputData;
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    double[] input = data.dataElements[dataSelector].data as double[];

                    calculations.Calculate(input);

                    if (data.dataElements.Length==2 && data.dataElements[1] != null)
                    {
                        double[] input2 = data.dataElements[1].data as double[];
                        calculations2.Calculate(input2);
                    }

                    ApplyDescriptors(data);
                    TraverseSubscribers();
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

