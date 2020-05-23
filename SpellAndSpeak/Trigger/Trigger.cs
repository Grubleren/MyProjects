using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using JH.Applications;


namespace SpellAndSpeak
{
    public class Trigger : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
       public bool triggerFound = false;
        int count;
        double[] old;

        public Trigger()
        {
            output = new DataObject();
            output.dataElements = new DataObjectElement[1];
            output.dataElements[0] = new DataObjectElement("data", 0);
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    double[] input = data.dataElements[dataSelector].data as double[];

                    if (!triggerFound)
                    {
                        count = 0;
                        foreach (double sample in input)
                        {
                            if (Math.Abs(sample) > 800)
                            {
                                if (old != null)
                                {
                                    output.dataElements[0].data = old;
                                    TraverseSubscribers();
                                }
                                output.dataElements[0].data = input;
                                TraverseSubscribers();
                                triggerFound = true;
                                Thread thread = new Thread(new ThreadStart(End));
                                thread.Start();
                                break;
                            }
                            old = input.Clone() as double[];
                            count++;
                        }
                    }
                    else
                    {
                        output.dataElements[0].data = input;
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

        void End()
        {
            Thread.Sleep(1000);
            Disposable.Dispose();
            OnCompleted();
            triggerFound = false;
        }

    }
}
