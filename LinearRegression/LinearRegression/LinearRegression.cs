using System;

namespace JH.Applications
{
    public delegate double AEventHandler(int k, int p);
    public delegate double DEventHandler(int p);

    public class LinearRegression
    {
        private event AEventHandler A;
        private event DEventHandler D;

        public void Solve(int N, int P, out double[] result)
        {
            if (A == null || D == null)
                throw new InvalidOperationException("Missing event handlers");

            double[,] matrix = new double[N, N];
            double[] vector = new double[N];

            for (int p = 0; p < P; p++)
            {
                double Dp = D(p);
                for (int r = 0; r < N; r++)
                {
                    double Arp = A(r, p);
                    for (int c = 0; c < N; c++)
                    {
                        matrix[r, c] += A(c, p) * Arp;
                    }
                    vector[r] += Dp * Arp;
                }
            }

            SolveNbyN solve = new SolveNbyN();
            solve.Solve(N, matrix, vector, out result);
        }

        public event AEventHandler Aevent
        {
            add { A += value; }
            remove { A -= value; }
        }

        public event DEventHandler Devent
        {
            add { D += value; }
            remove { D -= value; }
        }
    }
}
