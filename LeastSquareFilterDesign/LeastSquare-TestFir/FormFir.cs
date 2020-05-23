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
    public partial class FormFirComplex : Form
    {
        float[] R;
        public AxgcxCtrl gcx;
        BKData data;
        int N;
        double fs;
        double f1;
        double f2;
        double f3;
        double f4;

        public FormFirComplex()
        {
            InitializeComponent();
            gcx = axgcxCtrl1;
            N = 1000;
            R = new float[N];
            fs = 48000;
            f1 = 2000;
            f2 = 4000;
            f3 = 8000;
            f4 = 10000;

            SetupGCX();
        }

         void FormFir_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(FirTest));
            thread.Start();
        }

         void FirTest()
        {
            int length = 51;
            double[] result1, result2;
            double[] om = new double[N];
            Complex[] Exp = new Complex[N];
            Complex[] D = new Complex[N];
            double[] W = new double[N];
            Complex[] H = new Complex[N];


            for (int i = 0; i < N; i++)
            {
                if (i < N / 2)
                {
                    om[i] = f1 / (N / 2) * i * 2 * Math.PI / fs;
                    Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
                    D[i] = new Complex(1, 0) *new Complex(Math.Cos((length / 2) * om[i]), Math.Sin((length / 2) * -om[i]));
                    W[i] = 1;
                }
                else
                {
                    om[i] = ((i - N / 2) * 2.0 / N * (fs/2 - f2) + f2) * 2 * Math.PI / fs;
                    Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
                    D[i] = new Complex(0, 0);
                    W[i] = 1;
                }
            }

            //for (int i = 0; i < N; i++)
            //{
            //    if (i < N / 3)
            //    {
            //        om[i] = f1 / (N / 3) * i * 2 * Math.PI / fs;
            //        Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
            //        D[i] = new Complex(0, 0);
            //        W[i] = 1;
            //    }
            //    else if (i >= N / 3 && i < 2 * N / 3)
            //    {
            //        om[i] = ((i - N / 3) * 3.0 / N * (f3 - f2) + f2) * 2 * Math.PI / fs;
            //        Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
            //        D[i] = new Complex(1, 0) * new Complex(Math.Cos((length / 2) * om[i]), Math.Sin((length / 2) * -om[i]));
            //        W[i] = 0.0001;
            //    }
            //    else
            //    {
            //        om[i] = ((i - 2 * N / 3) * 3.0 / N * (fs / 2 - f4) + f4) * 2 * Math.PI / fs;
            //        Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
            //        D[i] = new Complex(0, 0);
            //        W[i] = 1;
            //    }
            //}

            LeastSquare.Create(LSType.FirComplex).Solve(length, Exp, D, W, out result1);
            H = FirResponse(om, result1);
            DisplayFirResult(result1, f1, fs);
            Thread.Sleep(5000);
            double sum = 0;
            for (int j = 0; j < N; j++)
                sum += W[j] * Math.Pow((Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j])), 2);
            Console.WriteLine("Error1  {0}", Math.Sqrt(sum / N));

            for (int j = 0; j < N; j++)
                W[j] *= W[j];

            for (int k1 = 0; k1 < 100; k1++)
            {
                LeastSquare.Create(LSType.FirPowerApprox).Solve(length, Exp, D, W, H, out result2);
                for (int i = 0; i < length; i++)
                    result1[i] += 0.5 * result2[i];

                H = FirResponse(om, result1);

                sum = 0;
                for (int j = 0; j < N; j++)
                    sum += W[j] * Math.Pow((Complex.AbsSqr(H[j]) - Complex.AbsSqr(D[j])), 2);
                Console.WriteLine("Error2  {0}", Math.Sqrt(sum / N));

                DisplayFirResult(result1, f1, fs);
                Thread.Sleep(200);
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


            data.Initialize(R.Length, 1, NumericFormat.NumericFormatSingle);

            data.XAxis.InitializeAsLinear(R.Length, 0, fs/2.0/R.Length, "");


            data.set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

            data.set_AttributeValue(function, functionAttributeGroup, "power", true);
            data.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
            data.set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
            data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);

            data.set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);

            gcx.detachAllData();
            gcx.attachData(data);

            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisdB;
            range.max = 140;
            range.range = 140;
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
                if (j <f1 / fs * N * 2)
                    R[j] = R[j];// (R[j] - R[0]) * 100 + R[0];
            }
            data.SetVector(DataDirectionType.DataDirectionZ, 1, R);

        }
    }
}
