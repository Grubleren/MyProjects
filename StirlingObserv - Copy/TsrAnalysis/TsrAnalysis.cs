using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JH.Applications
{
    public partial class TsrAnalysis : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {

        Calculations calculations;
        DataObjectElement[] outputData;
        TsrSetup setup;

        public TsrAnalysis()
        {
            setup = new TsrSetup();
            calculations = new Calculations();
            output = new DataObject();
            outputData = new DataObjectElement[1];
            outputData[0] = new DataObjectElement("Autospectrum", 0);
            output.dataElements = outputData;
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    double[] input = data.dataElements[0].data as double[];
                    double[] mixSin = data.dataElements[1].data as double[];
                    double[] mixCos = data.dataElements[2].data as double[];

                    calculations.Calculate(input, mixSin, mixCos);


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
            calculations.Process();
            TraverseSubscribers();
            foreach (IObserver<DataObject> subscriber in subscribers)
                subscriber.OnCompleted();
        }

        public void OnError(Exception error)
        {
            throw new NotImplementedException();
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
                TsrSetup s = value as TsrSetup;

                if (setup == null ||
                    s.M != setup.M)
                {
                    calculations.Allocate(outputData);
                    calculations.Reset();

                    AxisDescriptor axisDescriptor;
                    outputData[0].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = 160;
                    axisDescriptor.step = 1;
                    axisDescriptor.unit = "s";
                    axisDescriptor.squared = true;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Autospectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[0].descriptors.Add(axisDescriptor);

                }
                setup.Copy(s);

            }
        }
    }
    public class TsrSetup : ISetup
    {
        public int M;


        public void Copy(TsrSetup setup)
        {
            M = setup.M;
        }

        public object Clone()
        {
            TsrSetup s = new TsrSetup();
            s.Copy(this);
            return s;
        }
    }
}
