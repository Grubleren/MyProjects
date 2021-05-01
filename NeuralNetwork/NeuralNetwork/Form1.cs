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
        Bitmap bitmap;

        JH.Applications.Random random;

        int nSources;
        int nLayer;
        int nRow;
        int nResults;

        Source[] sources;
        Node[][] nodes;
        Terminal terminal;

        int loopCount;

        delegate void LearnVector(bool testMode);

        public Form1()
        {
            InitializeComponent();
            random = new JH.Applications.Random();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(RunDistance));
            thread.Start();
        }

        void AllocateNN()
        {
            sources = new Source[nSources];

            nodes = new Node[nLayer][];

            terminal = new Terminal(nResults);

            for (int j = 0; j < nSources; j++)
                sources[j] = new Source(j);

            for (int i = 0; i < nLayer - 1; i++)
                nodes[i] = new Node[nRow];

            nodes[nLayer - 1] = new Node[nResults];

            for (int j = 0; j < nodes[0].Length; j++)
                nodes[0][j] = new Node(0, j, nSources);

            for (int i = 1; i < nLayer; i++)
                for (int j = 0; j < nodes[i].Length; j++)
                    nodes[i][j] = new Node(i, j, nRow);

        }

        private void InitNN()
        {
            // connect layers
            for (int j = 0; j < nodes[0].Length; j++)
                for (int k = 0; k < sources.Length; k++)
                {
                    nodes[0][j].inputNodes[k] = sources[k];
                }

            for (int i = 1; i < nLayer; i++)
                for (int j = 0; j < nodes[i].Length; j++)
                    for (int k = 0; k < nodes[i][j].nW; k++)
                    {
                        nodes[i][j].inputNodes[k] = nodes[i - 1][k];
                    }

            for (int k = 0; k < terminal.nW; k++)
                terminal.inputNodes[k] = nodes[nLayer - 1][k];

            // init weights and bias
            for (int i = 0; i < nLayer; i++)
                for (int j = 0; j < nodes[i].Length; j++)
                {
                    nodes[i][j].B = 1 * (random.RandomGauss());
                    for (int k = 0; k < nodes[i][j].nW; k++)
                    {
                        nodes[i][j].W[k] = 0.01 * (random.RandomGauss());
                    }
                }
        }

        private void LearnNN(int nLoop, LearnVector learnvector)
        {
            int nAvg = 60000 / nLoop;
            double learningRate = 1;

            for (int m = 0; m < nLoop; m++)
            {
                for (int l = 0; l < nAvg; l++)
                {
                    learnvector(false);  // not a test

                    // Process
                    for (int i = 0; i < nLayer; i++)
                        for (int j = 0; j < nodes[i].Length; j++)
                            nodes[i][j].Process();
                    terminal.Process();

                    //for (int i = 0; i < 10; i++)
                    //    Console.Write("{0,8:0.000}", nodes[1][i].W[18]);
                    //Console.WriteLine(nodes[1][5].output);
                    // Update
                    terminal.Update();
                    for (int i = nLayer - 1; i >= 0; i--)
                        for (int j = 0; j < nodes[i].Length; j++)
                            nodes[i][j].Update();
                }
                double mx = double.MinValue;
                for (int i = 0; i < nLayer; i++)
                {
                    // Update weight and bias
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].B -= nodes[i][j].deltaB / nAvg * learningRate;
                        double l = Math.Abs(nodes[1][0].deltaW[0] / nAvg);
                        if (l > mx)
                            mx = l;
                        for (int k = 0; k < nodes[i][j].nW; k++)
                        {
                            nodes[i][j].W[k] -= nodes[i][j].deltaW[k] / nAvg * learningRate;
                        }
                    }

                    // clear gradients
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].deltaB = 0;
                        for (int k = 0; k < nodes[i][j].nW; k++)
                            nodes[i][j].deltaW[k] = 0;
                    }
                }
                loopCount++;
            }
        }

    }
}