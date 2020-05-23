using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using GCXLib;
using BKDATALIBLib;
using AxGCXLib;
using System.IO;

namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {
        double[] x ;
        double[] y ;
        double[] t;
        double[] ss;

        int R;
        int N1;
        double df;
        int fs;
        double[] imp;
        AxgcxCtrl gcx;
        BKData data;
        string type;
        int L;

        public Form1()
        {
            InitializeComponent();
            N1 = 8192;
            R = 10;
            df = (double)R / 2 / N1;

            gcx = axgcxCtrl1;
            SetupGCX();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Spline));
            thread.Name = "Interpolation";
            thread.Start();

            thread.Join();

            gcx.Visible = false;

            return;

            pictureBox1.Visible = false;

            StreamWriter writer = new StreamWriter("c:/users/jhee/documents/mypapers/" + type + "imp" + L.ToString() + ".txt");
            try
            {
                for (int i = 0; i <= 2 * L * R; i++)
                {
                    writer.WriteLine("{0} {1}", i * 1.0 / R - L, imp[i]);
                }
            }
            catch { }
            finally
            {
                writer.Close();
            }
            thread = new Thread(new ThreadStart(Go));
            thread.Name = "Go";
            thread.Start();

        }

        void Remez()
        {
            type = "Remez";
            L = 17;
            int N = 170;
            imp = new double[N + 1];

            StreamReader reader = new StreamReader(@"C:\Users\JHee\MyProjects\RemezGUI\RemezGUI\bin\Release/c.txt");

            for (int i = 0; i < N; i++)
            {
                imp[i] = 10 * double.Parse(reader.ReadLine());
            }
        }

        void Uwe()
        {
            type = "Uwe Hermann";
            L = 20;
            int N = 2 * L * R;
            double omc = 0.4 * 2 * Math.PI;
            double[,] matrix = new double[2 * L, 2 * L];
            double[] vector = new double[2 * L];
            double[,] matrix1 = new double[2 * L, 2 * L];
            double[] vector1 = new double[2 * L];
            double[] result;
            imp = new double[N + 1];
            int count = 0;
            SolveNbyN solve = new SolveNbyN();
            for (int i = 0; i < R; i++)
            {
                double t = 1.0 / R * i;
                for (int m = -L + 1; m <= L; m++)
                {
                    for (int k = -L + 1; k <= L; k++)
                    {
                        matrix[k + L - 1, m + L - 1] = omc * Sinx_x(omc * (m - k));
                        vector[k + L - 1] = omc * Sinx_x(omc * (t - k));

                        matrix1[k + L - 1, m + L - 1] = omc * Sinx_x(omc * (m - k));
                        vector1[k + L - 1] = omc * Sinx_x(omc * (t - k));

                    }
                    count++;
                }
                solve.Solve(matrix, vector, out result);

                int n = 1000;
                int D = 1000;
                double err = 0;
                double max = double.MinValue;
                for (int j = 0; j <= D; j++)
                {
                    double om = omc * (j - D / 2) / (D / 2);
                    Complex exp = new Complex(Math.Cos(om * (n + t)), Math.Sin(om * (n + t)));

                    Complex sum = new Complex(0, 0);

                    for (int m = -L + 1; m <= L; m++)
                    {
                        sum += result[m + L - 1] * new Complex(Math.Cos(om * (n + m)), Math.Sin(om * (n + m)));
                    }
                    double e = Complex.AbsSqr(exp - sum);
                    err += e;
                    if (e > max)
                        max = e;

                }

                err = Math.Sqrt(err / D);
                for (int m = -L + 1; m <= L; m++)
                {
                    imp[(L - m) * R + i] = result[m + L - 1];
                }
            }

        }

        double Sinx_x(double x)
        {
            if (Math.Abs(x) < 0.000001)
                return 1 - 1.0 / 6 * x * x;

            return Math.Sin(x) / x;
        }
        private void levin(double[] A, double[] B, double[] x)
        {
            // function x = levin(a ,b)
            // solves system of complex linear equations toeplitz (a)*x = b
            // using Levinson's algorithm
            // a ... first row of positive definite Hermitian Toeplitz matrix
            // b ... right hand side vector

            int N = A.Length;
            double[] t = new double[N];
            t[0] = 1;
            double alpha = A[0];
            x[0] = (B[0] / A[0]);
            double[] temp = new double[N];

            for (int i = 1; i < N; i++)
            {
                double c = 0;
                for (int j = 0; j < i; j++)
                    c += -A[i - j] * t[j] / alpha;

                t[i] = 0;
                for (int j = 0; j < i + 1; j++)
                    temp[j] = t[j] + c * t[i - j];
                for (int j = 0; j < i + 1; j++)
                    t[j] = temp[j];

                alpha = alpha * (1 - c * c);

                c = B[i] / alpha;
                for (int j = 0; j < i; j++)
                    c += -A[i - j] * x[j] / alpha;

                x[i] = 0;
                for (int j = 0; j < i + 1; j++)
                    temp[j] = x[j] + c * t[i - j];
                for (int j = 0; j < i + 1; j++)
                    x[j] = temp[j];

            }
        }



        void Lagrange()
        {
            type = "Lagrange";
            L = 50;
            int N = 2 * L * R;
            imp = new double[N + 1];

            double[] prod = new double[2 * L];
            for (int m = L; m >= -L + 1; m--)
            {
                prod[m + L - 1] = 1;
                for (int l = -L + 1; l <= L; l++)
                    if (l != m)
                    {
                        prod[m + L - 1] *= (m - l);
                    }
                prod[m + L - 1] = 1.0 / prod[m + L - 1];
            }

            for (int i = 1; i < R; i++)
            {
                double t = 1.0 / R * i;
                double p = 1;
                for (int l = -L + 1; l <= L; l++)
                    p *= (t - l);
                for (int m = L; m >= -L + 1; m--)
                {
                    imp[R * (L - m) + i] = prod[m + L - 1] * p / (t - m);
                }
            }
            for (int m = L; m >= -L + 1; m--)
                if (m == 0)
                    imp[R * L] = 1;
                else
                    imp[R * (L - m)] = 0;
        }

        void Spline()
        {
            x = new double[] { 0, 1, 2.2, 3, 4.4, 5 };
            y = new double[] { 1, 3, 10, 7, 4, 0 };
            int N = x.Length;
            int N1 = N - 1;
            t = new double[N1*10+1];


            double[] c = new double[N1];
            double[] b = new double[N1];
            double[] s2 = new double[N];

            double h_1 = x[1] - x[0];
            double dely_1 = (y[1] - y[0]) / h_1;

            for (int i = 1; i < N1; i++)
            {
                double h = x[i + 1] - x[i];
                double dely = (y[i + 1] - y[i]) / h;
                double h2 = h_1 + h;
                double delsqy = (dely - dely_1) / h2;
                c[i] = 3 * delsqy;
                b[i] = 0.5 * h_1 / h2;
                s2[i] = 2 * delsqy;

                h_1 = h;
                dely_1 = dely;
            }

            s2[0] = 0;
            s2[N - 1] = 0;
            double omega = 4 * (2 - Math.Sqrt(3));
            double eta;
            do
            {
                eta = 0;
                for (int i = 1; i < N1; i++)
                {
                    double w = (c[i] - b[i] * s2[i - 1] - (0.5 - b[i]) * s2[i + 1] - s2[i]) * omega;
                    if (Math.Abs(w) > eta)
                        eta = Math.Abs(w);
                    s2[i] += w;
                }
            }
            while (eta >= 0.001);


            ss = new double[t.Length];

            for (int i = 0; i < N1; i++)
                for (int j = 0; j < 10; j++)
                {
                    double h = x[i + 1] - x[i];
                    double t1 = x[i] + j / 10.0 * h;
                    t[10 * i + j] = t1;
                    double t2 = t1 - x[i];
                    double t3 = t1 - x[i + 1];
                    double s2x = s2[i] + t2 * (s2[i + 1] - s2[i]) / h;
                    ss[10 * i + j] = y[i] + t2 * (y[i + 1] - y[i]) / h + t2 * t3 * 1.0 / 6 * (s2[i] + s2x + s2[i + 1]);
                }
            t[t.Length - 1] = x[N1];
            ss[t.Length - 1] = y[N1];
            pictureBox1.Invalidate();
        }

        int X(double x)
        {
            return (int)(x * 100);
        }
        int Y(double y)
        {
            return (int)(pictureBox1.Height / 2 - y * 10);
        }

        protected void OnPaint(object sender, PaintEventArgs e)
        {
            if (ss == null)
                return;

            Graphics graphics = e.Graphics;
            int N = x.Length;
            Point point1 = new Point(X(x[0]), Y(y[0]));
            for (int i = 1; i < N; i++)
            {
                Point point2 = new Point(X(x[i]), Y(y[i]));
                graphics.DrawLine(new Pen(Brushes.Red), point1, point2);
                point1 = point2;
            }
            point1 = new Point(X(t[0]), Y(ss[0]));
            for (int i = 1; i < t.Length; i++)
            {
                Point point2 = new Point(X(t[i]), Y(ss[i]));
                graphics.DrawLine(new Pen(Brushes.Blue), point1, point2);
                point1 = point2;
            }


        }

        void Go()
        {
            double fs = 48000;
            double f = 22000;
            int M = 14;
            int N = 1 << M;
            Complex[] signal = new Complex[N];
            float[] power = new float[N / 2];
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            for (int j = 0; j < imp.Length; j++)
            {
                signal[j] = new Complex(imp[j], 0);
            }

            fft.FftForward(signal);
            for (int j = 0; j < N / 2; j++)
            {
                power[j] = (float)(Math.Sqrt(1.0 / R / R * Complex.AbsSqr(signal[j])));
            }
            data.set_AttributeValue("Buffers", "BKbuffersAttributeGroup", "title", type + " L = " + L.ToString());
            data.SetVector(DataDirectionType.DataDirectionZ, 1, power);
        }
        void SetupGCX()
        {
            const string buffers = "Buffers";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";
            data = new BKData();
            gcx.detachAllData();
            gcx.ClientSize = new Size(400, 285);
            for (int i = 0; i < 1; i++)
            {
                data = new BKData();
                data.set_AttributeValue(buffers, buffersAttributeGroup, "title", "Lagrange L = 20");
                data.set_AttributeValue(function, functionAttributeGroup, "slice", false);
                data.Initialize(N1, 1, NumericFormat.NumericFormatSingle);
                data.XAxis.InitializeAsLinear(N1, 0, df, "Hz");

                data.set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                data.set_AttributeValue(function, functionAttributeGroup, "power", false);
                data.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                data.set_AttributeValue(function, functionAttributeGroup, "unit", "V/V");
                data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1.0);


                gcx.attachData(data);
            }

            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisdB;
            range.max = 5;
            range.range = 80;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }
    }
}


