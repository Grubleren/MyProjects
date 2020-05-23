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
        MyPicturebox myPictureBox;
        Bitmap bitmap;

        public class MyPicturebox : PictureBox
        {
            Bitmap bitmap;

            public MyPicturebox(Bitmap bitmap)
            {
                this.bitmap = bitmap;
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics graphics = e.Graphics;

                Rectangle r = ClientRectangle;

                graphics.DrawImage(bitmap, new Point(0, 0));

                graphics.DrawRectangle(new Pen(Color.Black), new Rectangle(r.X, r.Y, r.X + r.Width - 1, r.Y + r.Height - 1));
            }
        }

        public Form1()
        {
            InitializeComponent();
            data = new double[1000];
            bitmap = new Bitmap(1000, 400);
            myPictureBox = new MyPicturebox(bitmap);
            myPictureBox.Location = new Point(25, 25);
            myPictureBox.Size = new Size(1000, 400);
            Controls.Add(myPictureBox);

            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void UpdateGraph(double[] a, double[] b)
        {
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Transparent);
            for (int i = 0; i < data.Length; i++)
            {
                double omega = Math.PI * i / data.Length;
                double h = Complex.AbsSqr(FRF(omega, b, a));
                data[i] = 10.0 * Math.Log10(h);
            }
            double refe = 20;
            double scale = 400 / 80;

            RectangleF r = graphics.VisibleClipBounds;

            float x1 = 0;
            float y1 = (float)(r.Height - data[0]);
            for (int i = 0; i < data.Length; i++)
            {
                if (i < data.Length / 4)
                    data[i] *= 100;
                float x = (float)(r.Width * i / data.Length);
                float y = (float)(-(data[i] - refe) * scale);

                graphics.DrawLine(new Pen(Color.Black), r.Width / 4, 0, r.Width / 4, r.Height);
                graphics.DrawLine(new Pen(Color.Black), r.Width *3/ 4, 0, r.Width*3 / 4, r.Height);
                graphics.DrawLine(new Pen(Color.Black), x1, y1, x, y);
                x1 = x;
                y1 = y;
            }
            myPictureBox.Invalidate();
        }

        private void Go()
        {
            double fs = 4000;
            double f1 = fs/8;
            double f2 = 3*f1;
            List<double> list = new List<double>();
            int noFreq = 0;
            double df = 1;
            double f = 0;
            while (f < fs / 2)
            {
                if (f < f1 || f > f2)
                    list.Add(2 * Math.PI * f / fs);


                f += df;
            }
            int M = 4;
            int N = 4;
            double[] om = list.ToArray();
            noFreq = om.Length;
            Complex[] D = new Complex[noFreq];
            double[] W = new double[noFreq];
            double r = 0.9;
            double[] a0 = new double[N + 1];
            double[] b = new double[M + 1];
            double[] a = new double[N + 1];
            double error12 = 0.01;
            for (int i = 0; i < noFreq; i++)
            {
                if (om[i] < f1 * 2 * Math.PI / fs)
                {
                    W[i] = 1;
                    double phi = om[i] * 3;
                    D[i] = new Complex(Math.Cos(phi), -Math.Sin(phi));
                }
                else
                {
                    W[i] = 1;
                    D[i] = new Complex(0.0, 0);
                }
            }

            mpiir_l2(M, N, om, D, W, r, a0, ref b, ref a, ref error12);

            UpdateGraph(a, b);
        }

        private Complex FRF(double omega, double[] b, double[] a)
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
        // MPIIR_L2: [b,a,l2error] = mpiir_l2(M,N,om,D,W,r,a0)
        // Least Squares Digital IIR Filter Design with Arbitrary Magnitude
        // and Phase Responses and Specified Maximum Pole Radius
        //
        // OUTPUT:
        // b numerator polynomial coefficients
        // a denominator polynomial coefficients
        // l2error approximation error
        //
        // INPUT:
        // M order of numerator polynomial
        // N order of denominator polynomial
        // om frequency grid, O<=om<=pi
        // D complex desired frequency response on the grid om
        // W positive weighting function on the grid om
        // r maximum pole radius
        // a0 initial denominator guess; optional
        //
        // EXAMPLE:
        // Lowpass filter with approximately linear passband phase
        // (passband group delay = 19 samples, maximum pole radius = 0.97)
        // om=pi*[linspace(O, .2,20) ,linspace( .25,1,75)];
        // D=[exp(-j*om(1:2O)*19) ,zeros(1,75)] ;
        // W= [ones(1,2O) ,100*ones(1,75)];
        // [b,a,e]=mpiir_l2(16,6,om,D,W, .97);
        //
        // Author: Mathias C. Lang, Vienna University of Technology, Oct. 98
        private void mpiir_l2(int M, int N, double[] om, Complex[] D, double[] W, double r, double[] a0, ref double[] b, ref double[] a, ref double error12)
        {
            double[] sqrtW = Vector.Sqrt(W);

            Complex[,] EMA = Matrix.Complex(Matrix.Cos(Matrix.MulCR(om, Vector.Init(0, N, 1))), Matrix.Sin(Matrix.MulCR(om, Vector.Init(0, -N, -1))));
            Complex[,] EMB = Matrix.Complex(Matrix.Cos(Matrix.MulCR(om, Vector.Init(0, M, 1))), Matrix.Sin(Matrix.MulCR(om, Vector.Init(0, -M, -1))));
            double tol = 1e-4;
            double alpha = 0.5;
            Console.WriteLine("{0,15} {1,15} {2,15} {3,15}", "ERROR", "MAX.RADIUS", "STEP", "SLOPE");

            // initial solution

            int ini = 1;
            if (a0 != null)
            {
                a = a0;
                if (a.Length != N + 1)
                    ini = 1;
                else if (a[0] == 0)
                    ini = 1;
                else if (Vector.Max(Vector.Abs(Vector.Roots(a))) > r)
                    ini = 1;
                else
                {
                    if (a[0] != 1)
                    {
                        a = Vector.Scale(a, 1 / a[0]);
                    }

                    Complex[] A = Vector.FrequencyResponse(a, om);
                    lslevin(M + 1, om, Vector.Mul(A, D), W, b);
                    Complex[] B = Vector.FrequencyResponse(b, om);
                    Complex[] C = Vector.Sub(Vector.Div(B, A), D);
                }
            }
            else
                ini = 1;

            if (ini == 1) // compute FIR solution
            {
                a = new double[N + 1]; a[0] = 1;
                lslevin(M + 1, om, D, W, b);
            }

            double[] x = Vector.Concat(Vector.SubVector(a, 1, N), b);
            double[] delta = null;

            int count = 0;
            // iterate (outer loop)
            while (true)
            {
                // compute complex error, Jacobian, and objective function value
                Complex[] A = Matrix.MulMC(EMA, a);
                Complex[] B = Matrix.MulMC(EMB, b);
                Complex[] H = Vector.Div(B, A);

                Complex[] E = Vector.Mul(sqrtW, Vector.Sub(D, H));
                double l2error = Matrix.MulRC(Vector.Conjugate(E), E).re;
                if (N < 1)
                    break;

                Complex[] vec1 = Vector.Div(sqrtW, A);
                Complex[] vec2 = Vector.Mul(Vector.ChangeSign(vec1), H);
                Complex[,] J = Matrix.ConcatR(Matrix.MulCM(vec2, Matrix.SubMatrixC(EMA, 1, N)), Matrix.MulCM(vec1, Matrix.SubMatrixC(EMB, 0, M)));

                // compute search direction
                double[] delta0 = delta;
                string how;

                update(J, E, a, r, M, N, ref delta, out how);

                if (how != "ok")
                {
                    delta = delta0;
                    break;
                }

                // update solution
                x = Vector.Add(x, Vector.Scale(delta, alpha));
                a = Vector.Concat(Vector.Init(1, 1, 1), Vector.SubVector(x, 0, N - 1));
                b = Vector.SubVector(x, N, M + N);

                // display results
                double step = Math.Sqrt(Matrix.MulRC(delta, delta) / Matrix.MulRC(x, x));
                double pr = Vector.Max(Vector.Abs(Vector.Roots(a)));
                double slope = -2 * (Matrix.MulRC(Vector.Real(Matrix.MulRM(Vector.Conjugate(E), J)), delta)) / l2error;
                Console.WriteLine("{0,15:e3} {1,15:e3} {2,15:e3} {3,15:e3} {4}", l2error, pr, step, slope, count);

                // check stopping criterion
                if ((step < tol & Math.Abs(slope) < tol) || pr > r * 10000 || count > 5000)
                {
                    count++;
                    break;
                }
                count++;
                UpdateGraph(a, b);
                Thread.Sleep(200);
            } // outer loop
        }


        // subroutine for mpiir_l2.m (IIR filter design)
        // computes solution update subject to constraint on pole radii;
        // applies Rouche’s Theorem
        // J Jacobian of actual frequency response
        // E complex error
        // a actual denominator coefficients
        // r maximum pole radius
        // M order of numerator polynomial
        // N order of denominator polynomial
        //
        // Author: Mathias C. Lang, Vienna University of Technology, Oct. 98
        private void update(Complex[,] J, Complex[] E, double[] a, double r, int M, int N, ref double[] delta, out string how)
        {
            how = "ok";
            double se = 1.48e-8;

            // solve unconstrained problem
            double[,] J1 = Matrix.ConcatC(Matrix.Real(J), Matrix.Imag(J));
            double[] E1 = Vector.Concat(Vector.Real(E), Vector.Imag(E));

            double[,] H = Matrix.MulMM(Matrix.Transpose(J1), J1);

            H = Matrix.Add(H, Matrix.Scale(Matrix.Unit(H.GetLength(0)), se));
            double[] f = Matrix.MulMC(Matrix.Transpose(J1), E1);
            delta = Matrix.MulMC(Matrix.Invert(H), f);

            

            double tol = 1e-6;
            int itmax = 10;
            int cnt = 0;
            int M1 = 10;
            int nfft = 1 << M1;

            double[] om = Vector.Scale(Vector.Init(0, nfft / 2, 1), 2 * Math.PI / nfft);

            double[] rVec = new double[N + 1];
            for (int i = 0; i < rVec.Length; i++)
                rVec[i] = Math.Pow(r, -i);

            a = Vector.Mul(a, rVec);
            Complex[] aExt = new Complex[nfft];
            for (int i = 0; i < N + 1; i++)
                aExt[i].re = a[i];

            FFT fft = new FFT();
            fft.Init(M1, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(aExt);

            double[] A = Vector.Abs(aExt);
            A = Vector.SubVector(A, 0, nfft / 2);

            Complex[] raComplex = Vector.Mul(aExt, Vector.Conjugate(aExt));
            fft.FftInverse(raComplex);

            double[] ra = Vector.SubVector(Vector.Real(raComplex), 0, N);
            double[] nra = Vector.Mul(Vector.Init(1, N, 1), Vector.SubVector(ra, 1, N));
            double[] n2ra = Vector.Mul(Vector.Init(1, N, 1), nra);

            double[] R = new double[N];
            for (int i = 0; i < R.Length; i++)
                R[i] = Math.Pow(r, -(i + 1));
            double[,] Bact = new double[0, 0];
            double[] cact = new double[0];

            // compute matrices and vectors for qp-subproblems
            double[,] H11 = Matrix.SubMatrixMM(H, 0, 0, N - 1, N - 1);
            double[,] H12 = Matrix.SubMatrixMM(H, 0, N, N - 1, M + N);
            double[,] H22 = Matrix.SubMatrixMM(H, N, N, M + N, M + N);

            double[,] Hh = Matrix.MulMM(H12, Matrix.Invert(H22));
            H = Matrix.Sub(H11, Matrix.MulMM(Hh, Matrix.Transpose(H12)));
            H = Matrix.Scale(Matrix.Add(H, Matrix.Transpose(H)), 0.5);

            double[] f1 = Vector.SubVector(f, 0, N - 1);
            double[] f2 = Vector.SubVector(f, N, M + N);
            f = Vector.Sub(Matrix.MulMC(Hh, f2), f1);

            // iterate
            while (cnt < 50)
            {
                // compute error maxima on a grid
                double[] d = Vector.SubVector(delta, 0, N - 1);
                d = Vector.Mul(d, R);

                aExt = new Complex[nfft];
                for (int i = 0; i < N; i++)
                    aExt[i].re = d[i];

                fft.FftForward(aExt);
                double[] D = Vector.Abs(aExt);
                D = Vector.SubVector(D, 0, nfft / 2);


                int[] Imax = locmax(Vector.Sub(Vector.Mul(D, D), Vector.Mul(A, A)));
                double[] ommax = Vector.Selection(om, Imax);

                if (Imax.Length == 0)
                    break;

                double[] nrd = null;
                double[] n2rd = null;

                // refine maxima using Newton’s method
                if (N > 1)
                {
                    aExt = new Complex[nfft];
                    for (int i = 0; i < N; i++)
                        aExt[i].re = d[i];

                    fft.FftForward(aExt);

                    Complex[] rdComplex = Vector.Mul(aExt, Vector.Conjugate(aExt));
                    fft.FftInverse(rdComplex);

                    double[] rd = Vector.SubVector(Vector.Real(rdComplex), 0, N - 1);

                    nrd = Vector.Mul(Vector.Init(1, N - 1, 1), Vector.SubVector(rd, 1, N - 1));
                    n2rd = Vector.Mul(Vector.Init(1, N - 1, 1), nrd);
                }

                for (int i = 0; i < itmax; i++)
                {
                    double[,] Mc = Matrix.Cos(Matrix.MulCR(ommax, Vector.Init(1, N, 1)));
                    double[,] Ms = Matrix.Sin(Matrix.MulCR(ommax, Vector.Init(1, N, 1)));

                    double[] gp = Matrix.MulMC(Matrix.ChangeSign(Ms), nra);
                    double[] gpp = Matrix.MulMC(Matrix.ChangeSign(Mc), n2ra);

                    if (N > 1)
                    {
                        gp = Vector.Add(gp, Matrix.MulMC(Matrix.SubMatrixMM(Ms, 0, 0, Ms.GetLength(0) - 1, N - 2), nrd));
                        gpp = Vector.Add(gpp, Matrix.MulMC(Matrix.SubMatrixMM(Mc, 0, 0, Ms.GetLength(0) - 1, N - 2), n2rd));
                    }


                    int[] Ipp = Vector.Find(gpp);
                    if (Ipp.Length == 0)
                        break;

                    ommax = Vector.Sub(Vector.Selection(ommax, Ipp), Vector.Div(Vector.Selection(gp, Ipp), Vector.Selection(gpp, Ipp)));
                }

                // find violating maxima
                double[] DmaxR = Matrix.MulMC(Matrix.Cos(Matrix.MulCR(ommax, Vector.Init(1, N, 1))), d);
                double[] DmaxI = Matrix.MulMC(Matrix.Sin(Matrix.MulCR(ommax, Vector.Init(1, N, 1))), d);
                Complex[] Dmax = Vector.Complex(DmaxR, Vector.ChangeSign(DmaxI));

                double[] AmaxR = Matrix.MulMC(Matrix.Cos(Matrix.MulCR(ommax, Vector.Init(0, N, 1))), a);
                double[] AmaxI = Matrix.MulMC(Matrix.Sin(Matrix.MulCR(ommax, Vector.Init(0, N, 1))), a);
                Complex[] Amax = Vector.Complex(AmaxR, Vector.ChangeSign(AmaxI));

                int[] Iviol = Vector.FindGt(Vector.Sub(Vector.Abs(Dmax), Vector.Abs(Amax)), 0);

                double[] omviol = Vector.Selection(ommax, Iviol);
                int nviol = Iviol.Length;

                Complex[] Dviol = Vector.Selection(Dmax, Iviol);
                Complex[] Aviol = Vector.Selection(Amax, Iviol);

                // check stopping criterion
                if (nviol == 0 || Vector.AllLess(Vector.Sub(Vector.Abs(Dmax), Vector.Abs(Amax)), Math.Max(Vector.Max(Vector.Scale(Vector.Abs(Amax), tol)), se)))
                    break;

                cnt = cnt + 1;

                // formulate new constraints
                double[] PDviol = Vector.Angle(Dviol);

                double[,] B = Matrix.MulMMEE(Matrix.MulCR(Vector.Init(omviol.Length, 1), R), Matrix.Cos(Matrix.Add(Matrix.MulCR(omviol, Vector.Init(1, N, 1)), Matrix.MulCR(PDviol, Vector.Init(N, 1)))));

                double[] C = Vector.Abs(Aviol);

                // solve subproblem
                B = Matrix.ConcatC(Bact, B);
                C = Vector.Concat(cact, C);

                double[] lam = null;
                QP qp = new QP();
                //public void Solve(double[,] Q, double[] c, double[,] A, double[] b, out double[] x, out double[] my, ref string how)
                //for (int k1 = 0; k1 < 7; k1++)
                //    Console.Write("{0,20:f10}", delta[k1]);
                //Console.WriteLine();
                how = "not ok";
                qp.Solve(H, f, B, C, out delta, out lam, ref how);

                if (how == "ok")
                {
                    //Console.WriteLine(how);
                    break;
                }

                // find active constraints
                int[] act = Vector.FindGt(lam, 0);
                Bact = Matrix.Selection(B, act);
                cact = Vector.Selection(C, act);

            }

            // add numerator coefficient update
            if (delta.Length == N)
                delta = Vector.Concat(delta, Vector.Sub(Matrix.MulMC(Matrix.Invert(H22), f2), Matrix.MulMC(Matrix.Transpose(Hh), delta)));
            //for (int k1 = 0; k1 < 7; k1++)
            //    Console.Write("{0,20:f10}", delta[k1]);
            //Console.WriteLine();

        }

        private void lslevin(int N, double[] om, Complex[] D, double[] W, double[] h)
        {
            //function h = lslevin (N ,om, D, W)
            //% Complex Least Squares FIR filter design using Levinson' s algorithm
            //%
            //% h filter impulse response
            //% N filter length
            //% om frequency grid (0 <= om <= pi)
            //% D complex desired frequenccy response on the grid om
            //% W positive weighting function on the grid om

            int L = om.Length;
            Complex[] a = new Complex[N];
            Complex[] b = new Complex[N];
            //% Set up vectors for quadratic objective function
            //% (avoid building matrices)
            Complex[] dvec = (Complex[])D.Clone();
            Complex[] evec = Vector.Init(L, new Complex(1, 0));
            Complex[] e1 = Vector.Complex(Vector.Cos(om), Vector.Sin(om));
            for (int i = 0; i < N; i++)
            {
                a[i] = new Complex(Vector.Dot(W, Vector.Real(evec)), 0);
                b[i] = new Complex(Vector.Dot(W, Vector.Real(dvec)), 0);

                evec = Vector.Mul(evec, e1);
                dvec = Vector.Mul(dvec, e1);
            }
            a = Vector.Scale(a, 1.0 / L);
            b = Vector.Scale(b, 1.0 / L);

            Complex[] a1 = new Complex[2];
            Complex[] b1 = new Complex[2];
            Complex[] h1 = new Complex[2];
            a1[0] = new Complex(1, 0);
            a1[1] = new Complex(2, 7);
            b1[0] = new Complex(3, 10);
            b1[1] = new Complex(41, 13);

            levin(a, b, h);

            Complex z1 = (b1[0] * Complex.Conjugate(a1[1]) - b1[1] * a1[0]) / (a1[1] * Complex.Conjugate(a1[1]) - a1[0] * a1[0]);
            Complex z0 = (b1[0] - a1[1] * z1) / a1[0];
        }

        private void levin(Complex[] A, Complex[] B, double[] x)
        {
            // function x = levin(a ,b)
            // solves system of complex linear equations toeplitz (a)*x = b
            // using Levinson's algorithm
            // a ... first row of positive definite Hermitian Toeplitz matrix
            // b ... right hand side vector

            int N = A.Length;
            Complex[] t = new Complex[N];
            t[0] = new Complex(1, 0);
            double alpha = A[0].re;
            x[0] = (B[0] / A[0]).re;
            Complex[] temp = new Complex[N];

            for (int i = 1; i < N; i++)
            {
                Complex c = new Complex(0, 0);
                for (int j = 0; j < i; j++)
                    c += -Complex.Conjugate(A[i - j]) * t[j] / alpha;

                t[i] = new Complex(0, 0);
                for (int j = 0; j < i + 1; j++)
                    temp[j] = t[j] + c * Complex.Conjugate(t[i - j]);
                for (int j = 0; j < i + 1; j++)
                    t[j] = temp[j];

                alpha = alpha * (1 - Complex.AbsSqr(c));

                c = B[i] / alpha;
                for (int j = 0; j < i; j++)
                    c += -Complex.Conjugate(A[i - j]) * x[j] / alpha;

                x[i] = 0;
                for (int j = 0; j < i + 1; j++)
                    temp[j].re = x[j] + (c * Complex.Conjugate(t[i - j])).re;
                for (int j = 0; j < i + 1; j++)
                    x[j] = temp[j].re;

            }
        }


        private int[] locmax(double[] A)
        {
            List<int> list = new List<int>();
            if (A[0] > A[1])
                list.Add(0);
            for (int i = 1; i < A.Length - 1; i++)
            {
                if (A[i] > A[i - 1] && A[i] > A[i + 1])
                    list.Add(i);
            }
            if (A[A.Length - 1] > A[A.Length - 2])
                list.Add(A.Length - 1);

            return list.ToArray();
        }

    }

    public class Vector
    {
        public static int[] Find(double[] v)
        {
            List<int> indexList = new List<int>();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != 0)
                    indexList.Add(i);
            }

            return indexList.ToArray();
        }

        public static int[] FindGt(double[] v, double limit)
        {
            List<int> indexList = new List<int>();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > limit)
                    indexList.Add(i);
            }

            return indexList.ToArray();
        }

        public static bool All(double[] v)
        {
            bool found = false;
            foreach (double x in v)
            {
                if (x == 0)
                {
                    found = true;
                    break;
                }
            }

            return !found;
        }

        public static bool AllLess(double[] v, double max)
        {
            bool found = false;
            foreach (double x in v)
            {
                if (x > max)
                {
                    found = true;
                    break;
                }
            }

            return !found;
        }

        public static double[] SubVector(double[] v, int index0, int index1)
        {
            double[] returnValue;

            if (index0 <= index1)
            {
                returnValue = new double[index1 - index0 + 1];

                for (int i = 0; i < returnValue.Length; i++)
                    returnValue[i] = v[index0 + i];
            }
            else
            {
                returnValue = new double[index0 - index1 + 1];

                for (int i = 0; i < returnValue.Length; i++)
                    returnValue[i] = v[index0 - i];
            }
            return returnValue;
        }

        public static double[] Selection(double[] v, int[] indices)
        {
            double[] returnValue = new double[indices.Length];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
                returnValue[count++] = v[indices[i]];

            return returnValue;
        }

        public static Complex[] Selection(Complex[] v, int[] indices)
        {
            Complex[] returnValue = new Complex[indices.Length];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
                returnValue[count++] = v[indices[i]];

            return returnValue;
        }

        public static double[] Concat(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length + v1.Length];

            for (int i = 0; i < v0.Length; i++)
                returnValue[i] = v0[i];

            for (int i = 0; i < v1.Length; i++)
                returnValue[v0.Length + i] = v1[i];

            return returnValue;
        }

        public static double[] Init(double start, double end, double increment)
        {
            double[] returnValue = new double[(int)((end - start) / increment) + 1];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = start + increment * i;

            return returnValue;
        }

        public static double[] Init(int n, double value)
        {
            double[] returnValue = new double[n];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = value;

            return returnValue;
        }

        public static Complex[] Init(int n, Complex value)
        {
            Complex[] returnValue = new Complex[n];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = value;

            return returnValue;
        }

        public static double[] Sqrt(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Sqrt(input[i]);

            return returnValue;
        }

        public static double[] ChangeSign(double[] d)
        {
            double[] returnValue = new double[d.Length];

            for (int i = 0; i < d.Length; i++)
                returnValue[i] = -d[i];

            return returnValue;
        }

        public static Complex[] ChangeSign(Complex[] c)
        {
            Complex[] returnValue = new Complex[c.Length];

            for (int i = 0; i < c.Length; i++)
                returnValue[i] = new Complex(-c[i].re, -c[i].im);

            return returnValue;
        }

        public static Complex[] Conjugate(Complex[] input)
        {
            Complex[] returnValue = new Complex[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = JH.Applications.Complex.Conjugate(input[i]);

            return returnValue;
        }

        public static double[] Real(Complex[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i].re;

            return returnValue;
        }

        public static double[] Imag(Complex[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i].im;

            return returnValue;
        }

        public static double[] Sqr(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Pow(input[i], 2);

            return returnValue;
        }

        public static double Max(double[] input)
        {
            double max = double.MinValue;

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] > max)
                    max = input[i];
            }

            return max;
        }

        public static double[] Abs(Complex[] input)
        {
            double[] abs = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                abs[i] = Math.Sqrt(Math.Pow(input[i].re, 2) + Math.Pow(input[i].im, 2));

            return abs;
        }

        public static double[] Angle(Complex[] v)
        {
            double[] returnValue = new double[v.Length];

            for (int i = 0; i < v.Length; i++)
                returnValue[i] = Math.Atan2(v[i].im, v[i].re);

            return returnValue;
        }

        public static double[] Scale(double[] input, double scale)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i] * scale;

            return returnValue;
        }

        public static Complex[] Scale(Complex[] input, double scale)
        {
            Complex[] returnValue = new Complex[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = input[i] * scale;

            return returnValue;
        }

        public static double[] Add(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] + v1[i];
            }

            return returnValue;
        }

        public static Complex[] Add(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] + v1[i];
            }

            return returnValue;
        }

        public static Complex[] Sub(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] - v1[i];
            }

            return returnValue;
        }

        public static double[] Sub(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] - v1[i];
            }

            return returnValue;
        }

        public static double Dot(double[] v0, double[] v1)
        {
            double returnValue = 0;

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue += v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex Dot(Complex[] v0, Complex[] v1)
        {
            Complex returnValue = new Complex(0, 0);

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue += v0[i] * v1[i];
            }

            return returnValue;
        }

        public static double[] Mul(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex[] Mul(Complex[] v0, double[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex[] Mul(double[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static Complex[] Mul(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
            {
                returnValue[i] = v0[i] * v1[i];
            }

            return returnValue;
        }

        public static double[] Div(double[] v0, double[] v1)
        {
            double[] returnValue = new double[v0.Length];

            for (int i = 0; i < v0.Length; i++)
                returnValue[i] = v0[i] / v1[i];

            return returnValue;
        }

        public static Complex[] Div(double[] d, Complex[] c)
        {
            Complex[] returnValue = new Complex[d.Length];

            for (int i = 0; i < d.Length; i++)
                returnValue[i] = d[i] / c[i];

            return returnValue;
        }

        public static Complex[] Div(Complex[] c, double[] d)
        {
            Complex[] returnValue = new Complex[c.Length];

            for (int i = 0; i < c.Length; i++)
                returnValue[i] = c[i] / d[i];

            return returnValue;
        }

        public static Complex[] Div(Complex[] v0, Complex[] v1)
        {
            Complex[] returnValue = new Complex[v0.Length];

            for (int i = 0; i < v0.Length; i++)
                returnValue[i] = v0[i] / v1[i];

            return returnValue;
        }

        public static double[] Cos(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Cos(input[i]);

            return returnValue;
        }

        public static double[] Sin(double[] input)
        {
            double[] returnValue = new double[input.Length];

            for (int i = 0; i < input.Length; i++)
                returnValue[i] = Math.Sin(input[i]);

            return returnValue;
        }

        public static Complex[] Complex(double[] re, double[] im)
        {
            Complex[] returnValue = new Complex[re.Length];

            for (int i = 0; i < re.Length; i++)
                returnValue[i] = new Complex(re[i], im[i]);

            return returnValue;
        }

        public static Complex[] Roots(double[] input)
        {
            int degree = input.Length - 1;
            Complex[] roots = new Complex[degree];

            PolynomialRootFinder pr = new PolynomialRootFinder();

            pr.FindRootsReverse(input, roots, out degree);

            return roots;
        }

        public static Complex[] FrequencyResponse(double[] a, double[] omega)
        {
            Complex[] H = new Complex[omega.Length];

            for (int i = 0; i < omega.Length; i++)
                for (int j = 0; j < a.Length; j++)
                {
                    H[i] += a[j] * new Complex(Math.Cos(omega[i] * j), -Math.Sin(omega[i] * j));
                }

            return H;
        }

    }

    public class Matrix
    {
        public static double[,] Real(Complex[,] m)
        {
            double[,] returnValue = new double[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r, c] = m[r, c].re;

            return returnValue;
        }

        public static double[,] Imag(Complex[,] m)
        {
            double[,] returnValue = new double[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r, c] = m[r, c].im;

            return returnValue;
        }

        public static double[,] MulCR(double[] vc, double[] vr)
        {
            double[,] returnValue = new double[vc.Length, vr.Length];

            for (int r = 0; r < vc.Length; r++)
                for (int c = 0; c < vr.Length; c++)
                    returnValue[r, c] = vc[r] * vr[c];

            return returnValue;
        }

        public static Complex MulRC(Complex[] v0, Complex[] v1)
        {
            Complex returnValue = new Complex(0, 0);

            for (int r = 0; r < v0.Length; r++)
                returnValue += v0[r] * v1[r];

            return returnValue;
        }

        public static double MulRC(double[] v0, double[] v1)
        {
            double returnValue = 0;

            for (int r = 0; r < v0.Length; r++)
                returnValue += v0[r] * v1[r];

            return returnValue;
        }

        public static Complex MulRC(Complex[] v0, double[] v1)
        {
            Complex returnValue = new Complex(0, 0);

            for (int r = 0; r < v0.Length; r++)
                returnValue += v0[r] * v1[r];

            return returnValue;
        }

        public static Complex[] MulMC(Complex[,] m, double[] v)
        {
            Complex[] returnValue = new Complex[m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r] += m[r, c] * v[c];

            return returnValue;
        }

        public static double[] MulMC(double[,] m, double[] v)
        {
            double[] returnValue = new double[m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r] += m[r, c] * v[c];

            return returnValue;
        }

        public static double[] MulRM(double[] v, double[,] m)
        {
            double[] returnValue = new double[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[r] += m[r, c] * v[r];

            return returnValue;
        }

        public static Complex[] MulRM(Complex[] v, Complex[,] m)
        {
            Complex[] returnValue = new Complex[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[c] += m[r, c] * v[r];

            return returnValue;
        }

        public static double[] MulCMD(double[] v, double[,] m)
        {
            double[] returnValue = new double[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[c] += m[r, c] * v[c];

            return returnValue;
        }

        public static Complex[,] MulCM(Complex[] v, Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(0), m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[r, c] = m[r, c] * v[r];

            return returnValue;
        }

        public static double[,] MulMMEE(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m1.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                    returnValue[r, c] = m0[r, c] * m1[r, c];

            return returnValue;
        }

        public static Complex[,] MulMM(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m1.GetLength(1)];

            for (int c1 = 0; c1 > m1.GetLength(1); c1++)
                for (int r = 0; r < m0.GetLength(0); r++)
                    for (int c = 0; c < m0.GetLength(1); r++)
                        returnValue[r, c1] += m0[r, c] * m1[c, c1];

            return returnValue;
        }

        public static double[,] MulMM(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m1.GetLength(1)];

            for (int c1 = 0; c1 < m1.GetLength(1); c1++)
                for (int r = 0; r < m0.GetLength(0); r++)
                    for (int c = 0; c < m0.GetLength(1); c++)
                        returnValue[r, c1] += m0[r, c] * m1[c, c1];

            return returnValue;
        }

        public static double[,] Selection(double[,] m, int[] indices)
        {
            double[,] returnValue = new double[indices.Length, m.GetLength(1)];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                    returnValue[count, j] = m[indices[i], j];
                count++;
            }
            return returnValue;
        }

        public static Complex[,] Transpose(Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(1), m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[c, r] = m[r, c];

            return returnValue;
        }

        public static double[,] Transpose(double[,] m)
        {
            double[,] returnValue = new double[m.GetLength(1), m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[c, r] = m[r, c];

            return returnValue;
        }

        public static Complex[,] Conjugate(Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); r++)
                    returnValue[r, c] = JH.Applications.Complex.Conjugate(m[r, c]);

            return returnValue;
        }

        public static Complex[,] Complex(double[,] m0, double[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c].re = m0[r, c];
                    returnValue[r, c].im = m1[r, c];
                }

            return returnValue;
        }

        public static Complex[,] ConcatR(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m0.GetLength(1) + m1.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c];
                }

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m1.GetLength(1); c++)
                {
                    returnValue[r, c + m0.GetLength(1)] = m1[r, c];
                }

            return returnValue;
        }

        public static Complex[,] ConcatC(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0) + m1.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c];
                }

            for (int r = 0; r < m1.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r + m0.GetLength(0), c] = m1[r, c];
                }

            return returnValue;
        }

        public static double[,] ConcatC(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0) + m1.GetLength(0), m1.GetLength(1)];

            for (int r = 0; r < m0.GetLength(0); r++)
                for (int c = 0; c < m0.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c];
                }

            for (int r = 0; r < m1.GetLength(0); r++)
                for (int c = 0; c < m1.GetLength(1); c++)
                {
                    returnValue[r + m0.GetLength(0), c] = m1[r, c];
                }

            return returnValue;
        }

        public static Complex[,] SubMatrixC(Complex[,] m0, int start, int end)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), end - start + 1];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c + start];
                }

            return returnValue;
        }

        public static double[,] SubMatrixMM(double[,] m0, int r1, int c1, int r2, int c2)
        {
            double[,] returnValue = new double[r2 - r1 + 1, c2 - c1 + 1];

            for (int r = r1; r < r2 + 1; r++)
                for (int c = c1; c < c2 + 1; c++)
                {
                    returnValue[r - r1, c - c1] = m0[r, c];
                }

            return returnValue;
        }

        public static double[,] Add(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c] + m1[r, c];
                }

            return returnValue;
        }

        public static double[,] Sub(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c] - m1[r, c];
                }

            return returnValue;
        }

        public static double[,] Scale(double[,] m0, double scale)
        {
            double[,] returnValue = new double[m0.GetLength(0), m0.GetLength(1)];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    returnValue[r, c] = m0[r, c] * scale;
                }

            return returnValue;
        }

        public static double[,] Unit(int size)
        {
            double[,] returnValue = new double[size, size];

            for (int r = 0; r < returnValue.GetLength(0); r++)
                for (int c = 0; c < returnValue.GetLength(1); c++)
                {
                    if (r == c)
                        returnValue[r, c] = 1;
                }

            return returnValue;
        }

        public static double[,] Invert(double[,] A)
        {
            int N = A.GetLength(0);
            if (N != A.GetLength(1))
                throw new Exception();

            double[,] returnValue = new double[N, N];
            double[] r;
            SolveNbyN solve = new SolveNbyN();

            for (int i = 0; i < N; i++)
            {
                double[,] Aa = (double[,])A.Clone();
                double[] c = new double[N];
                c[i] = 1;
                solve.Solve(N, Aa, c, out r);
                for (int j = 0; j < N; j++)
                {
                    returnValue[j, i] = r[j];
                }
            }

            return returnValue;
        }

        public static double[,] ChangeSign(double[,] input)
        {
            double[,] returnValue = new double[input.GetLength(0), input.GetLength(1)];

            for (int i = 0; i < input.GetLength(0); i++)
                for (int j = 0; j < input.GetLength(1); j++)
                    returnValue[i, j] = -input[i, j];

            return returnValue;
        }

        public static double[,] Cos(double[,] input)
        {
            double[,] returnValue = new double[input.GetLength(0), input.GetLength(1)];

            for (int i = 0; i < input.GetLength(0); i++)
                for (int j = 0; j < input.GetLength(1); j++)
                    returnValue[i, j] = Math.Cos(input[i, j]);

            return returnValue;
        }

        public static double[,] Sin(double[,] input)
        {
            double[,] returnValue = new double[input.GetLength(0), input.GetLength(1)];

            for (int i = 0; i < input.GetLength(0); i++)
                for (int j = 0; j < input.GetLength(1); j++)
                    returnValue[i, j] = Math.Sin(input[i, j]);

            return returnValue;
        }


    }
}
