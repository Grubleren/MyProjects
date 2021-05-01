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
        double[] Hnew;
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
        double[] D;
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
        BinaryReader reader;
        public FormIirPZ()
        {
            InitializeComponent();
            FileStream stream = new FileStream(@"c:/users/jhee/desktop/ssus11.wav", FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            int length = (int)(waveIO.DataSize / waveIO.BlockAlign);
            N = 1000;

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
            double[] om=new double[N];
            D= new double[N];
            W = new double[N];

            for(int i =0;i< N;i++)
            {
                om[i]=i;
                D[i]= reader.ReadInt16();
                W[i]=1;
            }

            int  order= 4;

            x = new double[order];
            x[0] = 1727;
            x[1] = 1.0/54;
            x[2] = 0;
            x[3] = 3322;

            double[] H=CalcH(x);
            DisplayResult(x);
            Console.WriteLine("Error:  {0}", ErrordB(H, D));
            Thread.Sleep(0000);

            f = CalcFunction(W, D, H);
            J = CalcJacobi(x, W, D, H);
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
                    Hnew = CalcH(xnew);
                    rho = (F(W, D, H) - F(W, D, Hnew)) / L(my, hlm, vector);
                    if (rho > 0)
                    {
                        x = xnew;
                        H = Hnew;
                        f = CalcFunction(W, D, Hnew);
                        J = CalcJacobi(x, W, D, Hnew);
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

        double F(double[] W, double[] D, double[] H)
        {
            double[] f;

            f = CalcFunction(W, D, H);

            return Vector.Sum(Vector.Sqr(f));
        }

        double[] CalcFunction(double[] W, double[] D, double[] H)
        {
            double[] x = Vector.Mul(W, Vector.Summa(H, Vector.ChangeSign(D)));

            return x;
        }

        double[,] CalcJacobi(double[] x, double[] W, double[] D, double[] H)
        {
            int P = x.Length;

            double[,] f = new double[D.Length, P];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < P; k++)
                {
                    if (k == 0)
                        f[j, k] = 0;//(H[j] - x[3]) / x[0];
                    else if (k == 1)
                        f[j, k] = 2 * Math.PI * j * x[0] * Math.Cos(2 * Math.PI * x[1] * j + x[2]);
                    else if (k == 2)
                        f[j, k] = x[0] * Math.Cos(2 * Math.PI * x[1] * j + x[2]);
                    else if (k == 3)
                        f[j, k] = 0;// 1;
                }
            }

            double[,] t =Matrix.MulCM(W, f);

            return t;
        }

        double[] CalcH(double[] x)
        {
            double[] H = new double[N];
            for (int i = 0; i < N; i++)
            {
                H[i] = x[0] * Math.Sin(2 * Math.PI * x[1] * i+x[2])+x[3];
            }

            return H;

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

        double ErrordB(double[] h, double[] D)
        {
            double max = 0;
            double diff = 0;
            for (int j = 0; j < h.Length; j++)
            {
                diff = Math.Abs(h[j] - D[j]);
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


            double[] H1 = CalcH(x);

            float[] P = new float[N];
            float[] R = new float[N];

            for (int j = 0; j < N; j++)
            {
                R[j] = (float)(H1[j]*H1[j]);
            }

            data[0].SetVector(DataDirectionType.DataDirectionZ, 1, P);
            data[1].SetVector(DataDirectionType.DataDirectionZ, 1, R);

        }

    }
}