using System;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Generic;
using JH.Applications;

namespace MagicSquare
{
    public partial class Form1 : Form
    {
        AlgorithmX algorithmX;
        int nSolutions = 0;
        int N;
        int count;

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
            algorithmX = new AlgorithmX();
            algorithmX.callBack = CallBack;
            Node head = new Node(-1, -1);
            head.name = "head";
            algorithmX.CreateHeaders(head, 86, 16);

            Console.WriteLine("Tableau");
            N = 16;
            int P = N * (N + 1) / 2 / 4;
            count = 0;
            for (int i = 1; i < N + 1; i++)
                for (int j = i + 1; j < N + 1; j++)
                    for (int k = j + 1; k < N + 1; k++)
                        for (int l = k + 1; l < N + 1; l++)
                            if (i + j + k + l == P)
                            {
                                algorithmX.InsertNode(count, i - 1);
                                algorithmX.InsertNode(count, j - 1);
                                algorithmX.InsertNode(count, k - 1);
                                algorithmX.InsertNode(count, l - 1);
                                Console.WriteLine("{0,3}{1,3}{2,3}{3,3}", i, j, k, l);
                                count++;
                            }

            Console.WriteLine("Magic square");
            count = 0;

            algorithmX.Init();
            bool result = algorithmX.Search();
        }

        void CallBack(int index, bool found)
        {
            if (found)
                nSolutions++;
            else
                nSolutions--;
            List<int>[] square = new List<int>[4];
            for (int i = 0; i < 4; i++)
                square[i] = new List<int>();
            if (algorithmX.result.Count == 4)
            {
                for (int i = 0; i < 4; i++)
                {
                    int k = 0;
                    for (int j = 0; j < N; j++)
//                        if (tableau[algorithmX.result[i], j] != null)
                        {
                            square[i].Add(j + 1);
                            k++;
                        }
                }
                PermuteColumns(0, 0, 3, square);
            }
        }

        void PermuteColumns(int row, int l, int r, List<int>[] square)
        {
            int i;
            if (l == r)
            {
                if (row < 3)
                    PermuteColumns(row + 1, 0, 3, square);
                if (CheckSolution(square))
                {
                    for (int j = 0; j < 4; j++)
                        Console.WriteLine("{0,3}{1,3}{2,3}{3,3}", square[j][0], square[j][1], square[j][2], square[j][3]);
                    Console.WriteLine();
                    count++;
                }
            }
            else
            {
                for (i = l; i <= r; i++)
                {
                    swap(square[row], l, i);
                    PermuteColumns(row, l + 1, r, square);
                    swap(square[row], l, i);
                }
            }
        }
        void swap(List<int> square, int i, int j)
        {
            int temp = square[i];
            square[i] = square[j];
            square[j] = temp;
        }
        bool CheckSolution(List<int>[] square)
        {
            int sum;
            for (int i = 0; i < 4; i++)
            {
                sum = 0;
                for (int j = 0; j < 4; j++)
                    sum += square[j][i];
                if (sum != 34)
                    return false;
            }
            sum = 0;
            for (int j = 0; j < 4; j++)
                sum += square[j][j];
            if (sum != 34)
                return false;

            sum = 0;
            for (int j = 0; j < 4; j++)
                sum += square[j][3 - j];
            if (sum != 34)
                return false;

            return true;
        }
    }
}