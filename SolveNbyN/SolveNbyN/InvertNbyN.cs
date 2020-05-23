using System;

namespace JH.Applications
{
    public class InvertNbyN
    {
        int N;
        double[,] matrix;
        double[,] temp;
        double[,] result;
        int[] permutation;

        public void Invert(double[,] matrix, out double[,] result)
        {
            this.N = matrix.GetLength(0);
            this.matrix = matrix;
            permutation = new int[N];
            temp = new double[N, N];
            this.result = new double[N, N];

            int pivotColumn;
            double pivotElement;

            for (int r = 0; r < N; r++)
            {
                temp[r, r] = 1;
            }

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

            if (Math.Abs(pivotElement) < 1e-5)
                throw new InvalidOperationException("Determinant is zero");
        }

        void Normalize(int R, double pivotElement, int pivotColumn)
        {
            double norm = 1 / pivotElement;

            for (int c = 0; c < N; c++)
            {
                matrix[R, c] *= norm;
                temp[R, c] *= norm;
            }
            matrix[R, pivotColumn] = 1;
        }

        void Pivoting(int R, int pivotColumn)
        {
            for (int r = 0; r < N; r++)
            {
                if (r != R)
                {
                    double norm = matrix[r, pivotColumn];
                    for (int c = 0; c < N; c++)
                    {
                        matrix[r, c] -= matrix[R, c] * norm;
                        temp[r, c] -= temp[R, c] * norm;
                        if (c == pivotColumn)
                            matrix[r, c] = 0;
                    }
                }
            }
        }

        void CalculateResult()
        {
            for (int r = 0; r < N; r++)
            {
                for (int c = 0; c < N; c++)
                {
                    result[r, c] = temp[permutation[r], c];
                }
            }
        }
    }
}
