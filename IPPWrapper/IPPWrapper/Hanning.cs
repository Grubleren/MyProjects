using System;

namespace JH.Applications
{
    class Hanning
    {
        public double[] hanning;

        public void Init(int N)
        {
            hanning = new double[N];
            for (int i = 0; i < N; i++)
                hanning[i] = 1 - Math.Cos(2 * Math.PI / N * i);
        }
    }
}
