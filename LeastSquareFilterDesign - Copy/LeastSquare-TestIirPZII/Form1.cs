using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using JH.Applications;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;


namespace JH.Applications
{
    public partial class FormIirPZII : Form
    {
        double[,] J;
        double[,] matrix;
        double[] vector;
        double[] f;
        double[] x;
        double[] xnew;
        double[] hlm;
        Complex[] Hnew;
        double ny = 2;
        double my;
        double tau = 1;
        double eps1 = 0;
        double eps2 = 0;
        double rho;
        bool found;
        int k;
        SolveNbyN solve;
        PolynomialRootFinder poly;

        int N;
        double[] om;
        Complex[] Exp;
        Complex[] D;
        double[] W;
        Complex[] H;
        Complex[] A;
        double fs;
        double f1;
        double f3;
        double om1;
        double om3;

        AxgcxCtrl gcx;
        BKData[] data;

        public FormIirPZII()
        {
            InitializeComponent();

            N = 10000;
            fs = 51200;

            gcx = axgcxCtrl1;
            SetupGCX();


            poly = new PolynomialRootFinder();
            solve = new SolveNbyN();
        }

        void FormIirPZII_Load(object sender, EventArgs e)
        {

            Thread thread1 = new Thread(new ThreadStart(Pink));
            thread1.Start();
        }

        void Pink()
        {
            f1 = 10000;
            f3 = 15600;
            om1 = 2 * Math.PI * f1 / fs;
            om3 = 2 * Math.PI * f3 / fs;

            om = CalcOmega();
            Exp = CalcExponential(om);
            D = Desired(om);
            W = Weighting(om, D);

            int numeratorOrder = 8;
            int denominatorOrder = 8;

            x = new double[numeratorOrder + 1 + denominatorOrder];
            Complex[] z = new Complex[numeratorOrder];
            Complex[] p = new Complex[denominatorOrder];

            z[0] = new Complex(-1, 0);
            z[1] = new Complex(-1, 0);
            z[2] = new Complex(-0.8, 0.6);
            z[3] = new Complex(-0.8, -0.6);
            z[4] = new Complex(-0.4, 0.91);
            z[5] = new Complex(-0.4, -0.91);
            z[6] = new Complex(0, 1);
            z[7] = new Complex(0, -1);
            p[0] = new Complex(0.34, 0.9);
            p[1] = new Complex(0.34, -0.9);
            p[2] = new Complex(0.28, 0.8);
            p[3] = new Complex(0.28, -0.8);
            double[] b = poly.BuildPolynomial(z);
            b = Vector.Scale(b, 1);
            double[] a = poly.BuildPolynomial(p);
            x = new double[numeratorOrder + 1 + denominatorOrder];
            x[0] = 0.01;
            
            x[1] = 2;
            x[2] = 1;
            x[3] = 1.6;
            x[4] = 1;
            x[5] = 1.1914;
            x[6] = 1;
            x[7] = 0.6738;
            x[8] = 1;

            x[numeratorOrder + 1] = -0.68;
            x[numeratorOrder + 2] = 0.9256;
            x[numeratorOrder + 3] = -0.56;
            x[numeratorOrder + 4] = 0.7184;

            H = CalcH(om, x, numeratorOrder);

            DisplayResult(x, numeratorOrder);
            Console.WriteLine("Error:  {0}", ErrordB(H, D));
            Thread.Sleep(2000);

            f = CalcFunction(W, D, H);
            J = CalcJacobi(x, numeratorOrder, Exp, W, D, H);
            matrix = Matrix.MulMM(Matrix.Transpose(J), J);
            vector = Matrix.MulMC(Matrix.Transpose(J), f);
            found = Math.Abs(Vector.Max(vector)) < eps1;
            my = tau * Matrix.MaxDiagonal(matrix);
            while (!found && k < 10000)
            {
                k++;
                double[] vec = Vector.Scale(vector, -1);
                solve.Solve( Matrix.Add(matrix, Matrix.Scale(Matrix.Unit(x.Length), my)), vec, out hlm);
                if (Math.Sqrt(Vector.SumSqr(hlm) / (hlm.Length)) <= eps2 * (Math.Sqrt(Vector.SumSqr(x)) / x.Length) + eps2)
                {
                    found = false;
                }
                else
                {
                    xnew = Vector.Summa(x, hlm);
                    foreach (double xn in xnew)
                        Console.WriteLine(xn);
                    Hnew = CalcH(om, xnew, numeratorOrder);
                    rho = (F(W, D, H) - F(W, D, Hnew)) / L(my, hlm, vector);
                    if (rho > 0)
                    {
                        x = xnew;
                        H = Hnew;
                        f = CalcFunction(W, D, Hnew);
                        J = CalcJacobi(xnew, numeratorOrder, Exp, W, D, Hnew);
                        matrix = Matrix.MulMM(Matrix.Transpose(J), J);
                        vector = Matrix.MulMC(Matrix.Transpose(J), f);
                        //found = Math.Abs(Vector.Max(vector)) <= eps1;
                        my *= Math.Max(0.33333, 1 - Math.Pow(2 * rho - 1, 3));
                        ny = 2;
                    }
                    else
                    {
                        my *= ny;
                        ny *= 2;
                    }
                }
                DisplayResult(xnew, numeratorOrder);
                Console.WriteLine("Error:  {0}", ErrordB(Hnew, D));
                Thread.Sleep(000);
            }

            Console.WriteLine("Finito");

        }

