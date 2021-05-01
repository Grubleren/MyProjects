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
    }

    double[] f;
    double[,] J;
    double[,] matrix;
        double[] vector;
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
        int N1;
        double[] om;
        double[] D;
        double[] W;
        double[] H;

        AxgcxCtrl gcx;
        BKData data;

        public Form1()
        {
            InitializeComponent();
            solve = new SolveNbyN();
            gcx = axgcxCtrl1;
//            SetupGCX();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            N = decay.Length;
            N1 = N;
            om = CalcOmega();
            D = Desired(om);
            W = Weighting(om, D);

            x = new double[4];
            x[0] = 87000000;
            x[1] = 8;
            x[2] = 40000;
            x[3] = 0.02;

            H = CalcH(om, x);

            //Console.WriteLine("Error:  {0}", ErrordB(H, D));
            //Thread.Sleep(2000);

            f = CalcFunction(W, D, H);
            J = CalcJacobi(x, om, W, D, H);
            matrix = Matrix.MulMM(Matrix.Transpose(J), J);
            vector = Matrix.MulMC(Matrix.Transpose(J), f);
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
                        J = CalcJacobi(xnew, om, W, D, Hnew);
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
                //Console.WriteLine("Error:  {0}", ErrordB(Hnew, D));
                //Thread.Sleep(000);
            }

            Console.WriteLine("Finito");


            om = new double[N];
            for (int i = 0; i < N; i++)
            {
                om[i] = 0.005*i;
            }
            H = CalcH(om, x);
            D = Desired(om);
            float[] P = new float[om.Length];
            P[0] = 1;
            for (int i = 1; i < om.Length; i++)
            {
                P[i] = (float)H[i];
            }
