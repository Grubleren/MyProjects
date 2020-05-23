using System;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace Simplex
{
    public partial class Form1 : Form
    {
        int count;

        int noRows;
        int noColumns;
        int rightSideIndex;
        int noArtificials;

        double[][] tableau;
        double[] zFunction;

        double[] wFunction;

        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //GenerateExample1();
            //GenerateExample2();
            //GenerateExample3();
            GenerateExample4();

            bool found;

            if (PhaseOne())
            {
                found = PhaseTwo();
            }

            PrintTableau();
        }

        private void GenerateExample1()
        {
            noRows = 3;
            noColumns = 6;
            noArtificials = 1;
            rightSideIndex = noArtificials + noColumns - 1;

            tableau = new double[noRows][];
            for (int i = 0; i < noRows; i++)
                tableau[i] = new double[noArtificials + noColumns];

            zFunction = new double[noArtificials + noColumns];

            wFunction = new double[noArtificials + noColumns];

            tableau[0][noArtificials] = -1;
            tableau[0][noArtificials + 1] = 0;
            tableau[0][noArtificials + 2] = 0;
            tableau[0][noArtificials + 3] = 1;
            tableau[0][noArtificials + 4] = 1;
            tableau[0][noArtificials + 5] = 1;

            tableau[1][noArtificials] = 0;
            tableau[1][noArtificials + 1] = 1;
            tableau[1][noArtificials + 2] = 0;
            tableau[1][noArtificials + 3] = -1;
            tableau[1][noArtificials + 4] = 1;
            tableau[1][noArtificials + 5] = 1;

            tableau[2][noArtificials] = 0;
            tableau[2][noArtificials + 1] = 0;
            tableau[2][noArtificials + 2] = 1;
            tableau[2][noArtificials + 3] = 3;
            tableau[2][noArtificials + 4] = -1;
            tableau[2][noArtificials + 5] = 3;

            zFunction[noArtificials] = 0;
            zFunction[noArtificials + 1] = 0;
            zFunction[noArtificials + 2] = 0;
            zFunction[noArtificials + 3] = -1;
            zFunction[noArtificials + 4] = -1;
            zFunction[noArtificials + 5] = 0;

            for (int i = 0; i < noRows; i++)
            {
                for (int j = noArtificials; j < noArtificials + noColumns; j++)
                {
                    wFunction[j] -= tableau[i][j];
                }
            }

            for (int i = 0; i < noRows; i++)
            {
                for (int j = 0; j < noArtificials; j++)
                {
                    if (i == j)
                        tableau[i][j] = 1;
                }
            }
        }

        private void GenerateExample2()
        {
            noRows = 2;
            noColumns = 5;
            noArtificials = 2;
            rightSideIndex = noArtificials + noColumns - 1;

            tableau = new double[noRows][];
            for (int i = 0; i < noRows; i++)
                tableau[i] = new double[noArtificials + noColumns];

            zFunction = new double[noArtificials + noColumns];

            wFunction = new double[noArtificials + noColumns];

            tableau[0][noArtificials] = -1;
            tableau[0][noArtificials + 1] = 0;
            tableau[0][noArtificials + 2] = -1;
            tableau[0][noArtificials + 3] = 1;
            tableau[0][noArtificials + 4] = 1;

            tableau[1][noArtificials] = 0;
            tableau[1][noArtificials + 1] = -1;
            tableau[1][noArtificials + 2] = 0.5;
            tableau[1][noArtificials + 3] = -1;
            tableau[1][noArtificials + 4] = 0.5;

            zFunction[noArtificials] = 0;
            zFunction[noArtificials + 1] = 0;
            zFunction[noArtificials + 2] = 0;
            zFunction[noArtificials + 3] = -1;
            zFunction[noArtificials + 4] = -1;

            for (int i = 0; i < noRows; i++)
            {
                for (int j = noArtificials; j < noArtificials + noColumns; j++)
                {
                    wFunction[j] -= tableau[i][j];
                }
            }

            for (int i = 0; i < noRows; i++)
            {
                for (int j = 0; j < noArtificials; j++)
                {
                    if (i == j)
                        tableau[i][j] = 1;
                }
            }
        }

        private void GenerateExample3()
        {
            noRows = 100;
            noColumns = 500;
            noArtificials = 100;
            rightSideIndex = noArtificials + noColumns - 1;

            tableau = new double[noRows][];
            for (int i = 0; i < noRows; i++)
                tableau[i] = new double[noArtificials + noColumns];

            zFunction = new double[noArtificials + noColumns];

            wFunction = new double[noArtificials + noColumns];

            for (int i = 0; i < noRows; i++)
            {
                for (int j = noArtificials; j < rightSideIndex; j++)
                {
                    tableau[i][j] = 20 * (random.NextDouble() - 0.5);
                }
                tableau[i][rightSideIndex] = 10;
            }

            for (int j = noArtificials; j <= rightSideIndex; j++)
            {
                zFunction[j] = 20 * (random.NextDouble());
            }

            for (int i = 0; i < noRows; i++)
            {
                for (int j = noArtificials; j < noArtificials + noColumns; j++)
                {
                    wFunction[j] -= tableau[i][j];
                }
            }

            for (int i = 0; i < noRows; i++)
            {
                for (int j = 0; j < noArtificials; j++)
                {
                    if (i == j)
                        tableau[i][j] = 1;
                }
            }
        }

        private void GenerateExample4()
        {
            int noCoef = 4;
            int noSamples = 20;

            int noSlags = 2 * noSamples;
            noRows = noSlags + 2;
            noColumns = noSlags + 2 * noCoef + 1 + 1;
            noArtificials = noRows;

            rightSideIndex = noArtificials + noColumns - 1;

            tableau = new double[noRows][];
            for (int i = 0; i < noRows; i++)
                tableau[i] = new double[noArtificials + noColumns];

            zFunction = new double[noArtificials + noColumns];

            wFunction = new double[noArtificials + noColumns];

            // Artificial base
            for (int i = 0; i < noArtificials; i++)
            {
                tableau[i][i] = 1;
            }

            // Constraints |P(x)| < z
            for (int i = 0; i < noSamples; i++)
            {
                // Slacks
                tableau[i][noArtificials + i] = -1;
                tableau[noSamples + i][noArtificials + noSamples + i] = 1;
                for (int j = 0; j < noCoef; j++)
                {
                    double alpha = -Math.Pow(-1 + 2.0 / noSamples * i, j + 1);
                    // Alphas
                    tableau[i][noArtificials + noSlags + j] = alpha;
                    tableau[i][noArtificials + noSlags + noCoef + j] = -alpha;
                   
                    tableau[noSamples + i][noArtificials + noSlags + j] = alpha;
                    tableau[noSamples + i][noArtificials + noSlags + noCoef + j] = -alpha;
                }
                // z
                tableau[i][rightSideIndex - 1] = 1;
                tableau[noSamples + i][rightSideIndex - 1] = -1;
                // betas
                tableau[i][rightSideIndex] = 1;
                tableau[noSamples + i][rightSideIndex] = 1;
            }

            // Constraints P(-1) = 0, P(1) = 0, a0 = 1
            for (int j = 0; j < noCoef; j++)
            {
                tableau[noSlags][noArtificials + noSlags + j] = -Math.Pow(-1, j + 1);
                tableau[noSlags][noArtificials + noSlags + noCoef + j] = Math.Pow(-1, j + 1);
                tableau[noSlags + 1][noArtificials + noSlags + j] = -1;
                tableau[noSlags + 1][noArtificials + noSlags + noCoef + j] = 1;
            }
            tableau[noSlags][rightSideIndex] = 1;
            tableau[noSlags + 1][rightSideIndex] = 1;

            // Object function
            zFunction[noArtificials + noSlags + 2 * noCoef] = 1;

            // w object function
            for (int i = 0; i < noRows; i++)
            {
                for (int j = 0; j < noColumns; j++)
                {
                    wFunction[j + noArtificials] -= tableau[i][j + noArtificials];
                }
            }

            if (File.Exists("C:/Tab.txt"))
                File.Delete("C:/Tab.txt");
            PrintTableau();
        }

        private bool PhaseOne()
        {
            int incommingBasis;
            int outgoingBasis;

            count = 0;
            while (true)
            {

                incommingBasis = FindIncommingBasis(0, wFunction);
                if (incommingBasis < 0)
                {
                    if (Math.Abs(wFunction[rightSideIndex]) < 0.00000001)
                        return true;
                    else
                        return false;
                }

                outgoingBasis = FindOutgoingBasis(incommingBasis);
                if (outgoingBasis < 0)
                    return false;

                Pivoting(incommingBasis, outgoingBasis, 0);
                count++;
            }
        }

        private bool PhaseTwo()
        {
            int incommingBasis;
            int outgoingBasis;
            count = 0;
            while (true)
            {
                incommingBasis = FindIncommingBasis(noArtificials, zFunction);
                if (incommingBasis < 0)
                    return true;

                outgoingBasis = FindOutgoingBasis(incommingBasis);
                if (outgoingBasis < 0)
                    return false;

                Pivoting(incommingBasis, outgoingBasis, noArtificials);
                count++;
            }
        }

        private int FindIncommingBasis(int startIndex, double[] objectFunction)
        {
            int incommingBasis = -1;

            for (int i = startIndex; i < rightSideIndex; i++)
            {
                if (objectFunction[i] < 0)
                {
                    incommingBasis = i;
                    break;
                }
            }
            return incommingBasis;
        }

        private int FindOutgoingBasis(int incommingBasis)
        {
            int outgoingBasis = -1;

            double ratio;

            double min = double.MaxValue;

            for (int i = 0; i < noRows; i++)
            {
                if (tableau[i][incommingBasis] > 0)
                {
                    ratio = tableau[i][rightSideIndex] / tableau[i][incommingBasis];
                    if (ratio < min)
                    {
                        min = ratio;
                        outgoingBasis = i;
                    }
                }
            }

            return outgoingBasis;

        }

        private void Pivoting(int incomingBasis, int outgoingBasis, int startIndex)
        {
            double temp = tableau[outgoingBasis][incomingBasis];
            for (int i = startIndex; i <= rightSideIndex; i++)
            {
                tableau[outgoingBasis][i] /= temp;
            }

            for (int j = 0; j < noRows; j++)
            {
                if (j != outgoingBasis)
                {
                    temp = tableau[j][incomingBasis];
                    for (int i = 0; i <= rightSideIndex; i++)
                    {
                        {
                            tableau[j][i] -= tableau[outgoingBasis][i] * temp;
                            if (Math.Abs(tableau[j][i]) < 0.00000001)
                                tableau[j][i] = 0;
                        }
                    }
                }
            }

            temp = zFunction[incomingBasis];
            for (int i = startIndex; i <= rightSideIndex; i++)
            {
                zFunction[i] -= tableau[outgoingBasis][i] * temp;
                if (Math.Abs(zFunction[i]) < 0.00000001)
                    zFunction[i] = 0;
            }

            if (startIndex == 0)
            {
                temp = wFunction[incomingBasis];
                for (int i = 0; i <= rightSideIndex; i++)
                {
                    wFunction[i] -= tableau[outgoingBasis][i] * temp;
                    if (Math.Abs(wFunction[i]) < 0.00000001)
                        wFunction[i] = 0;
                }
            }
            PrintTableau();
        }

        private void PrintTableau()
        {
            StreamWriter writer = new StreamWriter("C:/Tab.txt", true);

            for (int i = 0; i < tableau.Length; i++)
            {
                for (int j = 0; j < tableau[0].Length; j++)
                    writer.Write(string.Format("{0,10:f2}", tableau[i][j]));

                writer.WriteLine();
            }
            writer.WriteLine(); 
            writer.Close();

        }

    }
}
