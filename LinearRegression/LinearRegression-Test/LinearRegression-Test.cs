using System;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class LinearRegression_Test : Form
    {
        Random random = new Random();

        int P;

        public LinearRegression_Test()
        {
            InitializeComponent();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            int N = 2;
            P = 10000;
            double[] result;

            LinearRegression linearRegression = new LinearRegression();
            linearRegression.Aevent += new AEventHandler(A);
            linearRegression.Devent += new DEventHandler(D);

            linearRegression.Solve(N, P, out result);

            this.Close();
        }

        private double A(int k, int p)
        {
            double x = X(p);

            if (k == 0)
                return x;
            else
                return 1;
        }

        private double D(int p)
        {
            double x = X(p);
            return 10 * x + -3 + 2 * (random.NextDouble() - 0.5);
        }

        private double X(int p)
        {
            return (double)p / P * 10;
        }

    }
}

