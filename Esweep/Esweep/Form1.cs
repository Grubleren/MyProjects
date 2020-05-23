using System;
using System.Threading;
using System.Windows.Forms;

namespace Esweep
{
    public partial class Form1 : Form
    {
        enum SineType
        {
            SineTyp,
            CosineTyp
        };

        struct GenParams
        {
            public double fs;
            public long bufferLength;
            public long delay;
            public double dF;
            public double f;
            public double f0;
            public double f1;
            public long level;
            public long nPeriods;
            public SineType sineType;
            public double T;
        };


        GenParams parameters = new GenParams();
        uint r;
        ulong sigma;
        double beta;
        uint lsbd;
        uint msbd;
        ulong delta;
        uint phi0;
        int[] sineTable;
        int nSineValueBits;
        int nTableLengthBits;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Init();

            nSineValueBits = 17; // give rounding error and offset error, same magnitude: 15 bit resultant sweep 17 bit 1/8 each
            nTableLengthBits = 9; // sine table length ( 1<< nTableLengthBits), max interpolation error = 1-cos(pi/M), M = 2^nTableLengthBits 15 bit resultant sweep 0.62
            // Total max error for 15 bit result using  17, 9: 0.125 + 0.125 + 0.62 = 0.87

            sineTable = new int[(1 << nTableLengthBits) + 1];
            for (int i = 0; i < sineTable.Length - 1; i++)
                sineTable[i] = (int)Math.Round((1 << nSineValueBits) * Math.Sin(2 * Math.PI / (sineTable.Length - 1) * i));
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            int[] buffer1 = new int[parameters.bufferLength];
            double[] buffer2 = new double[parameters.bufferLength];
            GenerateNextBuffer(buffer1);
            GenerateNext(buffer2);
            double maxDiff = double.MinValue;
            int maxi = 0;
            for (int i = 0; i < parameters.bufferLength; i++)
            {
                double diff = Math.Abs(buffer1[i] - buffer2[i]);
                if (diff > maxDiff)
                {
                    maxDiff = diff;
                    maxi = i;
                }
            }
            Console.WriteLine("{0:0.000}    {1}  {2:0.000}  {3}", maxDiff * (1 << 15) / (1 << nSineValueBits), buffer1[maxi], buffer2[maxi], maxi);
        }

        void Init()
        {
            parameters.fs = 48000;
            parameters.f = 1000;
            parameters.f0 = 100;
            parameters.f1 = 10000;
            parameters.nPeriods = 10;
            parameters.dF = 0.23;
            parameters.delay = 0;
            parameters.sineType = SineType.SineTyp;
            parameters.bufferLength = 1000000;
            parameters.level = 0x7fff;
            SetParameters();
        }

        void Reset()
        {
            double startPhase = parameters.f0 / beta * Math.Exp(beta * parameters.delay * parameters.fs);
            phi0 = (uint)(startPhase * Math.Pow(2, 32));
            r = (uint)(Math.Log(startPhase) / Math.Log(2));
            sigma = (ulong)((startPhase / (1 << (int)r) - 1) * ((ulong)1 << 63));
        }

        void SetParameters()
        {
            sineTable = GetSineTable(parameters.sineType);
            beta = parameters.dF / parameters.nPeriods * 2;
            parameters.T = Math.Log(parameters.f1 / parameters.f0) / beta;
            delta = (ulong)((Math.Exp(beta / parameters.fs) - 1) * ((ulong)1 << 63));
            msbd = (uint)(delta >> 32);
            lsbd = (uint)(delta & 0xffffffff);

            Reset();
        }

        void GenerateNextBuffer(int[] buffer)
        {
            uint i;

            for (i = 0; i < parameters.bufferLength; i++)
            {
                uint phi = 0;

                //                if (i==793440)
                phi = (uint)(((0x8000000000000000 + sigma) >> (31 - (int)r)) - this.phi0);
                uint phi0 = phi >> (32 - nTableLengthBits);
                int v1 = sineTable[phi0];
                int v2 = sineTable[phi0 + 1] - sineTable[phi0];
                uint dp = (uint)((phi - (phi0 << (32 - nTableLengthBits))) >> (nSineValueBits - nTableLengthBits + 1));
                int v4 = (int)(v2 * dp);
                bool p = (v4 & (1 << (31 - nSineValueBits - 1))) == 0;
                int v3 = (int)(v4 >> (31 - nSineValueBits));
                int v5 = p ? v3 : v3 + 1;
                int value = v1 + v5;
                buffer[i] = value;

                uint msbs = (uint)(sigma >> 32);
                uint lsbs = (uint)(sigma & 0xffffffff);

                ulong deltasigma = ((ulong)this.msbd * msbs + (((ulong)this.msbd * lsbs) >> 32) + (((ulong)msbs * this.lsbd) >> 32)) << 1;

                sigma = delta + sigma + deltasigma;

                if ((sigma & 0x8000000000000000) != 0)
                {
                    sigma = (sigma & 0x7fffffffffffffff) >> 1;
                    r++;
                }

            }
        }

