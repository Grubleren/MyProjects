using System;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;

namespace JH.Applications
{
    public partial class QP
    {
        int count;

        int noRows;
        int noColumns;
        int rightSideIndex;

        double[][] tableau;
        double[] zFunction;

        double[] wFunction;
        int noRealVariables;
        int noSlagVariabels;
        int[] basis;
        Random random = new Random(2730);
        double err = 1e-5;

        public void Solve(double[,] Q, double[] c, double[,] A, double[] b, out double[] x, out double[] my, ref string how)
        {
            how = "not ok";
            x = new double[Q.GetLength(1)];
            my = new double[A.GetLength(0)];

            int noConstraints = Q.GetLength(0) + A.GetLength(0);
            int noVariables = (Q.GetLength(1) + A.GetLength(0)) * 2 + noConstraints;
            noRows = noConstraints;
            noColumns = noVariables + 1;
            noRealVariables = Q.GetLength(1);
            noSlagVariabels = A.GetLength(0);

            rightSideIndex = noColumns - 1;
            basis = new int[noConstraints];
            for (int  i=0; i < noConstraints; i++)
                basis[i] = 2 * (noRealVariables + noSlagVariabels) + i;
            zFunction = new double[noVariables + 1];
            wFunction = new double[noVariables + 1];
            tableau = new double[noRows][];
            for (int i = 0; i < noRows; i++)
                tableau[i] = new double[noVariables + 1];

            for (int i = 0; i < Q.GetLength(0); i++)
            {
                for (int j = 0; j < Q.GetLength(1); j++)
                {
                    tableau[i][j] = Q[i, j];
                }
            }
            for (int i = 0; i < A.GetLength(1); i++)
            {
                for (int j = 0; j < A.GetLength(0); j++)
                {
                    tableau[i][j + noRealVariables] = A[j, i];
                }
            }
            for (int i = 0; i < Q.GetLength(0); i++)
            {
                tableau[i][noRealVariables + A.GetLength(0) + i] = -1;
            }
            for (int i = 0; i < Q.GetLength(0); i++)
            {
                tableau[i][rightSideIndex] = -c[i];
            }
            for (int i = 0; i < A.GetLength(0); i++)
            {
                for (int j = 0; j < A.GetLength(1); j++)
                {
                    tableau[i + Q.GetLength(0)][j] = A[i, j];
                }
            }
            for (int i = 0; i < A.GetLength(0); i++)
            {
                tableau[i + Q.GetLength(0)][noRealVariables + A.GetLength(0) + noRealVariables + i] = 1;
            }
            for (int i = 0; i < A.GetLength(0); i++)
            {
                tableau[i + Q.GetLength(0)][rightSideIndex] = b[i];
            }

            for (int i = 0; i < noRows; i++)
            {
                if (tableau[i][rightSideIndex] < 0)
                    for (int j = 0; j < tableau[0].Length; j++)
                        tableau[i][j] *= -1;
            }


            for (int i = 0; i < noRows; i++)
            {
                for (int j = 0; j < 2 * (noRealVariables + noSlagVariabels); j++)
                {
                    wFunction[j] -= tableau[i][j];
                }
                wFunction[rightSideIndex] -= tableau[i][rightSideIndex];
            }

            for (int i = 0; i < noRows; i++)
            {
                tableau[i][noRealVariables + A.GetLength(0) + noRealVariables + A.GetLength(0) + i] = 1;
            }

            PrintTableau();

            PhaseOne(ref how);

            for (int i = 0; i < basis.Length; i++)
            {
                    if (basis[i] < x.Length)
                        x[basis[i]] = tableau[i][rightSideIndex];
                }
            

            for (int i = 0; i < basis.Length; i++)
            {
                    if (basis[i] >= x.Length && basis[i] < x.Length+my.Length)
                        my[basis[i]-x.Length] = tableau[i][rightSideIndex];
                }


        }

        struct Pair
        {
            public int index;
            public double value;
        }

        int Compair(Pair p1, Pair p2)
        {
            if (p1.value == p2.value)
                return 0;
            return p1.value > p2.value ? 1 : -1;

        }

