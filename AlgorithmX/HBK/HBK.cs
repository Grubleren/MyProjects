using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Drawing;

namespace JH.Applications
{
    public partial class HBK : Form
    {

        public HBK()
        {
            InitializeComponent();

        }

        private void HBK_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Name = "MyThread";
            thread.Start();
        }

        void Go()
        {
            AlgorithmX algorithmX = new AlgorithmX();
            algorithmX.callBack = CallBack;
            Node head = new Node(-1, -1);
            head.name = "head";
            algorithmX.CreateHeaders(head, 30, 8);
            int col = 0;

            // *************************** DUER IKKE ****************************
            
            for (int m = 0; m < 10; m++)
            {
                algorithmX.InsertNode(m, col);
            }
            col++;

            for (int k = 0; k < 10; k++)
            {
                algorithmX.InsertNode(k + 10, col);
            }
            col++;

            for (int j = 0; j < 10; j++)
            {
                algorithmX.InsertNode(j + 20, col);
            }
            col++;

            algorithmX.InsertNode(1, col);
            algorithmX.InsertNode(6, col);
            algorithmX.InsertNode(14, col);
            algorithmX.InsertNode(16, col);
            algorithmX.InsertNode(21, col);
            algorithmX.InsertNode(24, col);
            col++;


            algorithmX.InsertNode(0, col);
            algorithmX.InsertNode(16, col);
            algorithmX.InsertNode(20, col);
            col++;
            algorithmX.InsertNode(20, col);
            algorithmX.InsertNode(21, col);
            algorithmX.InsertNode(22, col);
            algorithmX.InsertNode(24, col);
            algorithmX.InsertNode(25, col);
            algorithmX.InsertNode(26, col);
            algorithmX.InsertNode(29, col);
            col++;
            algorithmX.InsertNode(10, col);
            algorithmX.InsertNode(11, col);
            algorithmX.InsertNode(12, col);
            algorithmX.InsertNode(14, col);
            algorithmX.InsertNode(15, col);
            algorithmX.InsertNode(16, col);
            algorithmX.InsertNode(19, col);
            col++;
            algorithmX.InsertNode(0, col);
            algorithmX.InsertNode(1, col);
            algorithmX.InsertNode(2, col);
            algorithmX.InsertNode(4, col);
            algorithmX.InsertNode(5, col);
            algorithmX.InsertNode(6, col);
            algorithmX.InsertNode(9, col);
            col++;
            //for (int j = 0; j < 10; j++)
            //    for (int k = 0; k < 10; k++)
            //        for (int m = 0; m < 10; m++)
            //        {
            //            if ((j == 8) ^ (j == 0) ^ (k == 7 ) ^ ( k == 0) ^ (m == 7) ^ (m == 8))
            //            {
            //                algorithmX.InsertNode(Number(j, k, m), col);
            //            }
            //        }
            //col++;

            bool retVal = true;

            algorithmX.Init();

            DateTime t0 = DateTime.Now;
            retVal = algorithmX.Search();
            DateTime t1 = DateTime.Now;


            if (retVal)
                Console.WriteLine("\nCongratulations !, solved in {0} ms", (t1 - t0).TotalMilliseconds);
            else
                Console.WriteLine("\nSorry, no solution !, not solved in {0} ms", (t1 - t0).TotalMilliseconds);

            CheckSolution(algorithmX.result);
        }

        int Number(int j, int k, int m)
        {
            return 100 * j + 10 * k + m;
        }

        void CallBack(int index, bool draw)
        {
            Console.WriteLine("{0,5}   {1,10}", index, draw);
        }

        private void CheckSolution(List<int> list)
        {
        }

    }
}