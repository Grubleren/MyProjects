using System;
using System.Collections.Generic;

namespace JH.Applications
{
    public class Terminal
    {
        public double[] Y;
        public Node[] inputNodes;
        int expected;
        int[] exp;
        public int nW;

        public Terminal(int nW)
        {
            this.nW = nW;

            inputNodes = new Node[nW];
            Y = new double[nW];
        }

        public void Process()
        {
            for (int i = 0; i < nW; i++)
            {
                Y[i] = inputNodes[i].output;
        //        Console.WriteLine(Y[i]);
            }
        }
        public void Update()
        {
            int ln = 1;
            int le = 0;
            while (ln < exp.Length)
            {
                ln <<= 1;
                le++;
            }
            for (int i = 0; i < nW; i++)
            {
                int j = i % le;
                int k = i / le;
                int e = (exp[k] & (1 << j)) > 0 ? 1 : 0;
                inputNodes[i].sumDev = 2 * (Y[i] - e);
            }
        }

        public void SetExpected(int expected)
        {
            this.expected = expected;
        }
        public void SetExpected(int[] exp)
        {
            this.exp = exp;
        }
    }

}
