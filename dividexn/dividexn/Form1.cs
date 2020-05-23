using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dividexn
{
    public partial class Form1 : Form
    {
        int N;
        int P;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            N = 100;
            P = 4;
            int m = 1 << P;
            int[] xn = new int[N];
            int[] yn = new int[N];
            int[] pp = new int[N];
            int q;
            int[] r = new int[N];
            pp[4] = 1;
            pp[3] = 1;
            pp[2] = 1;
            pp[1] = 1;
            pp[0] = 1;
            int countOne = 0;
            long y = 0;
            for (int k = 2; k < m; k++)
            {
                y = k;
                Convert(yn, y);
                CPY(xn, yn);
                countOne = 0;
                for (int j = 0; j < m - 1; j++)
                {
                    MOD(xn, pp);

                    for (int i = P - 1; i >= 0; i--)
                        Console.Write("{0}", xn[i]);
                    Console.WriteLine();

                    if (EQONE(xn))
                        countOne++;

                    MUL(xn, yn, xn);
                }

                Console.WriteLine("Order = {0}", (m - 1) / countOne);
                Console.WriteLine("k = {0}", k);
                Console.WriteLine("Count one = {0}", countOne);
            }
        }
        void DIV(int[] xn, int[] pp, out int q, int[] r)
        {
            q = -CLZ(xn) + CLZ(pp);

            if (q < 0)
            {
                for (int i = 0; i < N; i++)
                {
                    r[i] = xn[i];
                }
            }
            else
            {
                int[] y = new int[N];
                for (int i = 0; i < N; i++)
                    y[i] = pp[i];
                SHL(y, q);
                XOR(xn, y, r);
            }
        }

        void MUL(int[] x, int[] y, int[] r)
        {
            int[] r1 = new int[N];
            int[] r2 = new int[N];
            for (int i = 0; i < P; i++)
            {
                int b = y[i];
                for (int j = 0; j < N; j++)
                {
                    r1[j] = x[j]*b;
                }
                SHL(r1, i);
                for (int j = 0; j < N; j++)
                {
                    r2[j] = (r2[j] + r1[j]) % 2;
                }
            }
            for (int i = 0; i < N; i++)
                r[i] = r2[i];
        }

        void SHL(int[] x, int n)
        {
            for (int i = N - 1 - n; i >= 0; i--)
                x[i + n] = x[i];
            for (int i = 0; i < n; i++)
                x[i] = 0;
        }

        int CLZ(int[] x)
        {
            for (int i = N - 1; i >= 0; i--)
            {
                if (x[i] == 1)
                {
                    return N - 1 - i;
                }
            }
            return N;
        }

        void XOR(int[] x, int[] y, int[] r)
        {
            for (int i = 0; i < N; i++)
                r[i] = x[i] ^ y[i];
        }
        void ZERO(int[] x)
        {
            for (int i = 0; i < N; i++)
                x[i] = 0;
        }
        bool EQONE(int[] x)
        {
            if (x[0] != 1)
                return false;
            for (int i = 1; i < N; i++)
                if (x[i] != 0)
                    return false;
            return true;

        }

        void Convert(int[] x, long y)
        {
            ZERO(x);
            for (int i = 0; i < 64; i++)
            {
                int b = (int)(y & 1);
                y >>= 1;
                x[i] = b;
            }
        }
        void CPY(int[] x, int[] y)
        {
            for (int i = 0; i < N; i++)
                x[i] = y[i];
        }
        void MOD(int[] x, int[] y)
        {
            int q;
            int[] r = new int[N];
            int[] r1 = new int[N];
            int i = P;
            DIV(x, y, out q, r);
            while (q >= 0)
            {
                DIV(r, y, out q, r);
            }
            CPY(x, r);

        }
    }
}
