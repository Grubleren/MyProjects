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
    public partial class FormIir : Form
    {
        float[] R;
        float[] P;
        double[] om;
        Complex[] D;
        double[] W;
        Complex[] H;
        int N;
        int numeratorOrder;
        int denominatorOrder;
        double fs;
        double f1;
        double f2;
        double f3;
        double f4;
        double om1;
        double om2;
        double om3;
        double om4;
        PolynomialRootFinder poly;
        SolveNbyN solve;
        int numberRoots;
        AxgcxCtrl gcx;
        BKData[] data;
        delegate Complex Desired(double om);
        delegate double Weight(double om, Complex d);
        double[] a;
        double[] b;
        Complex[] z;
        Complex[] p;
        double[] x;
        double scale;
        int lc;
        double delta;
        int k0;
        double errMin = double.MaxValue;
            
        public FormIir()
        {
            InitializeComponent();
            gcx = axgcxCtrl1;
            fs = 48000;
            N = 10000;
            P = new float[N];
            R = new float[N];

            poly = new PolynomialRootFinder();

            SetupGCX();

        }

        void FormIir_Load(object sender, EventArgs e)
        {
            Thread thread1 = new Thread(new ThreadStart(Pink));
            thread1.Start();

            //Thread thread2 = new Thread(new ThreadStart(Go));
            //thread2.Start();
        }

        void Pink()
        {
            f1 = 5;
            f2 = 5;
            f3 = 20000;
            om1 = 2 * Math.PI * f1 / fs;
            om2 = 2 * Math.PI * f2 / fs;
            om3 = 2 * Math.PI * f3 / fs;
            numeratorOrder = 5;
            denominatorOrder = 5;
            a = new double[denominatorOrder + 1];
            b = new double[numeratorOrder + 1];
            z = new Complex[denominatorOrder];
            p = new Complex[numeratorOrder];
            x = new double[numeratorOrder + denominatorOrder + 1];
            z[0] = new Complex(0.998,0);
            z[1] = new Complex(0.988,0);
            z[2] = new Complex(0.93,0);
            z[3] = new Complex(0.64, 0);
            z[4] = new Complex(-0.013, 0);
            p[0] = new Complex(0.999,0);
            p[1] = new Complex(0.995,0);
            p[2] = new Complex(0.97,0);
            p[3] = new Complex(0.83, 0);
            p[4] = new Complex(0.32, 0);
            scale = 1;
            x[0] = scale;
            x[1] = z[0].re;
            x[2] = z[1].re;
            x[3] = z[2].re;
            x[4] = z[3].re;
            x[5] = z[4].re;
            x[6] = p[0].re;
            x[7] = p[1].re;
            x[8] = p[2].re;
            x[9] = p[3].re;
            x[10] = p[4].re;
            lc = 150;
            delta = 0.5;
            Solve();
        }

        void Solve()
        {
            Weight weight = Weighting;
            double[] result;
            om = new double[N];
            Complex[] Exp = new Complex[N];
            D = new Complex[N];
            W = new double[N];
            Complex[] A = new Complex[N];
            Complex[] B = new Complex[N];
            H = new Complex[N];
            for (int i = 0; i < N; i++)
            {
                om[i] = om2 * Math.Exp((double)(i) / (N - 1) * Math.Log(om3 / om2));
                Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
                D[i] = PinkDesired(om[i]);
                W[i] = Weighting(om[i], D[i]);
            }

            b = poly.BuildPolynomial(z);
            a = poly.BuildPolynomial(p);
            B = FirResponse(om, b);
            A = FirResponse(om, a);
            H = Vector.Scale(Vector.Div(B, A), scale);

            DisplayResult();
            Console.WriteLine("Error FIR:  {0}", ErrordB());
            Thread.Sleep(1000);

            for (int k1 = 0; k1 < lc; k1++)
            {
                LeastSquare.Create(LSType.IirPowerApprox).Solve(numeratorOrder + 1 + denominatorOrder, numeratorOrder + 1, Exp, D, W, H, x, out result);
                for (int i = 0; i < numeratorOrder + denominatorOrder + 1; i++)
                    x[i] += delta * result[i];
                scale = x[0];
                for (int i = 0; i < numeratorOrder; i++)
                    z[i] = new Complex(x[i + 1], 0);
                for (int i = 0; i < denominatorOrder; i++)
                    p[i] = new Complex(x[i + numeratorOrder + 1], 0);

                b = poly.BuildPolynomial(z);
                a = poly.BuildPolynomial(p);
                B = FirResponse(om, b);
                A = FirResponse(om, a);
                H = Vector.Scale(Vector.Div(B, A), scale);

                double err = ErrordB();
                Console.WriteLine("Error:  {0}", err);
                if (err < errMin)
                {
                    errMin = err;
                    k0 = k1;
                }
                DisplayResult();
                Thread.Sleep(00);
                //if (err < 0.7)
                //    Thread.Sleep(200000);
            }

        }

        Complex TestDesired(double om)
        {
            Complex Exp = new Complex(Math.Cos(om), Math.Sin(-om));
            Complex D = (1 - 1 * Exp * Exp);
            D = D / ((1 - new Complex(0, 0.99) * Exp) * (1 - new Complex(0, -0.99) * Exp) * (1 - new Complex(0.9, 0) * Exp));
            return D;
        }

        Complex PinkDesired(double om)
        {
            Complex D;
                D = new Complex(1, 0) / Math.Sqrt(om) * Math.Sqrt(om2);
            return D;
        }

        double Weighting(double om, Complex d)
        {
            double w;
                w = 1 / Math.Pow(Complex.AbsSqr(d), 2);

            return w;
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


                data[i].Initialize(R.Length, 1, NumericFormat.NumericFormatSingle);

                data[i].XAxis.InitializeAsLinear(R.Length, 0, fs / 2.0 / R.Length, "");


                data[i].set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                data[i].set_AttributeValue(function, functionAttributeGroup, "power", true);
                data[i].set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                data[i].set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
                data[i].set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);

                data[i].set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);

                gcx.attachData(data[i]);
            }

            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisdB;
            range.max = 121;
            range.range = 2;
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

        double ErrordB()
        {
            double max = 0;
            double diff = 0;
            for (int j = 0; j < N; j++)
            {
                if (om[j] >= om2 && om[j] <= om3)
                {
                    diff = Math.Abs(10 * Math.Log10(Complex.AbsSqr(H[j]) / Complex.AbsSqr(D[j])));
                    if (double.IsNaN(diff) || double.IsInfinity(diff))
                        diff = 0;

                    if (diff > max)
                    {
                        max = diff;
                    }
                }
            }
            return max;
        }

        double Error()
        {
            double diff = 0;
            for (int j = 0; j < N; j++)
                diff += W[j] * Math.Pow(Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j]), 2);
            return diff;
        }

        Complex[] FirResponseA(double[] om, double[] c)
        {
            Complex[] result = new Complex[om.Length];

            for (int j = 0; j < om.Length; j++)
            {
                result[j] = new Complex(0, 0);
                Complex s = new Complex(1, 0);
                for (int k = 0; k < c.Length; k++)
                {
                    result[j] += c[k] * s;
                    s *= new Complex(0, om[j]);
                }
            }

            return result;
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

        void DisplayResult()
        {
            double[] om = new double[N];
            Complex[] d = new Complex[N];
            Complex[] h = new Complex[N];

            for (int i = 0; i < N; i++)
            {
                om[i] = (double)i / N * om3;
                d[i] = PinkDesired(om[i]);

            }

            Complex[] B = FirResponse(om, b);
            Complex[] A = FirResponse(om, a);
            h = Vector.Scale(Vector.Div(B, A), scale);

            for (int j = 0; j < H.Length; j++)
            {
                P[j] = (float)(Complex.AbsSqr(h[j]) / Complex.AbsSqr(d[j]));
                R[j] = (float)Complex.AbsSqr(h[j]);
            }

            data[0].SetVector(DataDirectionType.DataDirectionZ, 1, P);
            data[1].SetVector(DataDirectionType.DataDirectionZ, 1, R);

        }
    }
}
