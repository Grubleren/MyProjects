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
        PolynomialRootFinder poly;

        int N;
        double[] om;
        Complex[] Exp;
        Complex[] D;
        double[] W;
        Complex[] H;
        double fs;
        double f1;
        double f3;
        double om1;
        double om3;

        AxgcxCtrl gcx;
        BKData[] data;

        public FormIirPZ()
        {
            InitializeComponent();

            N = 24773;
            fs = 48000;

            gcx = axgcxCtrl1;
            SetupGCX();


            poly = new PolynomialRootFinder();
            solve = new SolveNbyN();
        }

        void FormIirPZ_Load(object sender, EventArgs e)
        {

            Thread thread1 = new Thread(new ThreadStart(Pink));
            thread1.Start();
        }

        void Pink()
        {
            f1 = 64;
            f3 = 4600;
            om1 = 2 * Math.PI * f1 / fs;
            om3 = 2 * Math.PI * f3 / fs;

            om = CalcOmega();
            Exp = CalcExponential(om);
            D = Desired(om);
            W = Weighting(D);

            int numeratorOrder = 74;
            int denominatorOrder = 74;

            x = new double[]{-0.001339096,
1.86764E-05,
-0.000133813,
-5.0691E-05,
0.090320227,
-0.000323142,
-0.005281203,
-0.000383901,
0.052650267,
-0.000176909,
-0.000508017,
-0.000856961,
-0.000959117,
-0.001229995,
-0.000949784,
-0.002118876,
-0.000548044,
-0.00381636,
-0.000427088,
-0.002980368,
-0.006392909,
-0.000580981,
-0.003455404,
-0.001353293,
-0.002407375,
-0.002797291,
-0.002420091,
-0.002582418,
-0.002496014,
-0.001742007,
-0.005080988,
-0.002437597,
-0.002168262,
-0.002818579,
-0.002341732,
-0.002720517,
-0.003194428,
-0.00291698,
-0.002358321,
-0.088244984,
-0.000617961,
-0.001374808,
-0.02134004,
-0.169750465,
0.000821078,
0.001875333,
0.001659743,
0.001822571,
0.002920312,
0.001203898,
0.002825498,
0.003111978,
0.002314132,
0.004492103,
0.003430714,
0.006332291,
0.003565987,
0.003368633,
0.005222375,
0.004343991,
0.006236032,
0.006145526,
0.005797365,
0.006254093,
0.001180955,
0.032493988,
-0.055804484,
0.002519807,
0.006701343,
0.002100773,
0.006792173,
0.004008344,
0.004697272,
0.011394668,
0.999050233,
0.999857255,
1.000248274,
1.000191048,
0.977289292,
0.999854729,
0.997557684,
0.999419922,
1.050284233,
0.999127248,
0.999556633,
0.999386553,
0.999528278,
0.999244411,
0.999520489,
0.999170717,
0.999500247,
0.998964291,
0.999593946,
0.998966413,
0.997415083,
0.999272457,
0.998536056,
0.999170185,
0.999434757,
0.99887034,
0.999244524,
0.999078695,
0.998942029,
0.999476665,
0.997712076,
0.999689718,
0.999178376,
0.998639458,
0.998954033,
0.998503028,
0.99946324,
1.003354844,
0.99957317,
0.893914449,
0.999801479,
1.000355804,
1.030561639,
1.138314855,
0.999530207,
1.000689065,
0.999000541,
1.000710628,
0.999302138,
0.998340112,
0.999218939,
0.998710172,
0.998849879,
0.998761121,
0.997955513,
0.9988243,
0.998065703,
0.998492208,
0.997152426,
0.996875561,
0.99790178,
0.99391855,
0.997426239,
0.99556195,
0.997977434,
0.966935629,
0.907497907,
0.996769968,
0.985123294,
0.995827081,
0.987993863,
0.992808944,
0.992480711,
0.974283557};

            H = CalcH(om, x);

            FileStream stream = new FileStream(@"C:\Users\JHee\Desktop\New folder (2)\Coriolan II mag new.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            double[] data = new double[H.Length];
            for (int i = 0; i < 350; i++)
                writer.Write(Complex.AbsSqr(D[0]) / Complex.AbsSqr(H[0]));
            for (int i = 0; i < data.Length; i++)
                writer.Write(Complex.AbsSqr(D[i]) / Complex.AbsSqr(H[i]));
            writer.Close();
            
            
            
            DisplayResult(x, numeratorOrder);
            Console.WriteLine("Error:  {0}", ErrordB(H, D));
            Thread.Sleep(1000);

            f = CalcFunction(W, D, H);
            J = CalcJacobi(x.Length, numeratorOrder, Exp, W, D, x, H);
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
                    Hnew = CalcH(om, xnew);
                    rho = (F(W, D, H) - F(W, D, Hnew)) / L(my, hlm, vector);
                    if (rho > 0)
                    {
                        x = xnew;
                        H = Hnew;
                        f = CalcFunction(W, D, Hnew);
                        J = CalcJacobi(x.Length, numeratorOrder, Exp, W, D, x, Hnew);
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

        void CalcBiquads(double[] x, int order)
        {
            double scale = x[0];
            double[] z = new double[order];
            double[] p = new double[order];

            for (int i = 0; i < order; i++)
            {
                z[i] = x[i + 1];
                p[i] = x[i + 1 + order];
            }

            int nBiQuads2 = order / 2;
            int nBiQuads1 = order - nBiQuads2 * 2;

            Complex[] y = new Complex[2];
            for (int i = 0; i < nBiQuads2; i++)
            {
                y[0] = new Complex(z[2 * i], 0);
                y[1] = new Complex(z[2 * i + 1], 0);
                double[] z1 = poly.BuildPolynomial(y);
                y[0] = new Complex(p[2 * i], 0);
                y[1] = new Complex(p[2 * i + 1], 0);
                double[] p1 = poly.BuildPolynomial(y);
                if (i == 0)
                {
                    for (int j = 0; j < z1.Length; j++)
                        z1[j] *= scale;
                }
                PrintBiquad(z1, p1);
            }
            if (nBiQuads1 == 1)
            {
                double[] z1 = new double[3];
                z1[0] = 1;
                z1[1] = z[z.Length - 1];
                z1[2] = 0;
                double[] p1 = new double[3];
                p1[0] = 1;
                p1[1] = p[p.Length - 1];
                p1[2] = 0;
                PrintBiquad(z1, p1);
            }
        }

        void PrintBiquad(double[] z, double[] p)
        {
            Console.WriteLine("zero: {0:0.########}    {1:0.########}    {2:0.########}", z[0], z[1], z[2]);
            Console.WriteLine("pole: {0:0.########}    {1:0.########}    {2:0.########}", p[0], p[1], p[2]);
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

        double[,] CalcJacobi(int N, int numeratorOrder, Complex[] Exp, double[] W, Complex[] D, double[] x, Complex[] H)
        {

            Complex[,] f = new Complex[D.Length, N];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < N; k++)
                {
                    if (k < numeratorOrder)
                        f[j, k] = 1 / (Complex.Conjugate(Exp[j] * Exp[j]) - 2 * x[k+numeratorOrder] * Math.Cos(2 * Math.PI / fs * CF(k)) * Complex.Conjugate(Exp[j]) + x[k+numeratorOrder] * x[k+numeratorOrder]);
                    else
                        f[j, k] = -x[k-numeratorOrder] / (Complex.Conjugate(Exp[j] * Exp[j]) - 2 * x[k] * Math.Cos(2 * Math.PI / fs * CF(k-numeratorOrder)) * Complex.Conjugate(Exp[j]) + x[k] * x[k]) / (Complex.Conjugate(Exp[j] * Exp[j]) - 2 * x[k] * Math.Cos(2 * Math.PI / fs * CF(k-numeratorOrder)) * Complex.Conjugate(Exp[j]) + x[k] * x[k]) * (-2 * Math.Cos(2 * Math.PI / fs * CF(k-numeratorOrder)) * Complex.Conjugate(Exp[j]) + 2 * x[k]);
                }
            }

            double[,] t = Matrix.Scale(Matrix.Real(Matrix.MulCM(Vector.Mul(W, Vector.Conjugate(H)), f)), 2);

            return t;
        }


        double CF(int index)
        {
            return 444 * Math.Pow(2, (index - 33) / 12.0);
        }

        Complex[] CalcH(double[] om, double[] x)
        {
            Complex[] H = new Complex[om.Length];

            for (int j = 0; j < om.Length; j++)
            {
                H[j] = new Complex(0, 0);
                for (int i = 0; i < x.Length/2; i++)
                {
                    Complex fac = Complex.Conjugate(Exp[j] * Exp[j]) - 2 * x[i + x.Length / 2] * Math.Cos(2 * Math.PI / fs * CF(i)) * Complex.Conjugate(Exp[j]) + x[i + x.Length / 2] * x[i + x.Length / 2];
                    H[j] += x[i]/fac;
                }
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
            FileStream stream = new FileStream(@"C:\Users\JHee\Desktop\New folder (2)\Coriolan II mag.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            double[] data = new double[30000];
            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            waveIO.ReadSamples(reader, data);

            Complex[] D = new Complex[om.Length];

            for (int i = 0; i < D.Length; i++)
                D[i] = new Complex(Math.Pow(10, data[i + 350] / 20 / (1 << 16) / 500), 0);

            return D;
        }

        double[] Weighting(Complex[] D)
        {
            // Using sqrt(Weighting) since J = W*df/da 
            double[] W = new double[om.Length];
            for (int i = 0; i < W.Length; i++)
                W[i] = 1 / Complex.AbsSqr(D[i]);

            return W;
        }

        double[] CalcOmega()
        {
            double[] om = new double[N];

            for (int i = 0; i < N; i++)
            {
                om[i] = om1 + (double)(i) / (N - 1) * (om3 - om1);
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

                data[i].XAxis.InitializeAsLinear(N, 0, 4536.0/ N, "");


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

        void DisplayResult(double[] x, int numeratorOrder)
        {
            float[] P = new float[N];
            float[] R = new float[N];

            for (int j = 0; j < N; j++)
            {
                P[j] = (float)(Complex.AbsSqr(D[j]));
                R[j] = (float)Complex.AbsSqr(H[j]);
            }

            data[0].SetVector(DataDirectionType.DataDirectionZ, 1, P);
            data[1].SetVector(DataDirectionType.DataDirectionZ, 1, R);

        }

    }
}