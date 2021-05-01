using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int[] points;

        void RunDistance()
        {
            nSources = 4;
            nLayer = 3;
            nRow = 32;
            nResults = 8;

            points = new int[nSources];

            AllocateNN();
            InitNN();
            while (true)
            {
                LearnNN(100, LearnVectorDistance);
                TestDistance();
            }

        }

        private void TestDistance()
        {
            int nTest = 100;
            int nError=0;
            double error = 0;
            for (int k = 0; k < nTest; k++)
            {
                GeneratePoints(points);
                for (int i = 0; i < nSources; i++)
                    sources[i].output = points[i];

                terminal.SetExpected(points);

                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();

                error = 0;
                int[] exp = points;
                int ln = 1;
                int le = 0;
                while (ln < exp.Length)
                {
                    ln <<= 1;
                    le++;
                }
                for (int i = 0; i < nResults; i++)
                {
                    int j = i % le;
                    int k1 = i / le;
                    int e = (exp[k1] & (1 << j)) > 0 ? 1 : 0;
                    error = Math.Abs(terminal.Y[i] - e);
                    if (error > 0.3)
                        nError++;
                    //Console.Write("{0,10:0.000}", terminal.Y[i]);
                    //if (i % le == le-1)
                    //{
                    //    Console.WriteLine("{0,10:0}", exp[k1]);
                    //}
                }
            }
            Console.WriteLine("{0}   {1}", nError, nTest * nResults);
        }

        private void LearnVectorDistance(bool testMode)
        {

            GeneratePoints(points);
            for (int i = 0; i < nSources;i++ )
                sources[i].output = points[i];

            terminal.SetExpected(points);
        }

        void GeneratePoints(int[]points)
        {
            for (int i = 0; i < nSources; i++)
                points[i] = i;

            for (int i = 0; i < 100; i++)
            {
                int rnd1 = (int)(nSources * random.RandomDouble());
                int rnd2 = (int)(nSources * random.RandomDouble());
                int temp = points[rnd1];
                points[rnd1] = points[rnd2];
                points[rnd2] = temp;
            }
        }
    }
}