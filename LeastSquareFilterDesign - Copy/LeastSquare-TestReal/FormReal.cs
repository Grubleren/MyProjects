using System;
using System.Threading;
using System.Windows.Forms;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;

namespace JH.Applications
{
    public partial class FormGeneralReal : Form
    {
        Random random = new Random();

        int N;
        int P;
        int L;
        int M;
        int N1;
        int N2;

        Complex[] input;
        double[] result;
        public AxgcxCtrl gcx;
        BKData data;
        float[] R;

        public FormGeneralReal()
        {
            InitializeComponent();
            gcx = axgcxCtrl1;
            P = 100000;
            L = 1024;
            M = 14;
            N1 = 1 << M;
            N2 = N1 / 8;

            input = new Complex[N1];
            R = new float[256];

            SetupGCX();

        }

         void FormReal_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            ILeastSquare ls = LeastSquare.Create(LSType.GeneralReal);
            for (int n = 2; n < 8; n++)
            {
                N = n;

                ls.Ad = A;
                ls.Dd = D;

                ls.Solve(N, P, out result);

                for (int i = 0; i < result.Length; i++)
                    Console.Write("{0,15:0.0000000000}", result[i]);
                Console.WriteLine();

                for (int j = 0; j < N1; j++)
                {
                    input[j] = new Complex(0, 0);
                }

                for (int j = 0; j < N2; j++)
                {
                    for (int i = 0; i < result.Length; i++)
                    {
                        input[j].re += result[i] * Math.Cos(2 * Math.PI / N2 * i * (j - N2 / 2)) * Math.Sin(2 * Math.PI / N1 * 100 * j);
                    }
                }

                FFT fft = new FFT();
                fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
                fft.FftForward(input);
                fft.Free();
        
                for (int j = 0; j < R.Length; j++)
                {
                    R[j] = (float)(input[j].re * input[j].re + input[j].im * input[j].im);
                }
                
                data.SetVector(DataDirectionType.DataDirectionZ, 1, R);
                Thread.Sleep(2000);
            }
            //this.Close();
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

            data.XAxis.InitializeAsLinear(R.Length, 0, 1, "");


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
            range.max = 180;
            range.range = 80;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

         double A(int k, int p)
        {
            double x = X(p);

            if (k == 0)
            {
                return Sinx_x(x);
            }
            else
            {

                return 0.5 * (Sinx_x((x - k)) + Sinx_x((x + k)));
            }
        }

         double D(int p)
        {
            double x = X(p);

            if (x == 0)
                return 1;
            else
                return 0;
        }

         double X(int p)
        {
            double p1 = p - P / 2;
            int sgn = Math.Sign(p1);

            if (sgn == 0)
                return 0;
            else
                return (double)sgn * ((Math.Abs(p1) - 1) / (P / 2 - 1) * (L / 2 - N) + N);
        }

         double Sinx_x(double x)
        {
            if (x == 0)
                return 1;

            else
                return Math.Sin(x * Math.PI) / Math.Sin(x / L * Math.PI) / L;

        }


    }
}

