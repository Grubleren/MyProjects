using System;

namespace JH.Applications
{
    public partial class SolveNbyN
    {
        int N;
        double[,] matrix;
        double[] vector;
        int[] permutation;
        double[] result;

        public void Solve(double[,] matrix, double[] vector, out double[] result)
        {
            this.N = matrix.GetLength(0);
            this.matrix = matrix;
            this.vector = vector;
            this.permutation = new int[N];
            this.result = new double[N];

            int pivotColumn;
            double pivotElement;

            for (int r = 0; r < N; r++)
            {
                FindPivotElement(r, out pivotColumn, out pivotElement);
                Normalize(r, pivotElement, pivotColumn);
                Pivoting(r, pivotColumn);
            }

            CalculateResult();

            result = this.result;
        }

         void FindPivotElement(int R, out int pivotColumn, out double pivotElement)
        {
            pivotColumn = 0;
            pivotElement = 0; // find abs max

            for (int c = 0; c < N; c++)
            {
                if (Math.Abs(matrix[R, c]) > Math.Abs(pivotElement))
                {
                    pivotElement = matrix[R, c];
                    pivotColumn = c;
                }
            }

            permutation[R] = pivotColumn;

            if (pivotElement == 0)
                    throw new InvalidOperationException("Determinant is zero");
        }

         void Normalize(int R, double pivotElement, int pivotColumn)
        {
            double norm = 1 / pivotElement;

            for (int c = 0; c < N; c++)
                matrix[R, c] *= norm;
            matrix[R, pivotColumn] = 1;
            vector[R] *= norm;
        }

         void Pivoting(int R, int pivotColumn)
        {
            for (int r = R + 1; r < N; r++)
            {
                double norm =  matrix[r, pivotColumn];
                for (int c = 0; c < N; c++)
                {
                    matrix[r, c] -= matrix[R, c] * norm;
                    if (c == pivotColumn)
                        matrix[r, c] = 0;
                }
                vector[r] -= vector[R] * norm;
            }
        }

         void CalculateResult()
        {
            for (int r = N - 1; r >= 0; r--)
            {
                for (int c = r + 1; c < N; c++)
                {
                    vector[r] -= vector[c] * matrix[r, permutation[c]];
                }
            }

            for (int r = 0; r < N; r++)
            {
                result[permutation[r]] = vector[r];
            }

        }
    }
}
