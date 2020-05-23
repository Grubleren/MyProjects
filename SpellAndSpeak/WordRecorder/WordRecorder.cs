using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using JH.Applications;

namespace SpellAndSpeak
{
    public class WordRecorder : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        public FileStream stream;
        public bool end = false;

        public WordRecorder()
        {
            
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    double[] input = data.dataElements[dataSelector].data as double[];
                    double[] log10 = new double[input.Length];
                    for (int i = 0; i < log10.Length; i++)
                        log10[i] = 10 * Math.Log10(input[i]);

                    byte[] bytes = new byte[log10.Length * 8];

                    Buffer.BlockCopy(log10, 0, bytes, 0, bytes.Length);

                    stream.Write(bytes, 0, bytes.Length);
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
            stream.Close();
            end = true;
        }

        public void OnError(Exception e)
        {
        }

    }
}
