using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class ErrorCorrection : Form
    {
        int nBits;
        int N;

        public ErrorCorrection()
        {
            InitializeComponent();
        }

        private void ErrorCorrection_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Name = "MyThread";
            thread.Start();

        }

        void Go()
        {
            nBits = 7;
            N = 1 << nBits;
            int P = N/(1 + nBits + nBits * (nBits - 1) / 2);

            AlgorithmX algorithmX = new AlgorithmX();
            algorithmX.callBack = CallBack;
            Node head = new Node(-1, -1);
            head.name = "head";
            algorithmX.CreateHeaders(head, N, P);
            List<int> lst = new List<int>();
            for (int j = 0; j < N; j++)
                lst.Add(j);
            for (int j = 0; j < P; j++)
            {
                List<int> codes = Codes(lst);
                for (int i = 0; i < codes.Count; i++)
                    algorithmX.InsertNode(codes[i], j);
            }

            bool retVal = true;

            algorithmX.Init();

            DateTime t0 = DateTime.Now;
            retVal = algorithmX.Search();
            DateTime t1 = DateTime.Now;


            if (retVal)
                Console.WriteLine("\nCongratulations !, solved in {0} ms", (t1 - t0).TotalMilliseconds);
            else
                Console.WriteLine("\nSorry, no solution !");

            CheckSolution(algorithmX.result);
        }

        void CallBack(int index, bool draw)
        {

            Thread.Sleep(50);
        }

        private void CheckSolution(List<int> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                for (int j = 0; j < nBits; j++)
                    Console.Write((list[i] & (1 << j)) == 0 ? 0 : 1);
                Console.WriteLine();
            }
            for (int i = 0; i < list.Count; i++)
            {
                int r = list[i];
                for (int j = i + 1; j < list.Count; j++)
                {
                    int e = r ^ list[j];
                    int sum = 0;
                    for (int k = 0; k < nBits; k++)
                        sum += (e & (1 << k)) == 0 ? 0 : 1;
                    Console.Write("{0}  ", sum);
                }
                Console.WriteLine();
            }
        }

        List<int> Codes(List<int> lst)
        {
            List<int> codes = new List<int>();

            for (int i = 0; i < nBits; i++)
            {
                int n = lst[0] ^ (1 << i);
                codes.Add(n);
                lst.Remove(n);
                for (int j=i+1;j< nBits;j++)
                {
                    int p = n ^ (1 << j);
                    codes.Add(p);
                    lst.Remove(p);
                }
            }

            codes.Add(lst[0]);
            lst.Remove(lst[0]);

            return codes;
        }
    }
}
