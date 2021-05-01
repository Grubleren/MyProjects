using System;

namespace JH.Applications
{
    public class Hanning2D
    {
        public double[][] hanning;

        public void Init(int N, double r)
        {
            double r2 = r * r;
            hanning = new double[N][];
            for (int k = 0; k < N; k++)
            {
                hanning[k] = new double[N];
                for (int m = 0; m < N; m++)
                {
                    int k1 = k;
                    if (k1 >= N / 2)
                        k1 -= N;
                    int m1 = m;
                    if (m1 >= N / 2)
                        m1 -= N;

                    double km2 = k1 * k1 + m1 * m1;

                    if (km2 > r2)
                        hanning[k][m] = 0;
                    else
                        hanning[k][m] = 1 + Math.Cos(Math.PI / r * Math.Sqrt(km2));
                }
            }
        }
    }
}
