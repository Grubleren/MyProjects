using System;
using JH.Applications;
using System.Threading;

namespace JH.Applications
{
    public partial class FftAnalysis : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        public enum FftSignal
        {
            Timesignal = 0,
            InstSpectrum = 1,
            AutoSpectrum = 2,
            Autocorrelation = 3,
            AutocorrelationII = 4,
            Count = 5,
            Frf =6,
            AutoSpectrum1 =7,
            AutoSpectrum2 = 8
        }

        public enum AveragingType
        {
            Linear,
            Exponential
        }

        Calculations calculations;
        DataObjectElement[] outputData;
        FftSetup setup;


        public FftAnalysis()
        {
            setup = new FftSetup();
            calculations = new Calculations();
            output = new DataObject();
            outputData = new DataObjectElement[9];
            outputData[0] = new DataObjectElement("Time",0);
            outputData[1] = new DataObjectElement("Inst",1);
            outputData[2] = new DataObjectElement("Autospectrum",2);
            outputData[3] = new DataObjectElement("Autocorrelation", 3);
            outputData[4] = new DataObjectElement("AutocorrelationII", 4);
            outputData[5] = new DataObjectElement("Count", 5);
            outputData[6] = new DataObjectElement("FRF", 6);
            outputData[7] = new DataObjectElement("Autospectrum1", 7);
            outputData[8] = new DataObjectElement("Autospectrum2", 8);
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

                    if (data.dataElements[1] != null)
                    {
                        double[] input1 = input;
                        double[] input2 = data.dataElements[1].data as double[];
                        calculations.Calculate(input1, input2);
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
                FftSetup s = value as FftSetup;

                if (setup == null ||
                    s.M != setup.M ||
                    s.averagingType != setup.averagingType ||
                    s.numberOfAverages != setup.numberOfAverages)
                {
                    calculations.averagingType = s.averagingType;
                    calculations.numberOfAverages = s.numberOfAverages;
                    calculations.Allocate(s.M, outputData);
                    calculations.Reset();

                    AxisDescriptor axisDescriptor;
                    outputData[0].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = ((1 << s.M)-1) / 51200.0;
                    axisDescriptor.step = 1 / 51200.0;
                    axisDescriptor.unit = "s";
                    axisDescriptor.squared = false;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Timesignal";
                    axisDescriptor.domain = "Time";
                    outputData[0].descriptors.Add(axisDescriptor);
                  
                    outputData[3].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = ((1 << s.M)-1) / 51200.0;
                    axisDescriptor.step = 1 / 51200.0;
                    axisDescriptor.unit = "s";
                    axisDescriptor.squared = true;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Autospectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[3].descriptors.Add(axisDescriptor);
                    
                    outputData[4].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = ((1 << s.M)-1) / 51200.0;
                    axisDescriptor.step = 1 / 51200.0;
                    axisDescriptor.unit = "s";
                    axisDescriptor.squared = true;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Autospectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[4].descriptors.Add(axisDescriptor);
                    
                    outputData[1].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = 20000;
                    axisDescriptor.step = 1024.0 / (1 << s.M) * 50;
                    axisDescriptor.unit = "Hz";
                    axisDescriptor.squared = false;
                    axisDescriptor.complex = true;
                    axisDescriptor.function = "Fourierspectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[1].descriptors.Add(axisDescriptor);
                    
                    outputData[2].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = 20000;
                    axisDescriptor.step = 1024.0 / (1 << s.M) * 50;
                    axisDescriptor.unit = "Hz";
                    axisDescriptor.squared = true;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Autospectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[2].descriptors.Add(axisDescriptor);

                    outputData[6].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = 20000;
                    axisDescriptor.step = 1024.0 / (1 << s.M) * 50;
                    axisDescriptor.unit = "Hz";
                    axisDescriptor.squared = false;
                    axisDescriptor.complex = true;
                    axisDescriptor.function = "Fourierspectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[6].descriptors.Add(axisDescriptor);

                    outputData[7].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = 20000;
                    axisDescriptor.step = 1024.0 / (1 << s.M) * 50;
                    axisDescriptor.unit = "Hz";
                    axisDescriptor.squared = true;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Autospectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[7].descriptors.Add(axisDescriptor);

                    outputData[8].descriptors.Clear();
                    axisDescriptor = new AxisDescriptor();
                    axisDescriptor.axisType = DisplayComponent.AxisType.Lin;
                    axisDescriptor.min = 0;
                    axisDescriptor.max = 20000;
                    axisDescriptor.step = 1024.0 / (1 << s.M) * 50;
                    axisDescriptor.unit = "Hz";
                    axisDescriptor.squared = true;
                    axisDescriptor.complex = false;
                    axisDescriptor.function = "Autospectrum";
                    axisDescriptor.domain = "Frequency";
                    outputData[8].descriptors.Add(axisDescriptor);

                }
                setup.Copy(s);

            }
        }
    }

    public class FftSetup : ISetup
    {
        public int M;
        public FftAnalysis.AveragingType averagingType;
        public int numberOfAverages;
        public int type;
        

        public void Copy(FftSetup setup)
        {
            M = setup.M;
            averagingType = setup.averagingType;
            numberOfAverages = setup.numberOfAverages;
            type = setup.type;
        }

        public object Clone()
        {
            FftSetup s = new FftSetup();
            s.Copy(this);
            return s;
        }
    }
}
