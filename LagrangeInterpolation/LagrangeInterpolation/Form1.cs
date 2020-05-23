using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LagrangeInterpolation
{
    public partial class Form1 : Form
    {
        int fs = 43200;
        double f0 = 1000;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream stream = new FileStream("c:/users/jhee/lagrange.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            int N = fs*1000;
            int P = 8;
            int xl = P - 1;
            double x0 = P/2-0.1;
            double x = x0;
            double[] y = new double[P];
            for (int i = 0; i < P; i++)
                y[i] = f(i);

            for (int i = 1; i < N; i++)
            {

                double L = Lagrange(x, y);
                writer.Write((short)L);
                writer.Write((short)L);

                if ((i % 10) != 0)
                {
                    for (int j = 0; j < P - 1; j++)
                        y[j] = y[j + 1];

                    y[P - 1] = f(xl);
                    
                    xl++;
                }

                x = Math.Abs(x - (int)x0) < 0.000001 ? x0 : x - 0.1;
            }
            writer.Close();
        }

        double f(int i)
        {
            double l = 20000*Math.Sin(2 * Math.PI / fs * i * f0);
            return l;
        }

        double Lagrange(double x, double[] y)
        {
            double sum = 0;
            for (int i = 0; i < y.Length; i++)
            {
                double prod = y[i];
                for (int j = 0; j < y.Length; j++)
                    if (j != i)
                        prod *= (x - j) / (i - j);
 
                sum += prod;
            }

            return sum;
        }
    }
}
