using System;
using System.Threading;

using JH.Applications;

namespace JH.Applications
{
    public class IirComplexApprox : ILeastSquare
    {
        public override void Solve(int N, int P, Complex[] Exp, Complex[] D, double[] W, Complex[] H, Complex[] A, out double[] result)
        {
            double[] vector = new double[N];
            double[,] matrix = new double[N, N];
            Complex[,] f = new Complex[N, D.Length];

            for (int j = 0; j < D.Length; j++)
            {
                Complex x = 1 / A[j];
                for (int k = 0; k < N; k++)
                {
                    f[k, j] = x;

                    if (k != P - 1)
                        x *= Exp[j];
                    else
                        x = -H[j] / A[j] * Exp[j];
                }
            }


            for (int k = 0; k < N; k++)
            {
                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < D.Length; j++)
                    {
                        matrix[k, i] += (W[j] * Complex.Conjugate(f[i, j]) * f[k, j]).re;
                    }
                }
                for (int j = 0; j < D.Length; j++)
                {
                    vector[k] += (W[j] * Complex.Conjugate(D[j] - H[j]) * f[k, j]).re;
                }
                matrix[k, k] += 1e-14;
            }

            SolveNbyN solveNbyN = new SolveNbyN();
            solveNbyN.Solve(matrix, vector, out result);

        }
    }
}
