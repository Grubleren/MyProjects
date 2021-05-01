using System;
using JH.Applications;
using System.Threading;

namespace JH.Applications
{
    public partial class Statistics : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        public enum StatisticsSignal
        {
            Distribution = 0,
            Distribution2 = 1,
        }

        Calculations calculations;
        DataObjectElement[] outputData;
        StatisticsSetup setup;


        public Statistics()
        {
            setup = new StatisticsSetup();
            calculations = new Calculations();
            output = new DataObject();
            outputData = new DataObjectElement[2];
            outputData[0] = new DataObjectElement("Distribution", 0);
            outputData[1] = new DataObjectElement("Distribution2", 1);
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

                    if (data.dataElements.Length == 2 && data.dataElements[1] != null)
                    {
                        double[] input2 = data.dataElements[1].data as double[];
                        calculations.Calculate1(input2);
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
        }

        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                StatisticsSetup s = value as StatisticsSetup;

                if (setup == null || s.nClass != setup.nClass || s.range != setup.range)
                {
                    calculations.Allocate(s.nClass, s.range, outputData);
                    calculations.Reset();

                    ScaleDescriptor scaleDescriptor;
                    scaleDescriptor = new ScaleDescriptor();
                    scaleDescriptor.min = 0;
                    scaleDescriptor.max = 0.025;
                    AxisDescriptor axisDescriptor;
                    outputData[0].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = s.nClass - 1;
                    axisDescriptor.step = 1;
                    axisDescriptor.unit = "";
                    axisDescriptor.squared = false;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Timesignal";
                    axisDescriptor.domain = "Time";
                    outputData[0].descriptors.Add(axisDescriptor);
                    outputData[0].descriptors.Add(scaleDescriptor);

                    outputData[1].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = s.nClass - 1;
                    axisDescriptor.step = 1;
                    axisDescriptor.unit = "";
                    axisDescriptor.squared = false;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Timesignal";
                    axisDescriptor.domain = "Time";
                    outputData[1].descriptors.Add(axisDescriptor);
                    outputData[1].descriptors.Add(scaleDescriptor);

                }
                setup.Copy(s);

            }
        }
    }

    public class StatisticsSetup : ISetup
    {
        public int nClass;
        public double range;
        public int type;


        public void Copy(StatisticsSetup setup)
        {
            nClass = setup.nClass;
            range = setup.range;
            type = setup.type;
        }

        public object Clone()
        {
            StatisticsSetup s = new StatisticsSetup();
            s.Copy(this);
            return s;
        }
    }
}
