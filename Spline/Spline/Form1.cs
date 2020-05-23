using System;
using System.Drawing;
using System.Windows.Forms;
using JH.Applications;

namespace Spline
{
    public partial class Form1 : Form
    {
        int N;
        int M;
        double[] ss;
        double[] x;
        double[] y;
        double[] t;
        double[] result;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            x = new double[] { 0, 1, 2.2, 3, 4.4, 5 };
            y = new double[] { 1, 3, 10, 7, 4, 0 };
            N = x.Length;
            double factor = 10;
            t = new double[(int)(factor * x[N - 1])];
            M = t.Length;
            for (int i = 0; i < M; i++)
                t[i] = i / factor;


            int N1 = N - 1;
            double[] h = new double[N1];
            double[] h2 = new double[N1];
            double[] b = new double[N1];
            double[] dely = new double[N1];
            double[] delsqy = new double[N1];
            double[] s2 = new double[N];
            double[] s3 = new double[N1];
            ss = new double[M];
            double[] ss1 = new double[M];
            double[] ss2 = new double[M];
            double[] c = new double[N1];
            double w;
            double eta;
            double eppsln = 0.001;
            double ht1;
            double ht2;
            double prod;
            double delsqs;

//            DirectSolution();
            //DirectSolution2();
            //         return;
            for (int i = 0; i < N1; i++)
            {
                h[i] = x[i + 1] - x[i];
                dely[i] = (y[i + 1] - y[i]) / h[i];
            }
            for (int i = 1; i < N1; i++)
            {
                h2[i] = h[i - 1] + h[i];
                b[i] = 0.5 * h[i - 1] / h2[i];
                delsqy[i] = (dely[i] - dely[i - 1]) / h2[i];
                s2[i] = 2 * delsqy[i];
                c[i] = 3 * delsqy[i];
            }
            s2[0] = 0;
            s2[N - 1] = 0;
            double omega = 4 * (2 - Math.Sqrt(3));
            do
            {
                eta = 0;
                for (int i = 1; i < N1; i++)
                {
                    w = (c[i] - b[i] * s2[i - 1] - (0.5 - b[i]) * s2[i + 1] - s2[i]) * omega;
                    if (Math.Abs(w) > eta)
                        eta = Math.Abs(w);
                    s2[i] += w;
                }
            }
            while (eta >= eppsln);

            for (int i = 0; i < N1; i++)
                s3[i] = (s2[i + 1] - s2[i]) / h[i];

            int ii = 0;
            double xx = x[1];
            for (int j = 0; j < M; j++)
            {
                if (t[j] > xx)
                {
                    ii++;
                    xx = x[ii + 1];
                }
                ht1 = t[j] - x[ii];
                ht2 = t[j] - x[ii + 1];
                prod = ht1 * ht2;
                ss2[j] = s2[ii] + ht1 * s3[ii];
                delsqs = (s2[ii] + s2[ii + 1] + ss2[j]) / 6;
                ss[j] = y[ii] + ht1 * dely[ii] + prod * delsqs;
                ss1[j] = dely[ii] + (ht1 + ht2) * delsqs + prod * s3[ii] / 6;
            }


            Invalidate();
        }

        private void DirectSolution2()
        {
            int N1 = N - 1;
            int dim = N1 - 1;
            double[,] matrix = new double[dim, dim];
            double[] vector = new double[dim];

            int row = 1;
            for (int i = 1; i < dim - 1; i++)
            {
                matrix[row, row - 1] = x[row + 1] - x[row];
                matrix[row, row] = 2 * (x[row + 2] - x[row]);
                matrix[row, row + 1] = x[row + 2] - x[row + 1];
                vector[row] = 6 * ((y[row + 2] - y[row + 1]) / (x[row + 2] - x[row + 1]) - (y[row + 1] - y[row]) / (x[row + 1] - x[row]));
                row++;
            }
            matrix[0, 0] = 2 * (x[2] - x[0]);
            matrix[0, 1] = x[2] - x[1];
            vector[0] = 6 * ((y[2] - y[1]) / (x[2] - x[1]) - (y[1] - y[0]) / (x[1] - x[0]));

            matrix[dim - 1, dim - 2] = x[N1 - 1] - x[N1 - 2];
            matrix[dim - 1, dim - 1] = 2 * (x[N1] - x[N1 - 2]);
            vector[dim - 1] = 6 * ((y[N1] - y[N1 - 1]) / (x[N1] - x[N1 - 1]) - (y[N1 - 1] - y[N1 - 2]) / (x[N1 - 1] - x[N1 - 2]));


            SolveNbyN solve = new SolveNbyN();
            solve.Solve(matrix, vector, out result);
            double[] s2 = new double[N];
            for (int i = 1; i < N1; i++)
                s2[i] = result[i - 1];
            for (int i = 0; i < N1; i++)
                for (int j = 0; j < 10; j++)
                {
                    double h =x[i + 1] - x[i];
                    double t1 = x[i] + j / 10.0 * h;
                    double t2 = t1 - x[i];
                    double t3 = t1 - x[i+1];
                    double s2x = s2[i] + t2 * (s2[i + 1] - s2[i]) / h;
                    ss[10 * i + j] = y[i] + t2 * (y[i + 1] - y[i]) / h + t2 * t3 * 1.0 / 6 * (s2[i] + s2x + s2[i + 1]);
                }
        }