        double L(double my, double[] hlm, double[] vector)
        {
            double[] x = Vector.Scale(hlm, my);
            x = Vector.Summa(x, Vector.Scale(vector, -1));
            double l = Vector.Dot(hlm, x);

            return 0.5 * l;

        }

        double F(double[] W, Complex[] D, Complex[] H)
        {
            double[] f;

            f = CalcFunction(W, D, H);

            return Vector.Sum(Vector.Sqr(f));
        }

        double[] CalcFunction(double[] W, Complex[] D, Complex[] H)
        {
            double[] x = Vector.Mul(W, Vector.Summa(Vector.AbsSqr(H), Vector.ChangeSign(Vector.AbsSqr(D))));

            return x;
        }

        double[,] CalcJacobi(double [] x, int numeratorOrder, Complex[] Exp, double[] W, Complex[] D, Complex[] H)
        {

            Complex[,] f = new Complex[D.Length, x.Length];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < x.Length; k++)
                {
                    if (k == 0)
                        f[j, k] = H[j] / x[0];
                    else if (k <= numeratorOrder)
                    {
                        if ((k & 1) == 1)
                            f[j, k] = H[j] / (Complex.Conjugate(Exp[j]) * Complex.Conjugate(Exp[j]) + x[k] * Complex.Conjugate(Exp[j]) + x[k + 1]) * Complex.Conjugate(Exp[j]);
                        else
                            f[j, k] = H[j] / (Complex.Conjugate(Exp[j]) * Complex.Conjugate(Exp[j]) + x[k-1] * Complex.Conjugate(Exp[j]) + x[k ]);
                    }
                    else
                    {
                        if ((k & 1) == 1)
                            f[j, k] = -H[j] / (Complex.Conjugate(Exp[j]) * Complex.Conjugate(Exp[j]) + x[k] * Complex.Conjugate(Exp[j]) + x[k + 1]) * Complex.Conjugate(Exp[j]);
                        else
                            f[j, k] = -H[j] / (Complex.Conjugate(Exp[j]) * Complex.Conjugate(Exp[j]) + x[k-1] * Complex.Conjugate(Exp[j]) + x[k ]);
                    }
                }
            }

            double[,] t = Matrix.Scale(Matrix.Real(Matrix.MulCM(Vector.Mul(W, Vector.Conjugate(H)), f)), 2);

