using System;

namespace JH.Applications
{
    public class IirPZApprox : ILeastSquare
    {
        public override void Solve(int N, int P, Complex[] Exp, Complex[] D, double[] W, Complex[] H, double scaling, Complex[] zeros, Complex[] poles, out double[] result)
        {
            double[] vector = new double[N];
            double[,] matrix = new double[N, N];
            Complex[,] f = new Complex[N, D.Length];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < N; k++)
                {
                    if (k == 0)
                        f[k, j] = H[j] / scaling;
                    else if (k < P)
                    {
                        f[k, j] = -H[j] / (Complex.Conjugate(Exp[k]) - zeros[k - 1]);
                    }
                    else
                    {
                        f[k, j] = H[j] / (Complex.Conjugate(Exp[k]) - poles[k - P]);
                    }
                }
            }

            for (int k = 0; k < N; k++)
            {
                for (int i = 0; i < N; i++)
                    for (int j = 0; j < D.Length; j++)
                    {
                        matrix[k, i] += (W[j] * (Complex.Conjugate(H[j] * H[j]) * f[i, j] + (2 * Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j])) * Complex.Conjugate(f[i, j])) * f[k, j]).re;
                    }
                for (int j = 0; j < D.Length; j++)
                {
                    vector[k] += (W[j] * (Complex.AbsSqr(D[j]) - Complex.AbsSqr(H[j])) * Complex.Conjugate(H[j]) * f[k, j]).re;
                }
                matrix[k, k] += 1e-14;
            }

            SolveNbyN solveNbyN = new SolveNbyN();
            solveNbyN.Solve(matrix, vector, out result);
        }
    }
}