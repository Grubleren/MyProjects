using System;
using System.Drawing;
using System.Windows.Forms;

namespace Spline
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
            double[] x = { 0, 1, 2.2, 3, 4.4, 5 };
            double[] y = { 1, 3, 10, 7, 4, 0 };
            int N = x.Length;
            double factor = 10;
            double[] t = new double[(int)(factor * x[N - 1])];
            int M = t.Length;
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
            double[] ss = new double[M];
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
            {
                int i = 0;
                double xx = x[1];
                for (int j = 0; j < M; j++)
                {
                    if (t[j] > xx)
                    {
                        i++;
                        xx = x[i + 1];
                    }
                    ht1 = t[j] - x[i];
                    ht2 = t[j] - x[i + 1];
                    prod = ht1 * ht2;
                    ss2[j] = s2[i] + ht1 * s3[i];
                    delsqs = (s2[i] + s2[i + 1] + ss2[j]) / 6;
                    ss[j] = y[i] + ht1 * dely[i] + prod * delsqs;
                    ss1[j] = dely[i] + (ht1 + ht2) * delsqs + prod * s3[i] / 6;
                }
            }

            Graphics graphics = textBox1.CreateGraphics();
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
        int X(double x)
        {
            return (int)(x * 100);
        }
        int Y(double y)
        {
            return (int)(textBox1.Height - y * 10);
        }

    }
}

