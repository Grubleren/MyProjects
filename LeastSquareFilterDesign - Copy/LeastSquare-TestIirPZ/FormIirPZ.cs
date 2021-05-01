using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using JH.Applications;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
using System.IO;

namespace JH.Applications
{
    public partial class FormIirPZ : Form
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

        int N;
        Complex[] D;
        double[] W;
        double fs;
        double f1;
        double f2;
        double f3;
        double om1;
        double om2;
        double om3;

        AxgcxCtrl gcx;
        BKData[] data;

        public FormIirPZ()
        {
            InitializeComponent();

            N = 10000;
            fs = 44100;

            gcx = axgcxCtrl1;
            SetupGCX();


            solve = new SolveNbyN();
        }

        void FormIirPZ_Load(object sender, EventArgs e)
        {

            Thread thread1 = new Thread(new ThreadStart(SLPF));
            thread1.Start();
        }

        void SLPF()
        {
            f1 = 7;
            f2 = 50;
            f3 = 22050;
            om1 = 2 * Math.PI * f1 / fs;
            om2 = 2 * Math.PI * f2 / fs;
            om3 = 2 * Math.PI * f3 / fs;

            double[] om = CalcOmega();
            Complex[] Exp = CalcExponential(om);
            D = Desired(om);
            W = Weighting(om, D);

            int numeratorOrder = 2;

            x = new double[numeratorOrder * 4+1];
            x[0] = 0.99997490708391579;
            x[1] = 0.99985375662662934;

            x[2] = 0.99958548071698106;
            x[3] = 0.99898052835851958;

            x[4] = 0.0070841515027533289;
            x[5] = 0.017101618625639588;

            x[6] = 0.0010135234314236543;
            x[7] = 0.000428036633484135;

            x[8] = 0.000099;

             Complex[] H=CalcH(Exp, x);
            DisplayResult(x);
            Console.WriteLine("Error:  {0}", ErrordB(H, D));
            Thread.Sleep(10000);

            f = CalcFunction(W, D, H);
            J = CalcJacobi(x, Exp, W, D, H);
            matrix = Matrix.MulMM(Matrix.Transpose(J), J);
            vector = Matrix.MulMC(Matrix.Transpose(J), f);
            found = Math.Abs(Vector.Max(vector)) < eps1;
            my = tau * Matrix.MaxDiagonal(matrix);
            while (!found && k < 10000)
            {
                k++;
                double[] vec = Vector.Scale(vector, -1);
                solve.Solve(Matrix.Add(matrix, Matrix.Scale(Matrix.Unit(x.Length), my)), vec, out hlm);
                if (Math.Sqrt(Vector.SumSqr(hlm) / (hlm.Length)) <= eps2 * (Math.Sqrt(Vector.SumSqr(x)) / x.Length) + eps2)
                {
                    found = false;
                }
                else
                {
                    xnew = Vector.Summa(x, hlm);
                    foreach (double xn in xnew)
                        Console.WriteLine(xn);
                    Hnew = CalcH(Exp, xnew);
                    rho = (F(W, D, H) - F(W, D, Hnew)) / L(my, hlm, vector);
                    if (rho > 0)
                    {
                        x = xnew;
                        H = Hnew;
                        f = CalcFunction(W, D, Hnew);
                        J = CalcJacobi(x, Exp, W, D, Hnew);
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
                DisplayResult(xnew);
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

        double[,] CalcJacobi(double[] x, Complex[] Exp, double[] W, Complex[] D, Complex[] H)
        {
            int P = x.Length;
            int N = (P-1) / 4;

            Complex[,] f = new Complex[D.Length, P];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < P; k++)
                {
                    if (k < N)
                        f[j, k] = H[j] * (-Exp[j] * (new Complex(1, 0) - new Complex(x[k], -x[k + 2 * N]) * Exp[j]) + -Exp[j] * (new Complex(1, 0) - new Complex(x[k], x[k + 2 * N]) * Exp[j])) / ((new Complex(1, 0) - new Complex(x[k], x[k + 2 * N]) * Exp[j]) * (new Complex(1, 0) - new Complex(x[k], -x[k + 2 * N]) * Exp[j]));
                    else if (k < 2 * N)
                        f[j, k] = H[j] * -(-Exp[j] * (new Complex(1, 0) - new Complex(x[k], -x[k + 2 * N]) * Exp[j]) + -Exp[j] * (new Complex(1, 0) - new Complex(x[k], x[k + 2 * N]) * Exp[j])) / ((new Complex(1, 0) - new Complex(x[k], x[k + 2 * N]) * Exp[j]) * (new Complex(1, 0) - new Complex(x[k], -x[k + 2 * N]) * Exp[j]));
                    else if (k < 3 * N)
                        f[j, k] = H[j] * new Complex(0,1)*(-Exp[j] * (new Complex(1, 0) - new Complex(x[k-2*N], -x[k]) * Exp[j]) + Exp[j] * (new Complex(1, 0) - new Complex(x[k-2*N], x[k]) * Exp[j])) / ((new Complex(1, 0) - new Complex(x[k-2*N], x[k]) * Exp[j]) * (new Complex(1, 0) - new Complex(x[k-2*N], -x[k]) * Exp[j]));
                    else if (k < 4 * N)
                        f[j, k] = H[j] * -new Complex(0,1)*(-Exp[j] * (new Complex(1, 0) - new Complex(x[k-2*N], -x[k]) * Exp[j]) + Exp[j] * (new Complex(1, 0) - new Complex(x[k-2*N], x[k]) * Exp[j])) / ((new Complex(1, 0) - new Complex(x[k-2*N], x[k]) * Exp[j]) * (new Complex(1, 0) - new Complex(x[k-2*N], -x[k]) * Exp[j]));
                    else
                        f[j, k] = H[j] / x[x.Length - 1];
                }
            }

            double[,] t = Matrix.Scale(Matrix.Real(Matrix.MulCM(Vector.Mul(W, Vector.Conjugate(H)), f)), 2);

            return t;
        }

        Complex[] CalcH(Complex[] Exp, double[] x)
        {
            int N = (x.Length-1) / 4;
            double[] rez = new double[N];
            double[] rep = new double[N];
            double[] imz = new double[N];
            double[] imp = new double[N];

            for (int i = 0; i < N; i++)
            {
                rez[i] = x[i];
                rep[i] = x[i + N];
                imz[i] = x[i + 2 * N];
                imp[i] = x[i + 3 * N];
            }

            Complex[] B = FirResponse(Exp, rez, imz);
            Complex[] A = FirResponse(Exp, rep, imp);
            Complex[] H = Vector.Scale(Vector.Div(B, A), x[x.Length-1]);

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
                if (om[i] < om1)
                    D[i] = new Complex(1,0);
                else
                    D[i] = new Complex(0,0);

            return D;
        }

        double[] Weighting(double[] om, Complex[] D)
        {
            double[] W = new double[om.Length];
            for (int i = 0; i < W.Length; i++)
                if (om[i] < om1)
                    W[i] = 1;
                else
                    W[i] = 10000000;

            return W;
        }

        double[] CalcOmega()
        {
            int n = N/10;

            double[] om = new double[N];

            for (int i = 0; i < N; i++)
            {
                if (i < n)
                    om[i] = (double)i / n * om1;
                else
                    om[i] = om2 * Math.Exp((double)(i-n) / (N - 1-n) * Math.Log(om3 / om2));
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

                data[i].XAxis.InitializeAsLinear(N, 0, 24000.0/ N, "");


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
            range.max = 140;
            range.range = 240;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

        double MaxC(Complex[] data)
        {
            double max = double.MinValue;
            for (int i = 0; i < data.Length; i++)
                if (Complex.AbsSqr(data[i]) > max)
                    max = Complex.AbsSqr(data[i]);

            return Math.Sqrt(max);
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

        Complex[] FirResponse(Complex[] Exp, double[] re, double[] im)
        {
            Complex[] result = new Complex[Exp.Length];

            for (int j = 0; j < Exp.Length; j++)
            {
                result[j] = new Complex(1, 0);
                for (int k = 0; k < re.Length; k++)
                    result[j] *= (new Complex(1, 0) - new Complex(re[k], im[k]) * Exp[j]) * (new Complex(1, 0) - new Complex(re[k], -im[k]) * Exp[j]);
            }

            return result;
        }

        void DisplayResult(double[] x)
        {
            double[] om1 = new double[N];
            for (int i = 0; i < N; i++)
            {
                    om1[i] = (double)i / (N - 1)*om3;
            }

            Complex[] Exp1 = CalcExponential(om1);

            Complex[] D1 = Desired(om1);
            Complex[] H1 = CalcH(Exp1, x);

            float[] P = new float[N];
            float[] R = new float[N];

            for (int j = 0; j < N; j++)
            {
                P[j] = (float)(Complex.AbsSqr(D1[j]));
                R[j] = (float)Complex.AbsSqr(H1[j]);
            }

            data[0].SetVector(DataDirectionType.DataDirectionZ, 1, P);
            data[1].SetVector(DataDirectionType.DataDirectionZ, 1, R);

        }

    }
}