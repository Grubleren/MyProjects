using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int nTestThirdOctave;
        int nThirdOctave = 43;
        Test[,] testThirdOctave;
        int N = 48000;
        int fs = 48000;

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();


        }

        void Go()
        {
            GenerateTestsThirdOctave();
            double[] input = new double[N];
            double[] output = new double[N];

            for (int i = 0; i < nThirdOctave; i++)
            {
                if (i <= 25)
                    fs = 2000;
                else
                    fs = 48000;
                CPBFilterBank cpb = new CPBFilterBank(OctaveFilterType.ThirdOctave, 1, 16000, fs);
                cpb.Init();
                double fc = 1000 * Math.Pow(2, (double)(i - 30) / 3);
                input = new double[(int)((double)fs / fc * 10)];
                cpb.Input = input;
                output = cpb.filters[i].Output;
                double phase = Math.PI * 2 / fs * fc;
                double rms = 0;
                double rmsPrev = 0;
                double diff = 1000;
                int c = 0;
                int m = 0;
                while (Math.Abs(diff) > 0.05 && m < 1000)
                {
                    rmsPrev = rms;
                    for (int k = 0; k < input.Length; k++)
                    {
                        input[k] = Math.Sin(phase * c);
                        c++;
                    }
                    cpb.Compute();
                    Detector(output, ref rms);
                    diff = rms - rmsPrev;
                    rmsPrev = rms;

                    m++;
                }
                rms = -rms - 10 * Math.Log10(2);
                if (Math.Abs(rms)< 0.05)
                    Console.WriteLine("PASSED i {2}  fc {3:0.###}  rms {0:0.###}  m {1}", rms, m, i, fc);
                else 
                Console.WriteLine("FAILED i {2}  fc {3:0.###}  rms {0:0.###}  m {1}", rms, m, i,fc);
                for (int j = 0; j < nTestThirdOctave; j++)
                {
                    input = new double[(int)((double)fs / testThirdOctave[i, j].frequency * 10)];
                    cpb.Input = input;
                    output = cpb.filters[i].Output;
                    phase = Math.PI * 2 / fs * testThirdOctave[i, j].frequency;
                    rms = 0;
                    rmsPrev = 0;
                    diff = 1000;
                    c = 0;
                    m = 0;
                    while (Math.Abs(diff) > 0.05 && m < 100)
                    {
                        for (int k = 0; k < input.Length; k++)
                        {
                            input[k] = Math.Sin(phase * c);
                            c++;
                        }
                        cpb.Compute();
                        Detector(output, ref rms);
                        diff = rms - rmsPrev;
                        rmsPrev = rms;
                        m++;
                    }
                    rms = -rms - 10 * Math.Log10(2);
                    if (testThirdOctave[i, j].frequency > 20000 && fs == 48000 || testThirdOctave[i, j].frequency > 833 && fs == 2000 )
                        rms = 80;
                    if (rms > testThirdOctave[i, j].upperLimit && rms < testThirdOctave[i, j].lowerLimit)
                        Console.WriteLine("PASSED i {2}  upper {3:0.###} rms {0:0.###}  lower {4:0.###}  m {1}", rms, m, i, testThirdOctave[i, j].upperLimit, testThirdOctave[i, j].lowerLimit );
                    else
                        Console.WriteLine("FAILED i {2}  upper {3:0.###} rms {0:0.###}  lower {4:0.###}  m {1}", rms, m, i, testThirdOctave[i, j].upperLimit, testThirdOctave[i, j].lowerLimit);
                }
            }
        }

        void Detector(double[] output, ref double rms)
        {
            double r = 0;

            for (int i = 0; i < output.Length; i++)
            {
                r += output[i] * output[i]*(1-Math.Cos(2*Math.PI/output.Length*i));
            }
            r /= output.Length;
            rms = 10 * Math.Log10(r);

        }
        void GenerateTestsThirdOctave()
        {
            double[,] test = new double[,] { { 1000, -0.15, 0.15 }, { 1026.76, -0.15, 0.2 }, { 1055.94, -0.15, 0.4 }, { 1087.76, -0.15, 1.1 }, { 1122.46, -0.15, 4.5 }, { 1295.65, 18, 1000 }, { 1886.945, 42.5, 1000 }, { 3069.55, 62, 1000 }, { 5434.74, 75, 1000 }, { 973.94, -0.15, 0.2 }, { 947.02, -0.15, 0.4 }, { 919.32, -0.15, 1.1 }, { 890.90, -0.15, 4.5 }, { 771.81, 18, 1000 }, { 529.96, 42.5, 1000 }, { 325.78, 62, 1000 }, { 184, 75, 1000 } };
            nTestThirdOctave = test.GetLength(0);
            testThirdOctave = new Test[nThirdOctave, nTestThirdOctave];
            for (int i = 0; i < nThirdOctave; i++)
                for (int j = 0; j < nTestThirdOctave; j++)
                {
                    testThirdOctave[i, j] = new Test();
                    testThirdOctave[i, j].frequency = test[j, 0] * Math.Pow(2, (double)(i - 30) / 3);
                    testThirdOctave[i, j].upperLimit = test[j, 1];
                    testThirdOctave[i, j].lowerLimit = test[j, 2];
                }
        }
        class Test
        {
            public double frequency;
            public double upperLimit;
            public double lowerLimit;

        }
    }
}
