using System;

using JH.Applications;
using System.Collections.Generic;

namespace JH.Applications
{
    public class Vector
    {
        public static int[] Find(double[] v)
        {
            List<int> indexList = new List<int>();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != 0)
                    indexList.Add(i);
            }

            return indexList.ToArray();
        }

        public static int[] FindGt(double[] v, double limit)
        {
            List<int> indexList = new List<int>();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > limit)
                    indexList.Add(i);
            }

            return indexList.ToArray();
        }

        public static bool All(double[] v)
        {
            bool found = false;
            foreach (double x in v)
            {
                if (x == 0)
                {
                    found = true;
                    break;
                }
            }

            return !found;
        }

        public static bool AllLess(double[] v, double max)
        {
            bool found = false;
            foreach (double x in v)
            {
                if (x > max)
                {
                    found = true;
                    break;
                }
            }

            return !found;
        }

        public static double[] SubVector(double[] v, int index0, int index1)
        {
            double[] returnValue;

            if (index0 <= index1)
            {
                returnValue = new double[index1 - index0 + 1];

                for (int i = 0; i < returnValue.Length; i++)
                    returnValue[i] = v[index0 + i];
            }
            else
            {
                returnValue = new double[index0 - index1 + 1];

                for (int i = 0; i < returnValue.Length; i++)
                    returnValue[i] = v[index0 - i];
            }
            return returnValue;
        }

        public static double[] Selection(double[] v, int[] indices)
        {
            double[] returnValue = new double[indices.Length];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
                returnValue[count++] = v[indices[i]];

            return returnValue;
        }

        public static Complex[] Selection(Complex[] v, int[] indices)
        {
            Complex[] returnValue = new Complex[indices.Length];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
                returnValue[count++] = v[indices[i]];

            return returnValue;
        }

        public static double[] Concat(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length + v1.Length];

            for (int i = 0; i < v0.Length; i++)
                returnValue[i] = v0[i];

            for (int i = 0; i < v1.Length; i++)
                returnValue[v0.Length + i] = v1[i];

            return returnValue;
        }

        public static double[] Init(double start, double end, double increment)
        {
            double[] returnValue = new double[(int)((end - start) / increment) + 1];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = start + increment * i;

            return returnValue;
        }

        public static double[] Init(int n, double value)
        {
            double[] returnValue = new double[n];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = value;

            return returnValue;
        }

        public static Complex[] Init(int n, Complex value)
        {
            Complex[] returnValue = new Complex[n];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = value;

            return returnValue;
        }

        public static double[] Sqrt(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Sqrt(input[i]);

            return returnValue;
        }

        public static double[] ChangeSign(double[] d)
        {
            double[] returnValue = new double[d.Length];

            for (int i = 0; i < d.Length; i++)
                returnValue[i] = -d[i];

            return returnValue;
        }

        public static Complex[] ChangeSign(Complex[] c)
        {
            Complex[] returnValue = new Complex[c.Length];

            for (int i = 0; i < c.Length; i++)
                returnValue[i] = new Complex(-c[i].re, -c[i].im);

            return returnValue;
        }

        public static Complex[] Conjugate(Complex[] input)
        {
            Complex[] returnValue = new Complex[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = JH.Applications.Complex.Conjugate(input[i]);

            return returnValue;
        }

        public static double[] Real(Complex[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i].re;

            return returnValue;
        }

        public static double[] Imag(Complex[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i].im;

            return returnValue;
        }

        public static double[] Sqr(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Pow(input[i], 2);

            return returnValue;
        }

        public static double Max(double[] input)
        {
            double max = double.MinValue;

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] > max)
                    max = input[i];
            }

            return max;
        }

        public static double[] Abs(double[] input)
        {
            double[] abs = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                abs[i] = Math.Abs(input[i]);

            return abs;
        }

        public static double[] Abs(Complex[] input)
        {
            double[] abs = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                abs[i] = Math.Sqrt(Math.Pow(input[i].re, 2) + Math.Pow(input[i].im, 2));

            return abs;
        }

        public static double[] AbsSqr(Complex[] input)
        {
            double[] abs = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                abs[i] = Math.Pow(input[i].re, 2) + Math.Pow(input[i].im, 2);

            return abs;
        }

        public static double[] Angle(Complex[] v)
        {
            double[] returnValue = new double[v.Length];

            for (int i = 0; i < v.Length; i++)
                returnValue[i] = Math.Atan2(v[i].im, v[i].re);

            return returnValue;
        }

        public static double[] Scale(double[] input, double scale)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i] * scale;

            return returnValue;
        }

        public static Complex[] Scale(Complex[] input, double scale)
        {
            Complex[] returnValue = new Complex[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i] * scale;

            return returnValue;
        }

        public static double[] Add(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] + v1[i];
            }

            return returnValue;
        }

        public static Complex[] Add(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] + v1[i];
            }

            return returnValue;
        }

        public static Complex[] Sub(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] - v1[i];
            }

            return returnValue;
        }

        public static double[] Sub(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] - v1[i];
            }

            return returnValue;
        }

        public static double Dot(double[] v0, double[] v1)
        {
            double returnValue = 0;

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue += v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex Dot(Complex[] v0, Complex[] v1)
        {
            Complex returnValue = new Complex(0, 0);

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue += v0[i] * v1[i];
            }

            return returnValue;
        }

        public static double Sum(double[] v0)
        {
            double returnValue = 0;

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue += v0[i];
            }

            return returnValue;
        }

        public static double[] Mul(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex[] Mul(Complex[] v0, double[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex[] Mul(double[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex[] Mul(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static double[] Div(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
                returnValue[i] = v0[i] / v1[i];

            return returnValue;
        }

        public static Complex[] Div(double[] d, Complex[] c)
        {
            Complex[] returnValue = new Complex[d.Length];

            for (int i = 0; i < d.Length; i++)
                returnValue[i] = d[i] / c[i];

            return returnValue;
        }

        public static Complex[] Div(Complex[] c, double[] d)
        {
            Complex[] returnValue = new Complex[c.Length];

            for (int i = 0; i < c.Length; i++)
                returnValue[i] = c[i] / d[i];

            return returnValue;
        }

        public static Complex[] Div(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
                returnValue[i] = v0[i] / v1[i];

            return returnValue;
        }

        public static double[] Cos(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Cos(input[i]);

            return returnValue;
        }

        public static double[] Sin(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Sin(input[i]);

            return returnValue;
        }

        public static Complex[] Complex(double[] re, double[] im)
        {
            Complex[] returnValue = new Complex[re.Length];

            for (int i = 0; i < re.Length; i++)
                returnValue[i] = new Complex(re[i], im[i]);

            return returnValue;
        }

        public static Complex[] Roots(double[] input)
        {
            Complex[] roots = new Complex[input.Length - 1];
            return roots;
        }

        public static Complex[] FrequencyResponse(double[] a, double[] omega)
        {
            Complex[] H = new Complex[omega.Length];

            for (int i = 0; i < omega.Length; i++)
                for (int j = 0; j < a.Length; j++)
                {
                    H[i] += a[j] * new Complex(Math.Cos(omega[i] * j), -Math.Sin(omega[i] * j));
                }

            return H;
        }

        public static double SumSqr(double[] a)
        {
            double sum = 0;
            for (int i = 0; i < a.Length; i++)
                sum += a[i] * a[i];

            return sum;
        }

        public static double[] Summa(double[] a, double[] b)
        {
            double[] sum = new double[a.Length];
            for (int i = 0; i < a.Length; i++)
                sum[i] = a[i] + b[i];

            return sum;
        }

    }

    public class Matrix
    {
        public static double[,] Real(Complex[,] m)
        {
            double[,] returnValue = new double[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r, c] = m[r, c].re;

            return returnValue;
        }

        public static double[,] Imag(Complex[,] m)
        {
            double[,] returnValue = new double[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r, c] = m[r, c].im;

            return returnValue;
        }

        public static double[,] MulCR(double[] vc, double[] vr)
        {
            double[,] returnValue = new double[vc.Length, vr.Length];

            for (int r = 0; r < vc.Length; r++)
                for (int c = 0; c < vr.Length; c++)
                    returnValue[r, c] = vc[r] * vr[c];

            return returnValue;
        }

        public static Complex MulRC(Complex[] v0, Complex[] v1)
        {
            Complex returnValue = new Complex(0, 0);

            for (int r = 0; r < v0.Length; r++)
                returnValue += v0[r] * v1[r];

            return returnValue;
        }

        public static double MulRC(double[] v0, double[] v1)
        {
            double returnValue = 0;

            for (int r = 0; r < v0.Length; r++)
                returnValue += v0[r] * v1[r];

            return returnValue;
        }

        public static Complex MulRC(Complex[] v0, double[] v1)
        {
            Complex returnValue = new Complex(0, 0);

            for (int r = 0; r < v0.Length; r++)
                returnValue += v0[r] * v1[r];

            return returnValue;
        }

        public static Complex[] MulMC(Complex[,] m, Complex[] v)
        {
            Complex[] returnValue = new Complex[m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r] += m[r, c] * v[c];

            return returnValue;
        }

        public static Complex[] MulMC(Complex[,] m, double[] v)
        {
            Complex[] returnValue = new Complex[m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r] += m[r, c] * v[c];

            return returnValue;
        }

        public static double[] MulMC(double[,] m, double[] v)
        {
            double[] returnValue = new double[m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r] += m[r, c] * v[c];

            return returnValue;
        }

        public static double[] MulRM(double[] v, double[,] m)
        {
            double[] returnValue = new double[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[r] += m[r, c] * v[r];

            return returnValue;
        }

        public static Complex[] MulRM(Complex[] v, Complex[,] m)
        {
            Complex[] returnValue = new Complex[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[c] += m[r, c] * v[r];

            return returnValue;
        }

        public static double[] MulCMD(double[] v, double[,] m)
        {
            double[] returnValue = new double[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[c] += m[r, c] * v[c];

            return returnValue;
        }

        public static Complex[,] MulCM(Complex[] v, Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(0), m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[r, c] = m[r, c] * v[r];

            return returnValue;
        }

        public static double[,] MulCM(double[] v, double[,] m)
        {
            double[,] returnValue = new double[m.GetLength(0), m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[r, c] = m[r, c] * v[r];

            return returnValue;
        }

        public static double[,] MulMMEE(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m1.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                    returnValue[r, c] = m0[r, c] * m1[r, c];

            return returnValue;
        }

        public static Complex[,] MulMM(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m1.GetLength(1)];

            for (int c1 = 0; c1 > m1.GetLength(1); c1++)
                for (int r = 0; r < m0.GetLength(0); r++)
                    for (int c = 0; c < m0.GetLength(1); r++)
                        returnValue[r, c1] += m0[r, c] * m1[c, c1];

            return returnValue;
        }

        public static double[,] MulMM(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m1.GetLength(1)];

            for (int c1 = 0; c1 < m1.GetLength(1); c1++)
                for (int r = 0; r < m0.GetLength(0); r++)
                    for (int c = 0; c < m0.GetLength(1); c++)
                        returnValue[r, c1] += m0[r, c] * m1[c, c1];

            return returnValue;
        }

        public static double[,] Selection(double[,] m, int[] indices)
        {
            double[,] returnValue = new double[indices.Length, m.GetLength(1)];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                    returnValue[count, j] = m[indices[i], j];
                count++;
            }
            return returnValue;
        }

        public static Complex[,] Transpose(Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(1), m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[c, r] = m[r, c];

            return returnValue;
        }

        public static double[,] Transpose(double[,] m)
        {
            double[,] returnValue = new double[m.GetLength(1), m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[c, r] = m[r, c];

            return returnValue;
        }

        public static Complex[,] Conjugate(Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); r++)
                    returnValue[r, c] = JH.Applications.Complex.Conjugate(m[r, c]);

            return returnValue;
        }

        public static Complex[,] Complex(double[,] m0, double[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c].re = m0[r, c];
                    returnValue[r, c].im = m1[r, c];
                }

            return returnValue;
        }

        public static Complex[,] ConcatR(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m0.GetLength(1) + m1.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c];
                }

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m1.GetLength(1); c++)
                {
                    returnValue[r, c + m0.GetLength(1)] = m1[r, c];
                }

            return returnValue;
        }

        public static Complex[,] ConcatC(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0) + m1.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c];
                }

            for (int r = 0; r < m1.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r + m0.GetLength(0), c] = m1[r, c];
                }

            return returnValue;
        }

        public static double[,] ConcatC(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0) + m1.GetLength(0), m1.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c];
                }

            for (int r = 0; r < m1.GetLength(0); r++)
                for (int c = 0; c < m1.GetLength(1); c++)
                {
                    returnValue[r + m0.GetLength(0), c] = m1[r, c];
                }

            return returnValue;
        }

        public static Complex[,] SubMatrixC(Complex[,] m0, int start, int end)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), end - start + 1];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c + start];
                }

            return returnValue;
        }

        public static double[,] SubMatrixMM(double[,] m0, int r1, int c1, int r2, int c2)
        {
            double[,] returnValue = new double[r2 - r1 + 1, c2 - c1 + 1];

            for (int r = r1; r < r2 + 1; r++)
                for (int c = c1; c < c2 + 1; c++)
                {
                    returnValue[r - r1, c - c1] = m0[r, c];
                }

            return returnValue;
        }

        public static double[,] Add(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c] + m1[r, c];
                }

            return returnValue;
        }

        public static double[,] Sub(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c] - m1[r, c];
                }

            return returnValue;
        }

        public static double[,] Scale(double[,] m0, double scale)
        {
            double[,] returnValue = new double[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c] * scale;
                }

            return returnValue;
        }

        public static double[,] Unit(int size)
        {
            double[,] returnValue = new double[size, size];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    if (r == c)
                        returnValue[r, c] = 1;
                }

            return returnValue;
        }

        public static double[,] Invert(double[,] A)
        {
            int N = A.GetLength(0);
            if (N != A.GetLength(1))
                throw new Exception();

            double[,] returnValue = new double[N, N];
            double[] r;
            SolveNbyN solve = new SolveNbyN();

            for (int i = 0; i < N; i++)
            {
                double[,] Aa = (double[,])A.Clone();
                double[] c = new double[N];
                c[i] = 1;
                solve.Solve(Aa, c, out r);
                for (int j = 0; j < N; j++)
                {
                    returnValue[j, i] = r[j];
                }
            }

            return returnValue;
        }

        public static double[,] ChangeSign(double[,] input)
        {
            double[,] returnValue = new double[input.GetLength(0), input.GetLength(1)];

            for (int i = 0; i < input.GetLength(0); i++)
                for (int j = 0; j < input.GetLength(1); j++)
                    returnValue[i, j] = -input[i, j];

            return returnValue;
        }

        public static double[,] Cos(double[,] input)
        {
            double[,] returnValue = new double[input.GetLength(0), input.GetLength(1)];

            for (int i = 0; i < input.GetLength(0); i++)
                for (int j = 0; j < input.GetLength(1); j++)
                    returnValue[i, j] = Math.Cos(input[i, j]);

            return returnValue;
        }

        public static double[,] Sin(double[,] input)
        {
            double[,] returnValue = new double[input.GetLength(0), input.GetLength(1)];

            for (int i = 0; i < input.GetLength(0); i++)
                for (int j = 0; j < input.GetLength(1); j++)
                    returnValue[i, j] = Math.Sin(input[i, j]);

            return returnValue;
        }

        public static double MaxDiagonal(double[,] input)
        {
            double max = double.MinValue;

            for (int i = 0; i < input.GetLength(0); i++)
                if (input[i,i]>max)
                    max =input[i,i];

            return max;
        }
    }
}