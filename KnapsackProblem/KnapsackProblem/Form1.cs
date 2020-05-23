using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KnapsackProblem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int maxWeight = 30;
            int[] w = new int[] { 0, 1, 2, 4, 6, 7, 10, 12, 13 };
            int[] v = new int[] { 0, 6, 5, 1, 6, 1, 2,4,7 };
            int n = w.Length;
            int max = 0;
            for (int i = 1; i < n; i++)
                max += w[i];
            max = maxWeight;
            int[,] t = new int[w.Length, max + 1];

            Console.Write("{0,5}", "");
            for (int j = 0; j < t.GetLength(1); j++)
                Console.Write("{0,5:d}", j);
            Console.WriteLine();

            for (int i = 1; i < w.Length; i++)
            {
                Console.Write("{0,5:d}", w[i]);
                Console.Write("{0,5:d}", 0);
                for (int j = 1; j < t.GetLength(1); j++)
                {
                    if (w[i] > j)
                        t[i, j] = t[i - 1, j];
                    else
                        t[i, j] = Math.Max(t[i - 1, j], v[i] + t[i - 1, j - w[i]]);
                    Console.Write("{0,5:d}", t[i, j]);

                }
                Console.WriteLine("{0,5:d}", v[i]);
            }

            Console.WriteLine();
            Console.WriteLine("    W    V");

            int i1 = w.Length - 1;
            int j1 = maxWeight;
            int val = t[i1, j1];
            for (int i = i1; i >= 0; i--)
            {
                if (t[i, j1] < val)
                {
                    for (int j = j1; j >= 0; j--)
                    {
                        if (t[i + 1, j] < val)
                        {
                            Console.WriteLine("{0,5:d}{1,5:d}", w[i + 1], v[i + 1]);
                            val -= v[i + 1];
                            j1 = j + 1;
                            i++;
                            break;

                        }
                    }

                }
            }

         }

        int[] Combinations(int[] inp, int index)
        {
            int next = inp.Length;
            int[] ret = new int[next+1];

            for(int i = 0; i < index;i++)
                ret[i] = inp[i];
            ret[index ]= next;
            for(int i = index+1; i < ret.Length ;i++)
                ret[i] = inp[i-1];

            return ret;




        }
    }
}

//0 1 2 3 4

//01 02 03 04 12 13 14 23 24 34
//012 013 014 023 024 034 123 124 134 234

//0123 0124 0134 0234 1234
//1234 1235 1245 2345
