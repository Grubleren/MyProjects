using System;

namespace JH.Applications
{
    public partial class SolveNbyN
    {
        public double Determinant(double[,] matrix)
        {
            int length = matrix.GetLength(0);
            double det = 0;
            int sgn = 1;

            if (length == 1)
                return matrix[0, 0];

            for (int i = 0; i < length; i++)
            {
                det += sgn * matrix[0,i]*Determinant(SubMatrix(matrix, i));
                sgn *= -1;
            }
            return det;

        }

        double[,] SubMatrix(double[,] matrix, int index)
        {
            int length = matrix.GetLength(0) - 1;
            double[,] subMatrix = new double[length, length];
            for (int i = 0; i < length; i++)
            {
                int k = 0;
                for (int j = 0; j < length; j++)
                {
                    if (k == index)
                        k++;
                    subMatrix[i, j] = matrix[i + 1, k];
                    k++;
                }
            }
            return subMatrix;
        }
    }
}