            return t;
        }

        Complex[] CalcH(double[] om, double[] x, int numeratorOrder)
        {
            Complex[] B;
            Complex[] H;

            double[] b = new double[numeratorOrder];
            double[] a = new double[x.Length-numeratorOrder-1];

            for (int i = 0; i < b.Length; i++)
                b[i] = x[i+1];
            for (int i = 0; i < a.Length; i++)
                a[i] = x[i + numeratorOrder+1];


            B = PairResponse(om, b);
            A = PairResponse(om, a);
            H = Vector.Scale(Vector.Div(B, A),x[0]);

            return H;

        }

        Complex[] CalcExponential(double[] om)
        {
            Complex[] Exp = new Complex[om.Length];

            for (int i = 0; i < om.Length; i++)
                Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));

            return Exp;
        }

        Complex[] Desired(double[] om)
        {
            Complex[] D = new Complex[om.Length];

            for (int i = 0; i < D.Length; i++)
            {
                if (om[i] < om1)
                    D[i] = new Complex(1, 0);
                else
                    D[i] = new Complex(0, 0);
            }
            return D;
        }

        double[] Weighting(double[] om, Complex[] D)
        {
            // Using sqrt(Weighting) since J = W*df/da 
            double[] W = new double[om.Length];
            for (int i = 0; i < W.Length; i++)
                if (om[i] < om1)
                    W[i] = 1;
                else
                    W[i] = 100;

            return W;
        }

        double[] CalcOmega()
        {
            double[] om = new double[N];

            for (int i = 0; i < N; i++)
            {
                if (i < N / 2)
                    om[i] = (double)i / (N / 2) * om1;
                else
                    om[i] = (double)(i - N / 2) / (N / 2) * (Math.PI - om3) + om3;
            }

            return om;
        }

        void SetupGCX()
        {
            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";
            data = new BKData[2];
            gcx.detachAllData();
            for (int i = 0; i < 2; i++)
            {
                data[i] = new BKData();
                data[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Window");

                data[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Window");
                data[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Window");


                data[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);

                data[i].set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);


                data[i].Initialize(N, 1, NumericFormat.NumericFormatSingle);

                data[i].XAxis.InitializeAsLinear(N, 0, fs / 2.0 / N, "");


                data[i].set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                data[i].set_AttributeValue(function, functionAttributeGroup, "power", true);
                data[i].set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                data[i].set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
                data[i].set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);
                data[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "spectralUnit", "PWR");

                data[i].set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);
                data[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "Jeppe", "Programmer");

                gcx.attachData(data[i]);
            }

            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisdB;
            range.max = 200;
            range.range = 200;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

        double ErrordB(Complex[] h, Complex[] D)
        {
            double max = 0;
            double diff = 0;
            for (int j = 0; j < h.Length; j++)
            {
                diff = Math.Abs(10 * Math.Log10(Complex.AbsSqr(h[j]) / Complex.AbsSqr(D[j])));
                if (double.IsNaN(diff) || double.IsInfinity(diff))
                    diff = 0;

                if (diff > max)
                {
                    max = diff;
                }
            }
            return max;
        }

        Complex[] FirResponse(double[] om, double[] c)
        {
            Complex[] result = new Complex[om.Length];

            for (int j = 0; j < om.Length; j++)
            {
                result[j] = new Complex(0, 0);
                for (int k = 0; k < c.Length; k++)
                    result[j] += c[k] * new Complex(Math.Cos(om[j] * k), Math.Sin(-om[j] * k));
            }

            return result;
        }

        Complex[] PairResponse(double[] om, double[] c)
        {
            Complex[] result = new Complex[om.Length];

            for (int j = 0; j < om.Length; j++)
            {
                result[j] = new Complex(1, 0);
                for (int k = 0; k < c.Length / 2; k++)
                    result[j] *= 1 + c[2 * k] * new Complex(Math.Cos(om[j]), Math.Sin(-om[j])) + c[2 * k + 1] * new Complex(Math.Cos(om[j]*2), Math.Sin(-om[j]*2));
            }

            return result;
        }

        void DisplayResult(double[] x, int numeratorOrder)
        {
            double[] om = new double[N];
            Complex[] d = new Complex[N];
            Complex[] h = new Complex[N];
            float[] P = new float[N];
            float[] R = new float[N];

            for (int i = 0; i < N; i++)
            {
                om[i] = (double)i / N * Math.PI;

            }
            d = Desired(om);

            h = CalcH(om,x,numeratorOrder);

            for (int j = 0; j < N; j++)
            {
                P[j] = (float)(Complex.AbsSqr(h[j]) / Complex.AbsSqr(d[j]));
                R[j] = (float)Complex.AbsSqr(h[j]);
            }

            data[0].SetVector(DataDirectionType.DataDirectionZ, 1, P);
            data[1].SetVector(DataDirectionType.DataDirectionZ, 1, R);

        }

    }
}