        void GenerateNext(double[] buffer)
        {
            for (int i = 0; i < parameters.bufferLength; i++)
            {
                buffer[i] = ((1 << nSineValueBits) * Math.Sin(2 * Math.PI * parameters.f0 / beta * (Math.Exp(i * beta / parameters.fs) - 1)));
            }
        }

        int[] GetSineTable(SineType sineType)
        {
            switch (sineType)
            {
                case SineType.SineTyp:
                    return sine;
                case SineType.CosineTyp:
                    return cosine;
            }
            return sine;
        }


        int[] sine = new int[] {
                           0,
                           804,
                           1608,
                           2410,
                           3212,
                           4011,
                           4808,
                           5602,
                           6393,
                           7179,
                           7962,
                           8739,
                           9512,
                           10278,
                           11039,
                           11793,
                           12539,
                           13279,
                           14010,
                           14732,
                           15446,
                           16151,
                           16846,
                           17530,
                           18204,
                           18868,
                           19519,
                           20159,
                           20787,
                           21403,
                           22005,
                           22594,
                           23170,
                           23731,
                           24279,
                           24811,
                           25329,
                           25832,
                           26319,
                           26790,
                           27245,
                           27683,
                           28105,
                           28510,
                           28898,
                           29268,
                           29621,
                           29956,
                           30273,
                           30571,
                           30852,
                           31113,
                           31356,
                           31580,
                           31785,
                           31971,
                           32137,
                           32285,
                           32412,
                           32521,
                           32609,
                           32678,
                           32728,
                           32757,
                           32767,
                           32757,
                           32728,
                           32678,
                           32609,
                           32521,
                           32412,
                           32285,
                           32137,
                           31971,
                           31785,
                           31580,
                           31356,
                           31113,
                           30852,
                           30571,
                           30273,
                           29956,
                           29621,
                           29268,
                           28898,
                           28510,
                           28105,
                           27683,
                           27245,
                           26790,
                           26319,
                           25832,
                           25329,
                           24811,
                           24279,
                           23731,
                           23170,
                           22594,
                           22005,
                           21403,
                           20787,
                           20159,
                           19519,
                           18868,
                           18204,
                           17530,
                           16846,
                           16151,
                           15446,
                           14732,
                           14010,
                           13279,
                           12539,
                           11793,
                           11039,
                           10278,
                           9512,
                           8739,
                           7962,
                           7179,
                           6393,
                           5602,
                           4808,
                           4011,
                           3212,
                           2410,
                           1608,
                           804,
                           0,
                           -804,
                           -1608,
                           -2410,
                           -3212,
                           -4011,
                           -4808,
                           -5602,
                           -6393,
                           -7179,
                           -7962,
                           -8739,
                           -9512,
                           -10278,
                           -11039,
                           -11793,
                           -12539,
                           -13279,
                           -14010,
                           -14732,
                           -15446,
                           -16151,
                           -16846,
                           -17530,
                           -18204,
                           -18868,
                           -19519,
                           -20159,
                           -20787,
                           -21403,
                           -22005,
                           -22594,
                           -23170,
                           -23731,
                           -24279,
                           -24811,
                           -25329,
                           -25832,
                           -26319,
                           -26790,
                           -27245,
                           -27683,
                           -28105,
                           -28510,
                           -28898,
                           -29268,
                           -29621,
                           -29956,
                           -30273,
                           -30571,
                           -30852,
                           -31113,
                           -31356,
                           -31580,
                           -31785,
                           -31971,
                           -32137,
                           -32285,
                           -32412,
                           -32521,
                           -32609,
                           -32678,
                           -32728,
                           -32757,
                           -32767,
                           -32757,
                           -32728,
                           -32678,
                           -32609,
                           -32521,
                           -32412,
                           -32285,
                           -32137,
                           -31971,
                           -31785,
                           -31580,
                           -31356,
                           -31113,
                           -30852,
                           -30571,
                           -30273,
                           -29956,
                           -29621,
                           -29268,
                           -28898,
                           -28510,
                           -28105,
                           -27683,
                           -27245,
                           -26790,
                           -26319,
                           -25832,
                           -25329,
                           -24811,
                           -24279,
                           -23731,
                           -23170,
                           -22594,
                           -22005,
                           -21403,
                           -20787,
                           -20159,
                           -19519,
                           -18868,
                           -18204,
                           -17530,
                           -16846,
                           -16151,
                           -15446,
                           -14732,
                           -14010,
                           -13279,
                           -12539,
                           -11793,
                           -11039,
                           -10278,
                           -9512,
                           -8739,
                           -7962,
                           -7179,
                           -6393,
                           -5602,
                           -4808,
                           -4011,
                           -3212,
                           -2410,
                           -1608,
                           -804,
                           0
};