        private void DirectSolution()
        {
            int N1 = N - 1;
            int dim = 4 * N1;
            double[,] matrix = new double[dim, dim];
            double[] vector = new double[dim];

            int row = 0;

            for (int i = 0; i < N1; i++)
            {
                matrix[row, 4 * i] = x[i] * x[i] * x[i];
                matrix[row, 4 * i + 1] = x[i] * x[i];
                matrix[row, 4 * i + 2] = x[i];
                matrix[row, 4 * i + 3] = 1;
                vector[row] = y[i];
                row++;
            }
            for (int i = 0; i < N1; i++)
            {
                matrix[row, 4 * i] = x[i + 1] * x[i + 1] * x[i + 1];
                matrix[row, 4 * i + 1] = x[i + 1] * x[i + 1];
                matrix[row, 4 * i + 2] = x[i + 1];
                matrix[row, 4 * i + 3] = 1;
                vector[row] = y[i + 1];
                row++;
            }
            for (int i = 1; i < N1; i++)
            {
                matrix[row, 4 * i - 4] = 3 * x[i] * x[i];
                matrix[row, 4 * i - 3] = 2 * x[i];
                matrix[row, 4 * i - 2] = 1;
                matrix[row, 4 * i] = -3 * x[i] * x[i];
                matrix[row, 4 * i + 1] = -2 * x[i];
                matrix[row, 4 * i + 2] = -1;
                row++;
            }
            for (int i = 1; i < N1; i++)
            {
                matrix[row, 4 * i - 4] = 6 * x[i];
                matrix[row, 4 * i - 3] = 2;
                matrix[row, 4 * i] = -6 * x[i];
                matrix[row, 4 * i + 1] = -2;
                row++;
            }

            matrix[row, 0] = 6 * x[0];
            matrix[row, 1] = 2;
            row++;
            matrix[row, 4 * (N1 - 1)] = 6 * x[N1];
            matrix[row, 4 * (N1 - 1) + 1] = 2;
            row++;


            SolveNbyN solve = new SolveNbyN();
            solve.Solve(matrix, vector, out result);

            for (int i = 0; i < N1; i++)
                for (int j = 0; j < 10; j++)
                {
                    t[10 * i + j] = x[i] + j / 10.0 * (x[i + 1] - x[i]);
                    ss[10 * i + j] = result[4 * i] * t[10 * i + j] * t[10 * i + j] * t[10 * i + j] + result[4 * i + 1] * t[10 * i + j] * t[10 * i + j] + result[4 * i + 2] * t[10 * i + j] + result[4 * i + 3];
                }
        }

        int X(double x)
        {
            return (int)(x * 100);
        }
        int Y(double y)
        {
            return (int)(Height / 2 - y * 10);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (x == null)
                return;

            Graphics graphics = e.Graphics;

            Point point1 = new Point(X(x[0]), Y(y[0]));
            for (int i = 1; i < N; i++)
            {
                Point point2 = new Point(X(x[i]), Y(y[i]));
                graphics.DrawLine(new Pen(Brushes.Red), point1, point2);
                point1 = point2;
            }
            point1 = new Point(X(t[0]), Y(ss[0]));
            for (int i = 1; i < M; i++)
            {
                Point point2 = new Point(X(t[i]), Y(ss[i]));
                graphics.DrawLine(new Pen(Brushes.Blue), point1, point2);
                point1 = point2;
            }

        }
    }
}