//            data.SetVector(DataDirectionType.DataDirectionZ, 1, P);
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

        double[,] CalcJacobi(double[] x, double[] om, double[] W, double[] D, double[] H)
        {

            double[,] f = new double[D.Length, x.Length];

            for (int j = 0; j < D.Length; j++)
            {
                for (int k = 0; k < x.Length; k++)
                {
                    if (k == 0)
                        f[j, k] = H[j] / x[0];
                    else if (k == 1)
                        f[j, k] = -(om[j] - x[3]) * (H[j] - x[2]);
                    else if (k == 2)
                        f[j, k] = 1;
                    else
                        f[j, k] = x[1] * (H[j] - x[2]);

                }
            }


            return f;
        }

        double[] CalcH(double[] om, double[] x)
        {
           double[] H = new double[om.Length];

            for (int i = 0; i < om.Length; i++)
            {
                H[i] = x[0] * Math.Exp(-x[1] * (om[i]-x[3])) + x[2];
            }

            return H;

        }

        double[] Desired(double[] om)
        {
            double[] D = new double[om.Length];

            for (int i = 0; i < D.Length; i++)
            {
                D[i] = decay[i];
            }
            return D;
        }

        double[] Weighting(double[] om, double[] D)
        {
            // Using sqrt(Weighting) since J = W*df/da 
            double[] W = new double[om.Length];
            for (int i = 0; i < W.Length; i++)
                W[i] = 1;// /(D[i]*D[i]);

            return W;
        }

        double[] CalcOmega()
        {
            double[] om = new double[N];

            for (int i = 0; i < N; i++)
            {
                om[i] = i * 0.005;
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

      //  void SetupGCX()
      //  {
      //      const string buffers = "Buffers";
      //      const string buffersAttributeGroup = "BKBuffersAttributeGroup";
      //      const string function = "Function";
      //      const string functionAttributeGroup = "BKFunctionAttributeGroup";
      //      data = new BKData();
      //      gcx.detachAllData();
      //      gcx.ClientSize = new Size(400, 285);
      //      for (int i = 0; i < 1; i++)
      //      {
      //          data = new BKData();
      //          data.set_AttributeValue(buffers, buffersAttributeGroup, "title", "A-Weighting error");
      //          data.set_AttributeValue(function, functionAttributeGroup, "slice", false);
      //          data.Initialize(N1, 1, NumericFormat.NumericFormatSingle);
      //          data.XAxis.InitializeAsLinear(N1, 0, df, "Hz");

      //          data.set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

      //          data.set_AttributeValue(function, functionAttributeGroup, "power", false);
      //          data.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
      //          data.set_AttributeValue(function, functionAttributeGroup, "unit", "V/V");
      //          data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1.0);


      //          gcx.attachData(data);
      //      }

      //      IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
      //      tagDynamicRange range = new tagDynamicRange();
      //      yaxis.AxisType = GcxAxisType.AxisdB;
      //      range.max = 0.5;
      //      range.range = 1;
      //      range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
      //      yaxis.range = range;
      //      range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
      //      yaxis.range = range;
      //}

        long[] decay = new long[]{
    37062,
 17182,
 64113,
 37689,
 723631,
 28399026,
 87593986,
 10579367,
 4756837,
 1744104,
 15058657,
 5384335,
 3943016,
 5619168,
 725664,
 358418,
 2438211,
 2738607,
 4919911,
 5042062,
 2646077,
 2538178,
 2153376,
 1016887,
 1464461,
 1827608,
 587314,
 218926,
 208502,
 1487565,
 1080224,
 804731,
 181601,
 118622,
 202451,
 286729,
 104860,
 111060,
 103768,
 26216,
 24011,
 158738,
 226627,
 187226,
 150058,
 76466,
 48128,
 78551,
 58386,
 13123,
 13718,
 13470,
 12905,
 73727,
 147143,
 113662,
 97135,
 13242,
 41212,
 38352,
 44694,
 15956,
 28316,
 25070,
 11570,
 48979,
 100525,
 78333,
 54302,
 24436,
 59161,
 53204,
 38590,
 26185,
 71983,
 64681,
 45597,
 17243,
 47763,
 34401,
 25895,
 23440,
 63462,
 54170,
 31472,
 31658,
 81977,
 58136,
 33893,
 28549,
 52840,
 42226,
 31838,
 26659,
 68833,
 52256,
 41800,
 16776,
 48087,
 39665,
 26035,
 25320,
 55864,
 38892,
 26403,
 30289,
 68041,
 58591,
 54326,
 15558,
 44363,
 47464,
 38692,
 18279,
 34638,
 33519,
 26793,
 24548,
 55865,
 52322,
 41144,
 19101,
 47059,
 47902,
 38559,
 32033,
 63700,
 51133,
 39386,
 28752,
 68485,
 65685,
 51653,
 15533,
 45742,
 50895,
 48417,
 18854,
 55330,
 64819,
 49094,
 25255,
 62186,
 59485,
 59018,
 18007,
 42008,
 36830,
 29384,
 26319,
 52448,
 56426,
 41880,
 30051,
 55150,
 50834,
 38691,
 23777,
 52274,
 46806,
 35785,
 35644,
 52813,
 42800,
 27848,
 34074,
 52967,
 40412,
 31547,
 18225,
 36578,
 37228,
 36704,
 21610,
 44809,
 37589,
 25784,
 29795,
 54242,
 54162,
 42360,
 30532,
 62366,
 53459,
 32081,
 27367,
 51899,
 49202,
 48340,
 19440,
 48608,
 52633,
 41723,
 25490,
 35935,
 30402,
 23899,
 33766,
 51921,
 46700,
 28550,
 36881,
 57829,
 48567,
 29112,
 37315,
 58708,
 48533,
 27036,
 35744,
 55307,
 49706,
 43585,
 21881,
 42610,
 49997,
 40670,
 25174,
 43472,
 52949,
 37030,
 25816,
 41604,
 35546,
 24743,
 21603,
 38323,
 34247,
 19654,
 30040,
 50266,
 63119,
 67943,
 14864,
 38051,
 50416,
 36775,
 47635,
 60564,
 57968,
 31594,
 46307,
 74097,
 70463,
 36133,
 36672,
 42628,
 38159,
 30297,
 25129,
 40148,
 38146,
 23967,
 29759,
 45905,
 52221,
 42385,
 24844,
 34019,
 34647,
 24135,
 38388,
 59149,
 53542,
 27076,
 37171,
 53645,
 56043,
 46182,
 18259,
 31866,
 37751,
 34249,
 22249,
 36437,
 47421,
 32455,
 47841,
 67900,
 76194,
 48635,
 27283,
 51178,
 65697,
 51259,
 26153,
 41663,
 45903,
 26981,
 44881,
 64730,
 69939,
 46557,
 33040,
 48193,
 45674,
 27946,
 27173,
 32979,
 43233,
 29485,
 46568,
 62076,
 55648,
 27129,
 31199,
 40334,
 42912,
 30108,
 25663,
 32830,
 43999,
 35687,
 27059,
 39746,
 58738,
 37319,
 31528,
 47353,
 68148,
 48516,
 29696,
 46656,
 50953,
 30737,
 42496,
 56880,
 64586,
 28673,
 46372,
 69418,
 83903,
 48180,
 34476,
 41570,
 40004,
 21931,
 41730,
 61486,
 86487,
 53069,
 25227,
 38484,
 37496,
 17199,
 39314,
 32086,
 34614,
 14449,
 63256,
 80904,
 95327,
 43676,
 21829,
 28845,
 39055,
 28808,
 20410,
 32597,
 49152,
 29088,
 26937,
 37458,
 60197,
 37911,
 26733,
 34625,
 52803,
 27450,
 38383,
 49199,
 63193,
 29372,
 38708,
 65777,
 79350,
 31073,
 56094,
 59301,
 56316,
 33952,
 32060,
 41191,
 51219,
 24451,
 44286,
 46783,
 57061,
 21927,
 47237,
 56146,
 68098,
 30297,
 20511,
 26065,
 33271,
 15610,
 44028,
 46837,
 46995,
 17836,
 45426,
 47674,
 59290,
 32600,
 20941,
 31086,
 49605,
 25726,
 41260,
 56207,
 80208,
 34527,
 41714,
 56473,
 74013,
 37193,
 32513,
 39942,
 54747,
 20801,
 58133,
 66516,
 77048,
 24361,
 35483,
 41948,
 62992,
 36698,
 27481,
 40374,
 54687,
 16479,
 37622,
 41613,
 47576,
 15263,
 32193,
 36059,
 57589,
 31679,
 26478,
 39335,
 60477,
 36053,
 20203,
 29518,
 53031,
 26367,
 29318,
 34693,
 49827,
 19748,
 38607,
 48987,
 82405,
 40419,
 25267,
 41783,
 58101,
 17712,
 46594,
 45961,
 48387,
 11442,
 41110,
 37804,
 50822,
 23164,
 29290,
 40048,
 41443,
 13917,
 48698,
 47333,
 48585,
 14945,
 49671,
 48776,
 52696,
 20938,
 32976,
 32157,
 35099,
 11130,
 56989,
 51407,
 59521,
 18710,
 40635,
 42038,
 54783,
 18739,
 25360,
 28477,
 42136,
 11477,
 39490,
 50730,
 74644,
 23640,
 25821,
 40334,
 61954,
 23167,
 22429,
 35634,
 52961,
 12559,
 52722,
 58447,
 80396,
 28850,
 23326,
 33890,
 56734,
 18690,
 34689,
 57628,
 68927,
 18021,
 49686,
 65635,
 88637,
 25809,
 26498,
 31668,
 40658,
 13052,
 47182,
 58791,
 62328,
 14082,
 34119,
 43549,
 75993,
 31141,
 24214,
 33863,
 56412,
 13969,
 43955,
 52696,
 65652,
 16048,
 42168,
 56880,
 77825,
 23400,
 24439,
 35102,
 49920,
 12257,
 31786,
 44151,
 58308,
 15634,
 38409,
 48314,
 64329,
 19917,
 38018,
 42021,
 36968,
 8170,
 49024,
 49740,
 72418,
 19131,
 41214,
 51853,
 65147,
 15552,
 32838,
 40569,
 45765,
 8131,
 47916,
 60298,
 92672,
 23166,
 36067,
 47655,
 72432,
 27072,
 35350,
 47533,
 48150,
 9680,
 44109,
 39210,
 38484,
 7931,
 34492,
 39948,
 64252,
 11656,
 29702,
 43474,
 51805,
 10861,
 41664,
 51003,
 76050,
 21583,
 33795,
 34554,
 48248,
 12053,
 31005,
 36740,
 47684,
 8352,
 40037,
 54716,
 81924,
 17963,
 34133,
 49676,
 69373,
 19960,
 27841,
 40186,
 49838,
 9652,
 42091,
 51261,
 78113,
 18108,
 31231,
 42587,
 71871,
 14220,
 40082,
 50569,
 66134,
 12372,
 42532,
 61686,
 74126,
 10928,
 34682,
 38000,
 49249,
 10670,
 27334,
 30737,
 48141,
 8781,
 51465,
 54204,
 63689,
 11942,
 25785,
 37985,
 58199,
 9092,
 35782,
 47350,
 43531,
 5659,
 46780,
 61619,
 67291,
 11695,
 40353,
 48117,
 56487,
 12905,
 32262,
 41525,
 53256,
 9041,
 54157,
 69582,
 61484,
 9651,
 46755,
 49156,
 62524,
 14084,
 39512,
 55399,
 57942,
 9415,
 38381,
 39860,
 51369,
 7864,
 23492,
 20204,
 37187,
 6734,
 31630,
 45212,
 71124,
 16154,
 25698,
 52256,
 92696,
 19620,
 18558,
 46665,
 75973,
 11478,
 27050,
 62819,
 78604,
 10712,
 33356,
 65949,
 84520,
 12543,
 41352,
 63362,
 62251,
 8189,
 55506,
 72804,
 66292,
 8276,
 36659,
 48946,
 74959,
 12503,
 21624,
 24645,
 25072,
 7658,
 57075,
 64289,
 78474,
 11156,
 30172,
 26666,
 44120,
 7134,
 28359,
 55091,
 62940,
 6885,
 35506,
 58448,
 85827,
 13319,
 32546,
 59066,
 74323,
 7833,
 33290,
 57780,
 79673,
 11199,
 26709,
 53631,
 72087,
 9070,
 46774,
 73146,
 74466,
 10678,
 46425,
 57176,
 59973,
 6782,
 56614,
 76660,
 65024,
 5109,
 48212,
 73437,
 78047,
 7336,
 37286,
 43156,
 41022,
 5290,
 27069,
 30867,
 37874,
 7338,
 31945,
 38329,
 54178,
 6934,
 39434,
 55610,
 63083,
 7587,
 50598,
 75977,
 84571,
 8843,
 31394,
 52761,
 76654,
 9965,
 24246,
 57208,
 82618,
 9201,
 41211,
 79003,
 91624,
 9682,
 30465,
 49361,
 59272,
 5811,
 39676,
 54312,
 41863,
 6695,
 61295,
 62158,
 42171,
 6221,
 49725,
 53122,
 52170,
 5354,
 38034,
 42575,
 42695,
 5797,
 52642,
 74218,
 74559,
 4659,
 37650,
 64075,
 79370,
 7834,
 29066,
 57215,
 56382,
 5235,
 27885,
 42293,
 37328,
 2810,
 34347,
 48838,
 52750,
 5256,
 43702,
 62349,
 65399,
 5980,
 64488,
 74389,
 49272,
 3529,
 51551,
 66154,
 58001,
 3524,
 40351,
 67550,
 68811,
 5838,
 56667,
 68943,
 53688,
 5177,
 55251,
 65495,
 67120,
 5412,
 26466,
 48200,
 54388,
 4307,
 40290,
 51306,
 49886,
 5152,
 35232,
 40963,
 40320,
 3641,
 45296,
 68220,
 59403,
 4679,
 56050,
 79750,
 77611,
 5798,
 56298,
 102782,
 89231,
 5592,
 49319,
 87538,
 94645,
 5993,
 40651,
 75990,
 64572,
 2568,
 45874,
 72700,
 70265,
 4438,
 31158,
 60683,
 60379,
 2527,
 33137,
 46583,
 41515,
 7185,
 49296,
 56112,
 38255,
 5076,
 36743,
 33714,
 39131,
 3225,
 37714,
 70872,
 67802,
 4651,
 53566,
 77999,
 73837,
 5542,
 27991,
 39260,
 40034,
 1888,
 35665,
 52908,
 43939,
 6196,
 26860,
 47561,
 60758,
 3427,
 34387,
 41855,
 28206,
 7910,
 72357,
 75518,
 55176,
 3317,
 46602,
 56128,
 57054,
 5270,
 54056,
 86321,
 73312,
 3008,
 62919,
 95806,
 81296,
 3300,
 51601,
 88783,
 76630,
 3388,
 34990,
 61412,
 56681,
 2514,
 34328,
 54987,
 49375,
 4809,
 41129,
 49995,
 39613,
 8197,
 47102,
 53890,
 37289,
 4162,
 56417,
 70240,
 46478,
 3182,
 64357,
 89751,
 64896,
 2313,
 61133,
 85406,
 54096,
 2782,
 61819,
 75215,
 76934,
 7658,
 28000,
 58673,
 58473
 
};

    }

}