        int[] cosine = new int[] {
                             32767,
                             32757,
                             32728,
                             32678,
                             32609,
                             32521,
                             32412,
                             32285,
                             32137,
                             31971,
                             31785,
                             31580,
                             31356,
                             31113,
                             30852,
                             30571,
                             30273,
                             29956,
                             29621,
                             29268,
                             28898,
                             28510,
                             28105,
                             27683,
                             27245,
                             26790,
                             26319,
                             25832,
                             25329,
                             24811,
                             24279,
                             23731,
                             23170,
                             22594,
                             22005,
                             21403,
                             20787,
                             20159,
                             19519,
                             18868,
                             18204,
                             17530,
                             16846,
                             16151,
                             15446,
                             14732,
                             14010,
                             13279,
                             12539,
                             11793,
                             11039,
                             10278,
                             9512,
                             8739,
                             7962,
                             7179,
                             6393,
                             5602,
                             4808,
                             4011,
                             3212,
                             2410,
                             1608,
                             804,
                             0,
                             -804,
                             -1608,
                             -2410,
                             -3212,
                             -4011,
                             -4808,
                             -5602,
                             -6393,
                             -7179,
                             -7962,
                             -8739,
                             -9512,
                             -10278,
                             -11039,
                             -11793,
                             -12539,
                             -13279,
                             -14010,
                             -14732,
                             -15446,
                             -16151,
                             -16846,
                             -17530,
                             -18204,
                             -18868,
                             -19519,
                             -20159,
                             -20787,
                             -21403,
                             -22005,
                             -22594,
                             -23170,
                             -23731,
                             -24279,
                             -24811,
                             -25329,
                             -25832,
                             -26319,
                             -26790,
                             -27245,
                             -27683,
                             -28105,
                             -28510,
                             -28898,
                             -29268,
                             -29621,
                             -29956,
                             -30273,
                             -30571,
                             -30852,
                             -31113,
                             -31356,
                             -31580,
                             -31785,
                             -31971,
                             -32137,
                             -32285,
                             -32412,
                             -32521,
                             -32609,
                             -32678,
                             -32728,
                             -32757,
                             -32767,
                             -32757,
                             -32728,
                             -32678,
                             -32609,
                             -32521,
                             -32412,
                             -32285,
                             -32137,
                             -31971,
                             -31785,
                             -31580,
                             -31356,
                             -31113,
                             -30852,
                             -30571,
                             -30273,
                             -29956,
                             -29621,
                             -29268,
                             -28898,
                             -28510,
                             -28105,
                             -27683,
                             -27245,
                             -26790,
                             -26319,
                             -25832,
                             -25329,
                             -24811,
                             -24279,
                             -23731,
                             -23170,
                             -22594,
                             -22005,
                             -21403,
                             -20787,
                             -20159,
                             -19519,
                             -18868,
                             -18204,
                             -17530,
                             -16846,
                             -16151,
                             -15446,
                             -14732,
                             -14010,
                             -13279,
                             -12539,
                             -11793,
                             -11039,
                             -10278,
                             -9512,
                             -8739,
                             -7962,
                             -7179,
                             -6393,
                             -5602,
                             -4808,
                             -4011,
                             -3212,
                             -2410,
                             -1608,
                             -804,
                             0,
                             804,
                             1608,
                             2410,
                             3212,
                             4011,
                             4808,
                             5602,
                             6393,
                             7179,
                             7962,
                             8739,
                             9512,
                             10278,
                             11039,
                             11793,
                             12539,
                             13279,
                             14010,
                             14732,
                             15446,
                             16151,
                             16846,
                             17530,
                             18204,
                             18868,
                             19519,
                             20159,
                             20787,
                             21403,
                             22005,
                             22594,
                             23170,
                             23731,
                             24279,
                             24811,
                             25329,
                             25832,
                             26319,
                             26790,
                             27245,
                             27683,
                             28105,
                             28510,
                             28898,
                             29268,
                             29621,
                             29956,
                             30273,
                             30571,
                             30852,
                             31113,
                             31356,
                             31580,
                             31785,
                             31971,
                             32137,
                             32285,
                             32412,
                             32521,
                             32609,
                             32678,
                             32728,
                             32757,
                             32767
};

    }
}
