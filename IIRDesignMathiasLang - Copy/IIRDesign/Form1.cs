using System;
using System.Windows.Forms;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using JH.Applications;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        double[] data;
        double[] data1;
        MyPicturebox myPictureBox;
        Bitmap bitmap;
        double[] om;
        int dLen = 1000;
        Complex[] Exp;
        Complex[] D;
        Complex[] H;
        Complex[] A;
        double S;
        bool ready;
        double[] W;
        int M = 6;
        int N = 0;

        public class MyPicturebox : PictureBox
        {
            Bitmap bitmap;
            Form1 form;

            public MyPicturebox(Bitmap bitmap, Form1 form)
            {
                this.form = form;
                this.bitmap = bitmap;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                form.UpdateGraph();
                Graphics graphics = e.Graphics;

                Rectangle r = ClientRectangle;

                graphics.DrawImage(bitmap, new Point(0, 0));

                graphics.DrawRectangle(new Pen(Color.Black), new Rectangle(r.X, r.Y, r.X + r.Width - 1, r.Y + r.Height - 1));
            }
        }

        public Form1()
        {
            InitializeComponent();
            data = new double[dLen];
            data1 = new double[dLen];
            bitmap = new Bitmap(dLen, 400);
            myPictureBox = new MyPicturebox(bitmap,this);
            myPictureBox.Location = new Point(25, 25);
            myPictureBox.Size = new Size(dLen, 400);
            Controls.Add(myPictureBox);

            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();

        }

        void Form1_Load(object sender, EventArgs e)
        {
        }

        void UpdateGraph()
        {
            if (!ready)
                return;
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Transparent);
            for (int i = 0; i < data.Length; i++)
            {
                double omega = Math.PI * i / data.Length;
                double h = Complex.AbsSqr(H[i]);
                data[i] = 10.0 * Math.Log10(h);
                double h1 = Complex.AbsSqr(D[i]);
                data1[i] = 10.0 * Math.Log10(h1);
            }
            double refe = 50;
            double scale = myPictureBox.Height / 300;

            RectangleF r = graphics.VisibleClipBounds;

            float x1 = 0;
            float y1 = (float)(r.Height - data[0]);
            float y3 = (float)(r.Height - data1[0]);
            for (int i = 1; i < data.Length; i++)
            {
                float x = (float)(r.Width * i / data.Length);
                float y = (float)(-(data[i] - refe) * scale);
                float y2 = (float)(-(data1[i] - refe) * scale);

                graphics.DrawLine(new Pen(Color.Black), r.Width / 4, 0, r.Width / 4, r.Height);
                graphics.DrawLine(new Pen(Color.Black), r.Width * 3 / 4, 0, r.Width * 3 / 4, r.Height);
                graphics.DrawLine(new Pen(Color.Black), x1, y1, x, y);
                graphics.DrawLine(new Pen(Color.Black), x1, y3, x, y2);
                x1 = x;
                y1 = y;
                y3 = y2;
            }
            myPictureBox.Invalidate();
        }

        void Go()
        {
            double fs = 48000;
            double f1, f2, f3, f4;
            CalculateConstants(out f1, out f2, out f3, out f4);
            List<double> list = new List<double>();
            int noFreq = 0;
            for (int i = 0; i < dLen; i++)
            {
                list.Add(2 * Math.PI / fs*10 * Math.Exp((double)i / dLen * Math.Log(2400)));
            }
            om = list.ToArray();
            noFreq = om.Length;
            H = new Complex[noFreq];
            A = new Complex[noFreq];
            D = new Complex[noFreq];
            Exp = new Complex[noFreq];
            W = new double[noFreq];
            double[] b = new double[M + 1];
            double[] a = new double[N + 1];

            for (int i = 0; i < noFreq; i++)
            {
                Exp[i] = new Complex(Math.Cos(om[i]), Math.Sin(-om[i]));
                D[i] = (1 + Exp[i]) * (1 + Exp[i]) * (1 - Exp[i]) * (1 - Exp[i]) * (1 - Exp[i]) / new Complex(AFrequencyResponse(om[i] / (2 * Math.PI) * fs, f1, f2, f3, f4), 0);
                W[i] = 1 / (Complex.AbsSqr(D[i]));
            }

            Init(fs, f1, f2, f3, f4, b, a);
            Design(b, a);

        }

        Complex FRF(double omega, double[] b, double[] a)
        {
            Complex z = new Complex(Math.Cos(omega), Math.Sin(-omega));
            Complex ht = new Complex(0, 0);
            Complex zn = new Complex(1, 0);
            for (int i = 0; i < b.Length; i++)
            {
                ht += b[i] * zn;
                zn *= z;
            }
            Complex hn = new Complex(0, 0);
            zn = new Complex(1, 0);
            for (int i = 0; i < a.Length; i++)
            {
                hn += a[i] * zn;
                zn *= z;
            }
            return ht / hn;
        }
        void CalculateConstants(out double f1, out double f2, out double f3, out double f4)
        {
            double D = 1 / Math.Sqrt(2);
            double fr = 1000;
            double fl = Math.Pow(10, 1.5);
            double fh = Math.Pow(10, 3.9);
            double fa = Math.Pow(10, 2.45);
            double b = 1 / (1 - D) * (fr * fr + fl * fl * fh * fh / fr / fr - D * (fl * fl + fh * fh));
            double c = fl * fl * fh * fh;
            f1 = Math.Sqrt((-b - Math.Sqrt(b * b - 4 * c)) / 2);
            f4 = Math.Sqrt((-b + Math.Sqrt(b * b - 4 * c)) / 2);
            f2 = (3 - Math.Sqrt(5)) / 2 * fa;
            f3 = (3 + Math.Sqrt(5)) / 2 * fa;
        }

        double AFrequencyResponse(double f, double f1, double f2, double f3, double f4)
        {
            return f4 * f4 * f* f *f * f / ((f * f + f1 * f1) * Math.Sqrt(f * f + f2 * f2) * Math.Sqrt(f * f + f3 * f3) * (f * f + f4 * f4));
        }
        void Init(double fs, double f1, double f2, double f3, double f4, double[] b, double[] a)
        {
            Complex[] p = new Complex[N];
            //p[0] = new Complex((1 - f1 / (2 * fs)) / (1 + f1 / (2 * fs)), 0);
            //p[1] = new Complex((1 - f1 / (2 * fs)) / (1 + f1 / (2 * fs)), 0);
            //p[2] = new Complex((1 - f2 / (2 * fs)) / (1 + f2 / (2 * fs)), 0);
            //p[3] = new Complex((1 - f3 / (2 * fs)) / (1 + f3 / (2 * fs)), 0);
            //p[4] = new Complex((1 - f4 / (2 * fs)) / (1 + f4 / (2 * fs)), 0);
            //p[5] = new Complex((1 - f4 / (2 * fs)) / (1 + f4 / (2 * fs)), 0);

            Complex[] z = new Complex[M];
            z[0] = new Complex((1 - f1 / (2 * fs)) / (1 + f1 / (2 * fs)), 0);
            z[1] = new Complex((1 - f1 / (2 * fs)) / (1 + f1 / (2 * fs)), 0);
            z[2] = new Complex((1 - f2 / (2 * fs)) / (1 + f2 / (2 * fs)), 0);
            z[3] = new Complex((1 - f3 / (2 * fs)) / (1 + f3 / (2 * fs)), 0);
            z[4] = new Complex((1 - f4 / (2 * fs)) / (1 + f4 / (2 * fs)), 0);
            z[5] = new Complex((1 - f4 / (2 * fs)) / (1 + f4 / (2 * fs)), 0);

            MulPoly(p, a);
            MulPoly(z, b);

        }

        void MulPoly(Complex[] p, double[] c)
        {
            Complex[] a = new Complex[c.Length];
            a[0] = new Complex(1, 0);

            for (int i = 0; i < p.Length; i++)
            {
                for (int j = i - 1; j >= 0; j--)
                {
                    a[j + 1] = -p[i] * a[j + 1] + a[j];
                }
                a[i + 1] = new Complex(1, 0);
                a[0] *= -p[i];
            }

            for (int i = 0; i < c.Length; i++)
                c[c.Length - 1 - i] = a[i].re;
            //PolynomialRootFinder.PolynomialRootFinder poly = new PolynomialRootFinder.PolynomialRootFinder();
            //Complex[] roots = new Complex[c.Length-1];
            //int numberRoots;
            //poly.FindRootsReverse(c, roots, out numberRoots);
        }

        void Design(double[] b, double[] a)
        {
            double[] result;
            int numeratorOrder = b.Length - 1;
            int denominatorOrder = a.Length - 1;

            Complex[] A = FirResponse(om, a);
            H = Vector.Div(FirResponse(om, b), A);
            double maxH = MaxC(H);
            double maxD = MaxC(D);
            S = maxD / maxH;
            for (int i = 0; i < b.Length; i++)
                b[i] *= S;
                H = Vector.Div(FirResponse(om, b), A);
            maxH = MaxC(H);
            ready = true;
            int maxj;
            Console.WriteLine("Error:  {0}   {1}", Error(S, H, D, dLen, out maxj), maxj);
            myPictureBox.Invalidate();
            Thread.Sleep(3000);


            for (int k1 = 0; k1 < 2000; k1++)
            {
                LeastSquare.Create(LSType.IirPowerApprox).Solve(numeratorOrder + 1 + denominatorOrder, numeratorOrder + 1, Exp, D, W, H, A, out result);
                for (int i = 0; i < numeratorOrder + 1; i++)
                    b[i] += 0.5 * result[i];
                for (int i = 0; i < denominatorOrder; i++)
                    a[i + 1] += 0.5 * result[i + numeratorOrder + 1];

                Console.WriteLine(b[0]);
                PolynomialRootFinder.PolynomialRootFinder poly = new PolynomialRootFinder.PolynomialRootFinder();
                Complex[] roots = new Complex[numeratorOrder];
                int numberRoots;
                poly.FindRootsReverse(b, roots, out numberRoots);
                for (int i = 0; i < numberRoots; i++)
                    Console.WriteLine("Roots: {0}  {1}", roots[i].re, roots[i].im);
                //a = poly.BuildPolynomial(roots);
                A = FirResponse(om, a);
                H = Vector.Div(FirResponse(om, b), A);

                Console.WriteLine("Error:  {0}   {1}", Error(S, H, D, dLen, out maxj), maxj);
                myPictureBox.Invalidate();
                //Thread.Sleep(3000);
            }
        }
        private double DFrequencyResponse(double f)
        {
            double fs = 48000;

            BiQuad[] biQuads = new BiQuad[3];
            for (int i = 0; i < biQuads.Length; i++)
            {
                biQuads[i] = new BiQuad();
            }

            biQuads[0].a1 = -1.34730722798;
            biQuads[0].a2 = 0.349057529796;
            biQuads[0].b0 = 0.965250965250;
            biQuads[0].b1 = -1.34730163086;
            biQuads[0].b2 = 0.382050665614;

            biQuads[1].a1 = -1.89387049481;
            biQuads[1].a2 = 0.895159769170;
            biQuads[1].b0 = 0.946969696969;
            biQuads[1].b1 = -1.89393939393;
            biQuads[1].b2 = 0.946969696969;

            biQuads[2].a1 = -1.34730722798;
            biQuads[2].a2 = 0.349057529796;
            biQuads[2].b0 = 0.646665428100;
            biQuads[2].b1 = -0.38362237137;
            biQuads[2].b2 = -0.26304305672;

            double a = 1;
            for (int i = 0; i < 3; i++)
            {
                Complex z = new Complex(Math.Cos(2 * Math.PI * f / fs), Math.Sin(2 * Math.PI * f / fs));
                a *= Complex.AbsSqr(biQuads[i].b0 * z * z + biQuads[i].b1 * z + biQuads[i].b2) / Complex.AbsSqr(z * z + biQuads[i].a1 * z + biQuads[i].a2);
            }
            return 10 * Math.Log10(a);
        }

        private Complex[] FirResponse(double[] om, double[] c)
        {
            Complex[] result = new Complex[om.Length];

            for (int j = 0; j < om.Length; j++)
            {
                result[j] = new Complex(0, 0);
                for (int k = 0; k < c.Length; k++)
                    result[j] += c[k] * new Complex(Math.Cos(om[j] * k), Math.Sin(-om[j] * k));
            }

            return result;
        }

        private double MaxC(Complex[] data)
        {
            double max = double.MinValue;
            int maxi = 0;
            for (int i = 0; i < data.Length; i++)
                if (Complex.AbsSqr(data[i]) > max)
                {
                    max = Complex.AbsSqr(data[i]);
                    maxi = i;
                }
            Console.WriteLine(maxi);
            return Math.Sqrt(max);
        }

        private double Error(double S, Complex[] H, Complex[] D, int N, out int maxj)
        {
            double max = 0;
            maxj = 0;
            double diff = 0;
            for (int j = 0; j < N; j++)
            {
                diff = Math.Abs(10 * Math.Log10(Complex.AbsSqr(H[j]) / Complex.AbsSqr(D[j])));
                if (double.IsNaN(diff) || double.IsInfinity(diff))
                    diff = 0;

                if (diff > max)
                {
                    max = diff;
                    maxj = j;
                }
            }
            return max;
        }


    }

}