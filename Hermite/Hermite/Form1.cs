using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hermite
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Psi(0, 1e-5);
        }

        double Psi(double x, double t)
        {
            double hbar = 1e-30;
            double m = 1e-30;
            double omeg = 1e15;
            double omega;

            double a;
            double psiRe = 0;
            double psiIm = 0;
            for (int i = 0; i < 10; i++)
            {
                omega = omeg*(i+0.5);
                a = Math.Sqrt(hbar/m/omeg);
                psiRe += HermitePoly(i, x / a) *Math.Exp(-Math.Pow(x/a,2)/2)* Math.Cos(omega * t);
                psiIm += -HermitePoly(i, x / a) * Math.Exp(-Math.Pow(x / a, 2) / 2) * Math.Sin(omega * t);
            }


            return Math.Sqrt(psiRe * psiRe + psiIm * psiIm);
        }

        double HermitePoly(int n, double u)
        {
            switch (n)
            {
                case 0:
                    return 1;
                case 1:
                    return 2 * u;
                case 2:
                    return 4 * u * u - 2;
                case 3:
                    return 8 * u * u * u - 12 * u;
                case 4:
                    return 16 * Math.Pow(u, 4) - 48 * u * u + 12;
                case 5:
                    return 32 * Math.Pow(u, 5) - 160 * u * u * u + 120 * u;
                case 6:
                    return 64 * Math.Pow(u, 6) - 480 * Math.Pow(u, 4) + 720 * u * u - 120;
                case 7:
                    return 128 * Math.Pow(u, 7) - 1344 * Math.Pow(u, 5) + 3360 * u * u * u - 1680 * u;
                case 8:
                    return 256 * Math.Pow(u, 8) - 3584 * Math.Pow(u, 6) + 13440 * Math.Pow(u, 4) - 13440 * u * u + 1680;
                case 9:
                    return 512 * Math.Pow(u, 9) - 9216 * Math.Pow(u, 7) + 48384 * Math.Pow(u, 5) - 80640 * u * u * u + 30240 * u;
                case 10:
                    return 1024 * Math.Pow(u, 10) - 23040 * Math.Pow(u, 8) + 161280 * Math.Pow(u, 6) - 403200 * Math.Pow(u, 4) + 302400 * u * u - 30240;
            }
            return 0;
        }
    }
}
