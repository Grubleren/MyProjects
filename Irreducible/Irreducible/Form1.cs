using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Irreducible
{
    public partial class Form1 : Form
    {
        List<List<int[]>> all;
        List<List<int[]>> irreducible;
        List<int[]> lst;
        int order;
        int i1;
        int p;
        int n;
        int[] v;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            all = new List<List<int[]>>();
            irreducible = new List<List<int[]>>();
            List<int[]> second = new List<int[]>();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
            AddNext();
        }

        void AddNext()
        {
            order = all.Count + 2;

            if ((order & 1) == 0)
            {
                lst = new List<int[]>();
                p = order - 1;
                for (int i = 0; i < order; i += 2)
                {
                    n = order - 1 - i;
                    v = new int[n];
                    Incr(0, 0);
                }
                all.Add(lst);
                RemoveInvalid();
            }
            else
            {
                lst = new List<int[]>();
                p = order - 1;
                for (int i = 0; i < order - 2; i += 2)
                {
                    n = order - 2 - i;
                    v = new int[n];
                    Incr(0, 0);
                }
                all.Add(lst);
                RemoveInvalid();
            }
        }

        void Incr(int i, int i1)
        {
            if (i1 == n)
            {
                int[] u = new int[order + 1];
                u[0] = 1;
                u[order] = 1;

                for (int k = 0; k < n; k++)
                    u[v[k] + 1] = 1;

                lst.Add(u);
                return;
            }

            for (int j = i; j < p - n + i1 + 1; j++)
            {
                v[i1] = j;
                Incr(j + 1, i1 + 1);
            }

        }

        void RemoveInvalid()
        {
            for (int i = 4; i < 10; i++)
            {
                for (int j = 2; j <= i/2; j++)
                {
                    int k = i - j;

                    List<int[]> l1 = all[j];
                    List<int[]> l2 = all[k];

                }
            }

        }

        int fac(int n)
        {
            int f = 1;
            for (int i = 2; i <= n; i++)
                f *= i;

            return f;
        }
    }
}
