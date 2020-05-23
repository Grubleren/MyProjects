using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace iirTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int a, am, asi, b, g;
            int v = 0;
            int u = 0;
            int length = 30000;
            int[] y = new int[length];
            int[] x = new int[length];
            double[] v1 = new double[length];
            double[] u1 = new double[length];


            a = (int)(3.949612481476433E-4 * (1L << 31));
            am = a * 0;
            asi = a * -1;
            b = (int)(0.9996068423674416 * (1 << 30));
            g = (int)(1.9995940788066788 * (1 << 30));

            for (int n = 0; n < length; n++)
            {
                x[n] = (int)((1 << 30) * Math.Cos(2 * Math.PI / 48000 * n * 27.25));
                if (n > 100000)
                    x[n] = 0;

                int a1 = (int)(((long)a * x[n]) >> 32);
                a1 -= a1 >> 31;

                y[n] = (a1 + (v >> 1)) << 2;

                //Console.WriteLine(y[n]);

                int a2 = (int)(((long)am * x[n]) >> 32);
                a2 -= a2 >> 31;
                int a3 = (int)(((long)g * y[n]) >> 32);
                a3 -= a3 >> 31;

                v1[n] = v = (a2 + a3 + (u >> 1)) << 1;

                a2 = (int)(((long)asi * x[n]) >> 32);
                a2 -= a2 >> 31;
                a3 = (int)(((long)b * y[n]) >> 32);
                a3 -= a3 >> 31;

                u1[n] = u = (a2 - a3) << 1;

            }
            v = 0;
            u = 0;
            int y1;
            for (int n = 0; n < length; n++)
            {
                x[n] = (int)((1 << 30) * Math.Cos(2 * Math.PI / 48000 * n * 27.25)); // >> 15
                if (n > 100000)
                    x[n] = 0;

                long al = (long)a * x[n];
                int a1 = (int)(al >> 32) - ((int)al >> 31);

                y1 = (a1 + (v >> 1)) << 2;

                //  Console.WriteLine(y[n]);

                al = (long)am * x[n];
                int a2 = (int)(al >> 32) - ((int)al >> 31);
                al = (long)g * y1;
                int a3 = (int)(al >> 32) - ((int)al >> 31);

                v1[n] = v = (a2 + a3 + (u >> 1)) << 1;

                al = (long)asi * x[n];
                a2 = (int)(al >> 32) - ((int)al >> 31);
                al = (long)b * y1;
                a3 = (int)(al >> 32) - ((int)al >> 31);

                u1[n] = u = (a2 - a3) << 1;

                y[n] = y1>>15;
            }
            v = 0;
            u = 0;
            int v_1 = 0;
            int v_2 = 0;
            for (int n = 0; n < length; n++)
            {
                x[n] = (int)((1 << 9) * Math.Cos(2 * Math.PI / 48000 * n * 27.25));
                if (n > 100000)
                    x[n] = 0;

                long al = (long)g * v_1;
                int a1 = (int)(al >> 32) - ((int)al >> 31);
                al = (long)b * v_2;
                int a2 = (int)(al >> 32) - ((int)al >> 31);

                v = x[n] + a1 - a2;
                v <<= 2;
                
                al = (long)a * v;
                a1 = (int)(al >> 32) - ((int)al >> 31);
                al = (long)am * v_1;
                a2 = (int)(al >> 32) - ((int)al >> 31);
                al = (long)asi * v_2;
                int a3 = (int)(al >> 32) - ((int)al >> 31);

                y[n] = a1 + a2 + a3;
                
                v_2 = v_1;
                v_1 = v;
                // Console.WriteLine(y[n]);

            }
        }
    }
}