        int Complementary(int index)
        {
            if (index < noRealVariables + noSlagVariabels)
                return index + noRealVariables + noSlagVariabels;

            if (index < 2 * (noRealVariables + noSlagVariabels))
                return index - noRealVariables - noSlagVariabels;

            return -1;

        }

        private bool PhaseOne(ref string how)
        {
            count = 0;
            while (true)
            {
                PrintTableau();
                int incommingBasis = -1;
                int pivotRow = -1;

                List<Pair> listIn = FindIncommingBasis(noRows, wFunction);
                listIn.Sort(Compair);
                bool found = false;
                foreach (Pair incomming in listIn)
                {
                    incommingBasis = incomming.index;
                    int complementary = Complementary(incommingBasis);
                    bool inBasis = false;
                    foreach (int i in basis)
                        if (i == complementary)
                        {
                            inBasis = true;
                            break;
                        }
        
                    List<Pair> listRows = FindPivotRows(incomming.index);
                    listRows.Sort(Compair);

                    foreach (Pair row in listRows)
                    {
                        pivotRow = row.index;
                        if (!inBasis || basis[pivotRow] == complementary)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (found)
                        break;
                }

                if (listIn.Count == 0)
                {
                    if (Math.Abs(wFunction[rightSideIndex]) < err)
                    {
                        how = "ok";
                        return true;
                    }
                    else
                        return false;
                }

                if (pivotRow < 0)
                    return false;

                Pivoting(incommingBasis, pivotRow);
                basis[pivotRow] = incommingBasis;
                count++;
                //PrintTableau();
            }
        }

        private List<Pair> FindIncommingBasis(int endIndex, double[] objectFunction)
        {
            List<Pair> list = new List<Pair>();

            for (int i = 0; i < rightSideIndex - endIndex; i++)
            {
                if (objectFunction[i] < 0)
                {
                    Pair p = new Pair();
                    p.index = i;
                    p.value = objectFunction[i];
                    list.Add(p);
                }
            }
            return list;
        }

        private List<Pair> FindPivotRows(int incommingBasis)
        {
            List<Pair> list = new List<Pair>();
            for (int i = 0; i < noRows; i++)
            {
                if (tableau[i][incommingBasis] > 0)
                {
                    Pair p = new Pair();
                    p.index = i;
                    p.value = tableau[i][rightSideIndex] / tableau[i][incommingBasis];
                    list.Add(p);
                }
            }

            return list;
        }

        private void Pivoting(int incomingBasis, int pivotRow)
        {
            double temp = tableau[pivotRow][incomingBasis];
            for (int i = 0; i <= rightSideIndex; i++)
            {
                tableau[pivotRow][i] /= temp;
            }

            for (int j = 0; j < noRows; j++)
            {
                if (j != pivotRow)
                {
                    temp = tableau[j][incomingBasis];
                    for (int i = 0; i <= rightSideIndex; i++)
                    {
                        {
                            tableau[j][i] -= tableau[pivotRow][i] * temp;
                            if (Math.Abs(tableau[j][i]) < err)
                                tableau[j][i] = 0;
                        }
                    }
                }
            }

                temp = wFunction[incomingBasis];
                for (int i = 0; i <= rightSideIndex; i++)
                {
                    wFunction[i] -= tableau[pivotRow][i] * temp;
                    if (Math.Abs(wFunction[i]) < err)
                        wFunction[i] = 0;
                }

            PrintTableau();
        }

        private void PrintTableau()
        {
            StreamWriter writer = new StreamWriter("C:/users/jhee/Tab.txt", false);

            for (int i = 0; i < tableau.Length; i++)
            {
                for (int j = 0; j < tableau[0].Length; j++)
                    writer.Write(string.Format("{0,10:f2}", tableau[i][j]));

                writer.WriteLine();
            }
            writer.WriteLine();
            for (int j = 0; j < tableau[0].Length; j++)
                writer.Write(string.Format("{0,10:f2}", wFunction[j]));

            writer.WriteLine();
            writer.Close();

        }
    }
}
