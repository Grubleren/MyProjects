using System;

namespace JH.Applications
{
    public class Node
    {
        public int layer;
        public int row;
        public double[] W;
        public double[] deltaW;
        public int nW;
        public Node[] inputNodes;
        public double output;
        double V;
        public double B;
        public double deltaB;
        public double sumDev;

        public Node()
        {
        }

        public Node(int layer, int row, int nW)
        {
            this.layer = layer;
            this.row = row;
            this.nW = nW;

            inputNodes = new Node[nW];
            W = new double[nW];
            deltaW = new double[nW];
        }

        public void Process()
        {
            V = 0;
            for (int i = 0; i < nW; i++)
                V += inputNodes[i].output * W[i];
            V -= B;
            output = Sig(V);
         
            sumDev = 0;

        }

        public void Update()
        {

            double dev = dSig(V) * sumDev;

            for (int i = 0; i < nW; i++)
            {
                deltaW[i] += inputNodes[i].output * dev;
                inputNodes[i].sumDev += W[i] * dev;
            }

            deltaB += dev;

        }

        const double x0 = 0;
        double dx0 = 1;
        public double Sig(double x)
        {
            if (layer <1 )
                 return (x > x0) ? (x-x0)*dx0 : 0;
                if (x < -10)
                return 0;
            return 1 / (1 + Math.Exp(-x));
        }
        public double dSig(double x)
        {
            if (layer < 1)
                return (x > x0) ? dx0 : 0;
                if (x < -10)
                return 0;
            return Math.Exp(-x) / Math.Pow(1 + Math.Exp(-x), 2);
        }
    }
}
