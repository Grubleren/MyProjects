using System;
using JH.Applications;
using System.IO;

namespace JH.Applications
{
    public partial class Statistics : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        public class Calculations
        {
            double[] distribution;
            double[] distribution1;
            DataObjectElement pCount;
            int nClass;
            double range;
            int count = 0;
            int count1 = 0;

            public void Calculate(double[] input)
            {
                for (int i = 0; i < nClass; i++)
                {
                    distribution[i] *= count;
                }
                for (int i =0;i< input.Length;i++)
                {
                    int index = (int)((input[i] +range) / (2*range)* nClass);
                    if (index >= 0 && index < nClass)
                    {
                        distribution[index]++;
                        count++;
                    }
                }
                for (int i=0;i<nClass;i++)
                {
                    distribution[i] /= count;
                }
            }

            public void Calculate1(double[] input1)
            {
                for (int i=0;i<nClass;i++)
                {
                    distribution1[i] *= count;
                }
                for (int i = 0; i < input1.Length; i++)
                {
                    int index1 = (int)((input1[i] +range) / (2*range) * nClass);
                    if (index1 >= 0 && index1 < nClass)
                    {
                        distribution1[index1]++;
                        count1++;
                    }
                }
                for (int i=0;i<nClass;i++)
                {
                    distribution1[i] /= count;
                }
            }

            public void Allocate(int nClass,double range, DataObjectElement[] outputData)
            {
                this.nClass = nClass;
                this.range = range;
                distribution = new double[nClass];
                distribution1 = new double[nClass];
                outputData[(int)StatisticsSignal.Distribution].data = distribution;

            }

            public void Reset()
            {
                count = 0;
                count1 = 0;
                for (int i = 0; i < distribution.Length; i++)
                {
                    distribution[i] = 0;
                    distribution1[i] = 0;
                }
            }
        }
    }
}