using System;
using System.Collections.Generic;

namespace JH.Applications
{
    public class Terminal
    {
        public double[] Y;
        public Node[] inputNodes;
        int expected;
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
            }
        }
        public void Update()
        {
            for (int i = 0; i < nW; i++)
            {
                inputNodes[i].sumDev = 2 * (Y[i] - (expected == i ? 1 : 0));
            }
        }

        public void SetExpected(int expected)
        {
            this.expected = expected;
        }
    }

}
