using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using System.Threading;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
using System.Xml;

namespace A_weightingDesign
{
    public partial class Form1 : Form
    {
    class Biquad
    {
        public double a0 =1;
        public double a1;
        public double a2;
        public double b0;
        public double b1;
        public double b2;
    }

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
        int N1;
        double[] om;
        Complex[] Exp;
        Complex[] D;
        double[] W;
        Complex[] H;
        double fs;
        double f1;
        double f2;
        double f3;
        double f4;
        double fl;
        double fu;
        double fd;
        double df;
        double A1000;

        AxgcxCtrl gcx;
        BKData data;

        public Form1()
        {
            InitializeComponent();
            solve = new SolveNbyN();
            gcx = axgcxCtrl1;
            fs = 44100;
            fd = 20000;
            N1 = 20001;
            df = fd / (N1 - 1);
            SetupGCX();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            N = 10000;
            fl = 0.1;
            fu = fs / 2;

            CalculateConstants();
            A1000 = AFrequencyResponse(1000);
            om = CalcOmega();
            Exp = CalcExponential(om);
            D = Desired(om);
            W = Weighting(om, D);

            double[] y = new double[9];
            y[0] = 0.6;
            y[1] = 0.39589;
            y[2] = -0.40676;
            y[3] = 0.9864;
            y[4] = 0.9075;
            y[5] = 0.9972;
            y[6] = 0.9972;
            y[7] = 0.35;
            y[8] = 0.35;

            Complex[] H0 = CalcH0(om, y);

            Console.WriteLine("Error:  {0}", ErrordB(H0, D));

            x = new double[9];
            x[0] = 0.6;
            x[1] = 0.39589;
            x[2] = -0.40676;
            x[3] = 0.9864;
            x[4] = 0.9075;
            x[5] = 1.9944;
            x[6] = 0.994407840;
            x[7] = 0.7;
            x[8] = 0.1225;

            H = CalcH(om, x);

            Console.WriteLine("Error:  {0}", ErrordB(H, D));
            Thread.Sleep(2000);

            f = CalcFunction(D, H);
            J = CalcJacobi(x, Exp, D, H);
            matrix = Matrix.MulMM(Matrix.Transpose(J), Matrix.MulCM(W, J));
            vector = Matrix.MulMC(Matrix.Transpose(J), Vector.Mul(W, f));
            found = Math.Abs(Vector.Max(vector)) < eps1;
            my = tau * Matrix.MaxDiagonal(matrix);
            while (!found == k < 500)
            {
                k++;
                double[] vec = Vector.Scale(vector, -1);
                solve.Solve(Matrix.Add(matrix, Matrix.Scale(Matrix.Unit(x.Length), my)), vec, out hlm);
                if (Math.Sqrt(Vector.SumSqr(hlm) / (hlm.Length)) <= eps2 * (Math.Sqrt(Vector.SumSqr(x)) / x.Length) + eps2)
                {
                    found = true;
                }
                else
                {
                    //double s = Math.Sqrt(Vector.SumSqr(hlm));
                    //hlm = Vector.Scale(hlm, 1/s);
                    xnew = Vector.Summa(x, hlm);
                    foreach (double xn in xnew)
                        Console.WriteLine(xn);
                    Hnew = CalcH(om, xnew);
                    rho = (F(W, D, H) - F(W, D, Hnew)) / L(my, hlm, vector);
                    if (rho > 0)
                    {
                        x = xnew;
                        H = Hnew;
                        f = CalcFunction(D, Hnew);
                        J = CalcJacobi(xnew, Exp, D, Hnew);
                        matrix = Matrix.MulMM(Matrix.Transpose(J), Matrix.MulCM(W,J));
                        vector = Matrix.MulMC(Matrix.Transpose(J), Vector.Mul(W,f));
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
                Console.WriteLine("Error:  {0}", ErrordB(Hnew, D));
                Thread.Sleep(000);
            }

            Console.WriteLine("Finito");

            Biquad[]biquads = new Biquad[3];
            for (int i =0;i<3;i++)
                biquads[i]= new Biquad();



            om = new double[N1];
            for (int i = 0; i < N1; i++)
            {
                om[i] = 2 * Math.PI / fs * fd / (N1 - 1) * i;
            }
            Exp = CalcExponential(om);
            H = CalcH(om, x);
            D = Desired(om);
            float[] P = new float[om.Length];
            P[0] = 1;
            for (int i = 1; i < om.Length; i++)
            {
                P[i] = (float)Math.Sqrt(Complex.AbsSqr(H[i]) / Complex.AbsSqr(D[i]));
            }
            data.SetVector(DataDirectionType.DataDirectionZ, 1, P);
        }
        Complex[] CalcH0(double[] om, double[] x)
        {
            Complex[] H = new Complex[om.Length];

            for (int i = 0; i < om.Length; i++)
            {
                Complex sum = new Complex(x[0], 0);
                for (int j = 1; j <= 2; j++)
                    sum *= (1 - x[j] * Exp[i]);
                for (int j = 3; j < x.Length; j++)
                    sum /= (1 - x[j] * Exp[i]);
                H[i] = sum * ((1 - Exp[i]) * (1 - Exp[i]) * (1 - Exp[i]) * (1 - Exp[i]));
            }

            return H;

        }


        private void CalculateConstants()
        {
            double D = 1 / Math.Sqrt(2);
            double fr = 1000;
            double fl = Math.Pow(10, 1.5);
            double fh = Math.Pow(10, 3.9);
            double fa = Math.Pow(10, 2.45);
            double b = 1 / (1 - D) * (fr * fr + fl * fl * fh * fh / fr / fr - D * (fl * fl + fh * fh));
            double c = fl * fl * fh * fh;
            f1 = Math.Sqrt((-b - Math.Sqrt(b * b - 4 * c)) / 2);
            f4 = Math.Sqrt((-b + Math.Sqrt(b * b - 4 * c)) / 2);
            f2 = (3 - Math.Sqrt(5)) / 2 * fa;
            f3 = (3 + Math.Sqrt(5)) / 2 * fa;
        }

        private double AFrequencyResponse(double f)
        {
            return f4 * f4 * f * f * f * f / ((f * f + f1 * f1) * Math.Sqrt(f * f + f2 * f2) * Math.Sqrt(f * f + f3 * f3) * (f * f + f4 * f4));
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

            f = CalcFunction(D, H);

            for (int i = 0; i < f.Length; i++)
                f[i] *= Math.Sqrt(W[i]);

                return Vector.Sum(Vector.Sqr(f));
        }

        double[] CalcFunction(Complex[] D, Complex[] H)
        {
            double[] x = Vector.Summa(Vector.AbsSqr(H), Vector.ChangeSign(Vector.AbsSqr(D)));

            return x;
        }

        double[,] CalcJacobi(double[] x, Complex[] Exp, Complex[] D, Complex[] H)
        {

            Complex[,] f = new Complex[D.Length, x.Length];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < x.Length; k++)
                {
                    if (k == 0)
                        f[j, k] = H[j] / x[0];
                    else if (k <= 2)
                    {
                        f[j, k] = -H[j] * Exp[j] / (1 - x[k] * Exp[j]);
                    }
                    else if (k <= 4)
                    {
                        f[j, k] = H[j] * Exp[j] / (1 - x[k] * Exp[j]);
                    }
                    else if (k==5||k==7)
                    {
                        f[j, k] = H[j] * Exp[j] / (1 - x[k] * Exp[j]+x[k+1]*Exp[j]*Exp[j]);
                    }
                    else
                    {
                        f[j, k] = -H[j] * Exp[j] * Exp[j] / (1 - x[k-1] * Exp[j] + x[k] * Exp[j] * Exp[j]);
                    }
                }
            }

            double[,] t = Matrix.Scale(Matrix.Real(Matrix.MulCM(Vector.Conjugate(H), f)), 2);

            return t;
        }

