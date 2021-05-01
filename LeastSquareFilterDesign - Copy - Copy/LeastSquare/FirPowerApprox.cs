using System;
using System.Threading;

using JH.Applications;

namespace JH.Applications
{
    public class FirPowerApprox : ILeastSquare
    {
        public override void Solve(int N, Complex[] Exp, Complex[] D, double[] W, Complex[] H, out double[] result)
        {
            double[] vector = new double[N];
            double[,] matrix = new double[N, N];
            Complex[,] fr = new Complex[N, D.Length];

            for (int j = 0; j < D.Length; j++)
            {
                Complex x = new Complex(1, 0);
                for (int k = 0; k < N; k++)
                {
                    fr[k, j] = x;
                    x *= Exp[j];
                }
            }

            for (int k = 0; k < N; k++)
            {
                for (int i = 0; i < N; i++)
                    for (int j = 0; j < D.Length; j++)
                        matrix[k, i] += (W[j] * (Complex.Conjugate(H[j] * H[j]) * fr[i, j] + (2 * Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j])) * Complex.Conjugate(fr[i, j])) * fr[k, j]).re;

                for (int j = 0; j < D.Length; j++)
                    vector[k] += (W[j] * (Complex.AbsSqr(D[j]) - Complex.AbsSqr(H[j])) * Complex.Conjugate(H[j]) * fr[k, j]).re;

                matrix[k,k] +=1e-14;
            }

            SolveNbyN solveNbyN = new SolveNbyN();
            solveNbyN.Solve(matrix, vector, out result);

        }
    }
}
