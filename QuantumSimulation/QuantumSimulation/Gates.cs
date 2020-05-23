using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JH.Applications
{
    public class Gate
    {
        double[,] H;
        double[] inp;
        double[] outp;

        public Gate(double[,] H)
        {
            this.H = (double[,])H.Clone();
            outp = new double[H.GetLength(0)];
        }

        public double[] Input
        {
            set
            {
                inp = value;
                Normalize(inp);
            }
        }

        public double[] Output
        {
            get
            {
                return outp;
            }
        }

        public bool Clock
        {
            get { bool clk = true; return clk; }
            set
            {
                bool clk = value;
                if (clk)
                {
                    process();
                }
            }
        }

        void process()
        {

            double[] outp = Matrix.MulMC(H, inp);
            for (int i = 0; i < outp.Length; i++)
                this.outp[i] = outp[i];
            Normalize(this.outp);

        }
        void Normalize(double[] vec)
        {
            double scale=0;
            for (int i = 0; i < vec.Length; i++)
                scale += vec[i] * vec[i];
            for (int i = 0; i < vec.Length; i++)
                vec[i]/=Math.Sqrt(scale);
        }
    }

    public class SingleGate : Gate
    {
        public SingleGate(double[,]H):base(H)
        {
            
        }
    }

    public class DoubleGate:Gate
    {
         public DoubleGate(double[,]H):base(H)
        {
            
        }
    }
}