        Complex[] CalcH(double[] om, double[] x)
        {
            Complex[] H = new Complex[om.Length];

            for (int i = 0; i < om.Length; i++)
            {
                Complex sum = new Complex(x[0], 0);
                for (int j = 1; j <= 2; j++)
                    sum *= (1 - x[j] * Exp[i]);
                for (int j = 3; j <= 4; j++)
                    sum /= (1 - x[j] * Exp[i]);
                for (int j = 5; j <= 7; j += 2)
                    sum /= (1 - x[j] * Exp[i] + x[j + 1] * Exp[i] * Exp[i]);
                H[i] = sum * ((1 - Exp[i]) * (1 - Exp[i]) * (1 - Exp[i]) * (1 - Exp[i]));
            }

            return H;

        }

        Complex[] CalcHBiquads(double[] om, Biquad[] x)
        {
            Complex[] H = new Complex[om.Length];

            for (int i = 0; i < om.Length; i++)
            {
                Complex f = new Complex(1,0);
                for (int j = 0; j < 3; j++)
                {
                    f *= (x[j].b0 + x[j].b1 * Exp[i] + x[j].b2 * Exp[i] * Exp[i]) / (1 + x[j].a1 * Exp[i] + x[j].a2 * Exp[i] * Exp[i]);
                }
                H[i] = f;
            }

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
                double f = om[i] / (2 * Math.PI) * fs;
                D[i] = new Complex(AFrequencyResponse(f) / A1000, 0);
            }
            return D;
        }

        double[] Weighting(double[] om, Complex[] D)
        {
            // Using sqrt(Weighting) since J = W*df/da 
            double[] W = new double[om.Length];
            for (int i = 0; i < W.Length; i++)
                W[i] = 1 / Math.Pow(Complex.AbsSqr(D[i]),2);

            return W;
        }

        double[] CalcOmega()
        {
            double[] om = new double[N];

            for (int i = 0; i < N; i++)
            {
                om[i] = 2 * Math.PI / fs * fl * Math.Exp(Math.Log(fu / fl) * i / (N - 1));
            }

            return om;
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
                data.set_AttributeValue(buffers, buffersAttributeGroup, "title", "A-Weighting error");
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
            range.max = 0.5;
            range.range = 1;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
      }


    }

}

