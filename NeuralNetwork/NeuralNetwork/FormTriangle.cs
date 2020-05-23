using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        void RunFormTriangle()
        {
            nSources = 3;
            nLayer = 3;
            nRow = 8;
            nResults = 1;

            AllocateNN();
            InitNN();
            while (true)
            {
                LearnNN(10000, LearnVectorFormTriangle);
                TestFormTriangle();
            }

        }

        private void TestFormTriangle()
        {
            int nTest = 100;

            int nError = 0;

            for (int k = 0; k < nTest; k++)
            {
                for (int j = 0; j < nSources; j++)
                    sources[j].output = 100 * random.RandomDouble();

                double max = Math.Max(sources[0].output, Math.Max(sources[1].output, sources[2].output));
                double sum = sources[0].output + sources[1].output + sources[2].output;
                double diff = sum - 2 * max;

                int expected = diff > 0 ? 0 : 1;

                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();

                double C1 = Math.Pow(terminal.Y[0] - (expected == 0 ? 1 : 0), 2);
                int lay = 1;
                int row = 5;
                int inpRow = 7;
                nodes[lay][row].deltaW[inpRow]=0;
                double del = 0.000001;

                terminal.SetExpected(expected);
                terminal.Update();
                for (int i = nLayer - 1; i >= 0; i--)
                    for (int j = 0; j < nodes[i].Length; j++)
                        nodes[i][j].Update();

                double dcdw = nodes[lay][row].deltaW[inpRow];
                nodes[lay][row].W[inpRow] += del;

                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();
                
                double C2 = Math.Pow(terminal.Y[0] - (expected == 0 ? 1 : 0), 2);
                double dcdwa = (C2 - C1) / del;
                
                int found = terminal.Y[0] > 0.5 ? 0 : 1;

                for (int i = 0; i < terminal.nW; i++)
                    Console.Write("{0,8:0.000}", terminal.Y[i]);

                Console.Write("{0,8}{1,6}{2,6}", expected == found, expected, found);
                for (int i = 0; i < sources.Length; i++)
                    Console.Write("{0,8:0.0}", sources[i].output);
                if (expected != found)
                    Console.Write("{0,8:0.0}", 100 * diff / Math.Max(sources[0].output, Math.Max(sources[1].output, sources[2].output)));

                Console.WriteLine();
                //Console.WriteLine(Math.Pow(terminal.Y[0] - (expected == 0 ? 1 : 0), 2) + Math.Pow(terminal.Y[1] - (expected == 1 ? 1 : 0), 2));

                if (expected != found)
                    nError++;
            }
            Console.WriteLine("Error rate: {0:0.0}", 100.0 * nError / nTest);
        }

        private void LearnVectorFormTriangle(bool testMode)
        {
            for (int j = 0; j < nSources; j++)
                sources[j].output = 100 * random.RandomDouble();

            double max = Math.Max(sources[0].output, Math.Max(sources[1].output, sources[2].output));
            double sum = sources[0].output + sources[1].output + sources[2].output;
            double diff = sum - 2 * max;

            terminal.SetExpected(diff > 0 ? 0 : 1);
        }

    }
}
