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
    public partial class FormIirComplex : Form
    {
        float[] R;
        AxgcxCtrl gcx;
        BKData data;
        double fs;
        int N;
        PolynomialRootFinder poly;

        public FormIirComplex()
        {
            InitializeComponent();
            fs = 48000;
            N = 1000;
            R = new float[N];
            gcx = axgcxCtrl1;

            SetupGCX();
        }

         void FormIirComplex_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(IirTest));
            thread.Start();
        }

         void IirTest()
        {
            int numeratorOrder = 4;
            int denominatorOrder = 4;
            double[] result;
            double[] om = new double[N];
            Complex[] Exp = new Complex[N];
            Complex[] D = new Complex[N];
            double[] W = new double[N];
            Complex[] A = new Complex[N];
            Complex[] B = new Complex[N];
            Complex[] H = new Complex[N];
            double[] a = new double[denominatorOrder + 1];
            double[] b = new double[numeratorOrder + 1];

            double f1 = 2000;
            double f2 = 10000;

            for (int i = 0; i < N; i++)
            {
                if (i < N / 2)
                {
                    om[i] = f1 / (N / 2) * i * 2 * Math.PI / fs;
                    Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
                    D[i] = new Complex(1, 0) * Exp[i] * Exp[i] * Exp[i] * Exp[i] * Exp[i] * Exp[i] * Exp[i] * Exp[i] * Exp[i] * Exp[i];
                    W[i] = 1;
                }
                else
                {
                    om[i] = ((fs / 2 - f2) / (N / 2) * (i - N / 2) + f2) * 2 * Math.PI / fs;
                    Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
                    D[i] = new Complex(0, 0);
                    W[i] = 1;
                }
            }

            a[0] = 1;
            A = FirResponse(om, a);
            LeastSquare.Create(LSType.FirComplex).Solve(numeratorOrder + 1, Exp, D, W, out b);
            DisplayFirResult(b, f1, fs);
            Thread.Sleep(5000);

            H = FirResponse(om, b);
            double sum = 0;
            for (int j = 0; j < N; j++)
                sum += W[j] * Math.Pow((Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j])), 2);
            Console.WriteLine("Error1  {0}", Math.Sqrt(sum / N));

            for (int k1 = 0; k1 < 5000; k1++)
            {
                LeastSquare.Create(LSType.IirComplexApprox).Solve(numeratorOrder + 1 + denominatorOrder, numeratorOrder + 1, Exp, D, W, H, A, out result);
                for (int i = 0; i < numeratorOrder + 1; i++)
                    b[i] += 0.5 * result[i];
                for (int i = 0; i < denominatorOrder; i++)
                    a[i + 1] += 0.5 * result[i + numeratorOrder + 1];

                poly = new PolynomialRootFinder();
                Complex[] roots = new Complex[denominatorOrder];
                int numberRoots;
                poly.FindRootsReverse(a, roots, out numberRoots);

                for (int i = 0; i < numberRoots; i++)
                {
                    Console.WriteLine("{0:0.###}   {1:0.###}", roots[i].re, roots[i].im);
                }
                for (int i = 0; i < numberRoots; i++)
                {
                    if (Complex.AbsSqr(roots[i]) > 1)
                        roots[i] = 1 / roots[i];
                    Console.WriteLine(Math.Sqrt(Complex.AbsSqr(roots[i])));
                }

                a = poly.BuildPolynomial(roots);

                A = FirResponse(om, a);

                H = Vector.Div(FirResponse(om, b), A);
                sum = 0;
                for (int j = 0; j < N; j++)
                    sum += W[j] * Math.Pow((Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j])), 2);
                Console.WriteLine("Error2  {0}", Math.Sqrt(sum / N));

                DisplayIirResult(a, b, f1, fs);
                Thread.Sleep(1000);
            }

        }

        void SetupGCX()
        {
            data = new BKData();
            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Window");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Window");
            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Window");


            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);

            data.set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);


            data.Initialize(R.Length, 1, NumericFormat.NumericFormatSingleComplex);

            data.XAxis.InitializeAsLinear(R.Length, 0, fs / 2.0 / R.Length, "");


            data.set_AttributeValue(buffers, buffersAttributeGroup, "function", "FrequencyResponse");

            data.set_AttributeValue(function, functionAttributeGroup, "power", false);
            data.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
            data.set_AttributeValue(function, functionAttributeGroup, "unit", "V");
            data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);

            data.set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);

            gcx.detachAllData();
            gcx.attachData(data);

            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisdB;
            range.max = 140;
            range.range = 80;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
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

         void DisplayFirResult(double[] result, double f1, double fs)
        {
            double[] om = new double[N];
            Complex[] H = new Complex[N];

            for (int j = 0; j < N; j++)
                om[j] = Math.PI / N * j;

            H = FirResponse(om, result);

            for (int j = 0; j < N; j++)
            {
                R[j] = (float)Complex.AbsSqr(H[j]);
            }

        //    data.SetVector(DataDirectionType.DataDirectionZ, 1, R);
        }

        struct ComplexFloat
        {
            public float re;
            public float im;
        }
         void DisplayIirResult(double[] a, double[] b, double f1, double fs)
        {
            double[] om = new double[N];
            Complex[] H = new Complex[N];
            float[] Hf = new float[2*N];

            for (int j = 0; j < N; j++)
                om[j] = Math.PI / N * j;

            H = Vector.Div(FirResponse(om, b), FirResponse(om, a));

            for (int j = 0; j < N; j++)
            {
                Hf[2*j] = (float)H[j].re;
                Hf[2*j+1] = (float)H[j].im;
                R[j] = (float)Complex.AbsSqr(H[j]);
            }

            data.SetVector(DataDirectionType.DataDirectionZ, 1, Hf);
        }
    }
}
