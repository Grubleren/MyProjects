using System;
using System.Windows.Forms;
using System.Collections;

using User.Ipp_Wrapper;

namespace IIRDesign
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int noFreq = 1024;
            int M = 4;
            int N = 4;
            double[] om = new double[noFreq];
            Complex[] D = new Complex[noFreq];
            double[] W = new double[noFreq];
            double r = 0.8;
            double[] a0 = new double[N];
            double[] b = new double[M];
            double[] a = new double[N];
            double error12 = 0.01;

            mpiir_l2(M, N, om, D, W, r, a0, b, a, ref error12);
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
        private void mpiir_l2(int M, int N, double[] om, Complex[] D, double[] W, double r, double[] a0, double[] b, double[] a, ref double error12)
        {
            double[] srW = Vector.Sqrt(W);

            Complex[,] EMA = Matrix.Complex(Matrix.MulCR(Vector.Cos(om), Vector.Init(0, N, 1)), Matrix.MulCR(Vector.Sin(om), Vector.Init(0, -N, -1)));
            Complex[,] EMB = Matrix.Complex(Matrix.MulCR(Vector.Cos(om), Vector.Init(0, M, 1)), Matrix.MulCR(Vector.Sin(om), Vector.Init(0, -M, -1)));
            double tol = 1e-4;
            double alpha = 0.5;
            Console.WriteLine("ERROR    MAX.RADIUS    STEP    SLOPE");

            // initial solution

            int ini = 0;
            if (a0 != null)
            {
                a = a0;
                if (a.Length != N + 1)
                    ini = 1;
                else if (a[1] == 0)
                    ini = 1;
                else if (Vector.Max(Vector.Abs(Vector.Roots(a))) > r)
                    ini = 1;
                else
                {
                    if (a[1] != 1)
                    {
                        a = Vector.Scale(a, 1 / a[1]);
                    }

                    Complex[] A = Vector.FrequencyResponse(a, Vector.Init(1, 1, 1), om);
                    lslevin(M + 1, om, Vector.Mul(A, D), Vector.Div(W, Vector.Abs(A)), b);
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

            // iterate (outer loop)
            while (true)
            {

                // compute complex error, Jacobian, and objective function value
                Complex[] A = Matrix.MulMC(EMA, a);
                Complex[] B = Matrix.MulMC(EMB, b);
                Complex[] H = Vector.Div(B, A);
                Complex[] E = Vector.Mul(srW, Vector.Sub(D, H));
                double l2error = Matrix.MulRC(Vector.Conjugate(E), E).re;
                if (N < 1)
                    break;

                Complex[] vec1 = Vector.Div(srW, A);
                Complex[] vec2 = Vector.Mul(Vector.ChangeSign(vec1), H);
                Complex[,] J = Matrix.ConcatR(Matrix.MulCM(vec2, Matrix.SubMatrixC(EMA, 2, N + 1)), Matrix.MulCM(vec1, EMB));

                // compute search direction
                double[] delta0 = delta;
                string how;

                update(J, E, a, r, M, N, delta, out how);

                if (how != "ok")
                {
                    delta = delta0;
                    break;
                }

                // update solution
                x = Vector.Add(x, Vector.Scale(delta, alpha));
                a = Vector.Concat(Vector.Init(1, 1, 1), Vector.SubVector(x, 1, N));
                b = Vector.SubVector(x, N + 1, M + N + 1);

                // display results
                double step = Math.Sqrt(Matrix.MulRC(delta, delta) / Matrix.MulRC(x, x));
                double pr = Vector.Max(Vector.Abs(Vector.Roots(a)));
                double slope = -2 * (Matrix.MulRC(Matrix.MulRM(E, J), delta)).re / l2error;
                Console.WriteLine("sprintf(’\b \b //5.3e //5.3e //5.3e //5.3e’,l2error,pr,step,slope)");

                // check stopping criterion
                if ((step < tol & Math.Abs(slope) < tol) || pr > r)
                    break;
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
        private void update(Complex[,] J, Complex[] E, double[] a, double r, int M, int N, double[] delta, out string how)
        {
            double tol = 1e-6;
            double se = Math.Sqrt(double.MinValue);
            int itmax = 10;
            int cnt = 0;
            how = "ok";

            int nfft = 2 ^ 10;
            double[] om = Vector.Scale(Vector.Init(0, nfft / 2, 1), 2 * Math.PI / nfft);

            double[] rVec = new double[N + 1];
            for (int i = 0; i < rVec.Length; i++)
                rVec[i] = Math.Pow(r, -i);

            a = Vector.Mul(a, rVec);
            Complex[] aExt = new Complex[nfft];
            for (int i = 0; i < N + 1; i++)
                aExt[i].re = a[i];

            FFT fft = new FFT();
            fft.Init(nfft, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(aExt);

            double[] A = Vector.Abs(aExt);
            A = Vector.SubVector(A, 0, nfft / 2);

            Complex[] raComplex = Vector.Mul(aExt, Vector.Conjugate(aExt));
            fft.FftInverse(raComplex);

            double[] ra = Vector.SubVector(Vector.Real(raComplex), 1, N);
            double[] nra = Vector.Mul(Vector.Init(1, N, 1), ra);
            double[] n2ra = Vector.Mul(Vector.Init(1, N, 1), nra);

            double[] R = new double[N];
            for (int i = 0; i < R.Length; i++)
                R[i] = Math.Pow(r, -(i + 1));
            double[] Bact = null;
            double[] cact = null;

            // solve unconstrained problem
            double[,] J1 = Matrix.ConcatC(Matrix.Real(J), Matrix.Imag(J));
            double[] E1 = Vector.Concat(Vector.Real(E), Vector.Imag(E));

            double[,] H = Matrix.MulMM(Matrix.Transpose(J1), J1);

            H = Matrix.Add(H, Matrix.Scale(Matrix.Unit(H.GetLength(0)), se));

            double[] f = Matrix.MulMC(Matrix.Transpose(J1), E1);
            delta = solveNbyN(H, f);

            // compute matrices and vectors for qp-subproblems
            double[,] H11 = Matrix.SubMatrixMM(H, 1, N, 1, N);
            double[,] H12 = Matrix.SubMatrixMM(H, 1, N, N + 1, M + N + 1);
            double[,] H22 = Matrix.SubMatrixMM(H, N + 1, M + N + 1, N + 1, M + N + 1);

            double[,] Hh = Matrix.MulMM(Matrix.Invert(H12), H22);
            H = Matrix.Sub(H11, Matrix.MulMM(Hh, Matrix.Transpose(H12)));
            H = Matrix.Scale(Matrix.Add(H, Matrix.Transpose(H)), 0.5);

            double[] f1 = Vector.SubVector(f, 1, N);
            double[] f2 = Vector.SubVector(f, N + 1, M + N + 1);
            f = Vector.Sub(Matrix.MulMC(Hh, f2), f1);

            // iterate
            while (cnt < 50)
            {
                // compute error maxima on a grid
                double[] d = Vector.SubVector(delta, 0, N - 1);
                d = Vector.Mul(d, R);

                aExt = new Complex[nfft];
                for (int i = 0; i < N + 1; i++)
                    aExt[i].re = d[i];

                fft.FftForward(aExt);
                double[] D = Vector.Abs(aExt);
                D = Vector.SubVector(D, 1, nfft / 2 + 1);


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
                    for (int i = 0; i < N + 1; i++)
                        aExt[i].re = d[i];

                    fft.FftForward(aExt);

                    Complex[] rdComplex = Vector.Mul(aExt, Vector.Conjugate(aExt));
                    fft.FftInverse(rdComplex);

                    double[] rd = Vector.SubVector(Vector.Real(rdComplex), 1, N);

                    nrd = Vector.Mul(Vector.Init(1, N - 1, 1), Vector.SubVector(rd, 2, N));
                    n2rd = Vector.Mul(Vector.Init(1, N - 1, 1), nrd);
                }

                for (int i = 0; i < itmax; i++)
                {
                    double[] Mc = Vector.Cos(Vector.Mul(ommax, Vector.Init(1, N, 1)));
                    double[] Ms = Vector.Sin(Vector.Mul(ommax, Vector.Init(1, N, 1)));

                    double[] gp = Vector.Mul(Vector.ChangeSign(Ms), nra);
                    double[] gpp = Vector.Mul(Vector.ChangeSign(Mc), n2ra);

                    if (N > 1)
                    {
                        gp = Vector.Add(gp, Vector.Mul(Vector.SubVector(Ms, 1, N - 1), nrd));
                        gpp = Vector.Add(gpp, Vector.Mul(Vector.SubVector(Mc, 1, N - 1), n2rd));
                    }


                    int[] Ipp = Vector.Find(gpp);
                    if (Ipp.Length == 0)
                        break;

                    ommax = Vector.Sub(Vector.Selection(ommax, Ipp), Vector.Div(Vector.Selection(gp, Ipp), Vector.Selection(gpp, Ipp)));
                }

                // find violating maxima
                double[] DmaxR = Vector.Mul(Vector.Cos(Vector.Mul(ommax, Vector.Init(1, N, 1))), d);
                double[] DmaxI = Vector.Mul(Vector.Sin(Vector.Mul(ommax, Vector.Init(1, N, 1))), d);
                Complex[] Dmax = Vector.Complex(DmaxR, Vector.ChangeSign(DmaxI));

                double[] AmaxR = Vector.Mul(Vector.Cos(Vector.Mul(ommax, Vector.Init(0, N, 1))), a);
                double[] AmaxI = Vector.Mul(Vector.Sin(Vector.Mul(ommax, Vector.Init(0, N, 1))), a);
                Complex[] Amax = Vector.Complex(AmaxR, Vector.ChangeSign(AmaxI));

                int[] Iviol = Vector.FindGt(Vector.Sub(Vector.Abs(Dmax), Vector.Abs(Amax)), 0);

                double[] omviol = Vector.Selection(ommax, Iviol);
                int nviol = Iviol.Length;

                Complex[] Dviol = Vector.Selection(Dmax, Iviol);
                Complex[] Aviol = Vector.Selection(Amax, Iviol);

                // check stopping criterion
                if (nviol != 0 || Vector.Max(Vector.Sub(Vector.Abs(Dmax), Vector.Abs(Amax))) <= Math.Max(Vector.Max(Vector.Scale(Vector.Abs(Amax), tol)), se))
                    break;

                cnt = cnt + 1;

                // formulate new constraints
                double[] PDviol = Vector.Angle(Dviol);

                double[] B = Vector.Mul(Vector.SubVector(R, 1, N), Vector.Add(Vector.Cos(Vector.Mul(omviol, Vector.Init(1, N, 1))), Vector.SubVector(PDviol, N, 1)));

                double[] c = Vector.Abs(Aviol);

                // solve subproblem
                B = Vector.Concat(Bact, B);
                c = Vector.Concat(cact, c);

                double[] lam = null;
                qp(H, f, B, c, delta, lam, ref how);

                if (how != "ok")
                    break;

                // find active constraints
                int[] act = Vector.FindGt(lam, 0);
                Bact = Vector.Selection(B, act);
                cact = Vector.Selection(c, act);

            }

            // add numerator coefficient update
            if (delta.Length == N)
                delta = Vector.Concat(delta, Vector.Sub(Matrix.MulMC(Matrix.Invert(H22), f2), Matrix.MulMC(Matrix.Transpose(Hh), delta)));

        }

        private void lslevin(int M1, double[] om, Complex[] D, double[] W, double[] b)
        {
        }

        private double[] solveNbyN(double[,] A, double[] B)
        {
            double[] X = new double[B.Length];

            return X;
        }

        private int[] locmax(double[] A)
        {
            int[] X = null;

            return X;
        }

        private void qp(double[,] H, double[] f, double[] B, double[] c, double[] delta, double[] lam, ref string how)
        {
        }

    }

    public class Vector
    {
        public static int[] Find(double[] v)
        {
            ArrayList indexList = new ArrayList();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] != 0)
                    indexList.Add(i);
            }

            int[] indexArray = new int[indexList.Count];

            for (int i = 0; i < indexList.Count; i++)
                indexArray[i] = indexArray[i];

            return indexArray;
        }

        public static int[] FindGt(double[] v, double limit)
        {
            ArrayList indexList = new ArrayList();

            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > limit)
                    indexList.Add(i);
            }

            int[] indexArray = new int[indexList.Count];

            for (int i = 0; i < indexList.Count; i++)
                indexArray[i] = indexArray[i];

            return indexArray;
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

        public static double[] SubVector(double[] v, int index0, int index1)
        {
            double[] returnValue = new double[index1 - index0 + 1];

            for (int i = 0; i < returnValue.Length; i++)
                returnValue[i] = v[index0 + i];

            return returnValue;
        }

        public static double[] Selection(double[] v, int[] indices)
        {
            double[] returnValue = new double[indices.Length];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
                returnValue[count] = v[indices[i]];

            return returnValue;
        }

        public static Complex[] Selection(Complex[] v, int[] indices)
        {
            Complex[] returnValue = new Complex[indices.Length];

            int count = 0;
            for (int i = 0; i < indices.Length; i++)
                returnValue[count] = v[indices[i]];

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
                returnValue[i] = User.Ipp_Wrapper.Complex.Conjugate(input[i]);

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
            Complex[] roots = new Complex[0];
            return null; // roots;
        }

        public static Complex[] FrequencyResponse(double[] b, double[] a, double[] omega)
        {
            Complex[] H = new Complex[omega.Length];

            return null; //H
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
                    returnValue[r] = m[r, c] * v[c];

            return returnValue;
        }

        public static double[] MulMC(double[,] m, double[] v)
        {
            double[] returnValue = new double[m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); c++)
                    returnValue[r] = m[r, c] * v[c];

            return returnValue;
        }

        public static Complex[] MulRM(Complex[] v, Complex[,] m)
        {
            Complex[] returnValue = new Complex[m.GetLength(1)];

            for (int c = 0; c < m.GetLength(1); c++)
                for (int r = 0; r < m.GetLength(0); r++)
                    returnValue[r] = m[r, c] * v[r];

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

        public static Complex[,] MulMM(Complex[,] m0, Complex[,] m1)
        {
            Complex[,] returnValue = new Complex[m0.GetLength(0), m1.GetLength(1)];

            for (int c1 = 0; c1 > m1.GetLength(1); c1++)
                for (int r = 0; r < m0.GetLength(0); r++)
                    for (int c = 0; c < m0.GetLength(1); r++)
                        returnValue[r, c1] = m0[r, c] * m1[c, c1];

            return returnValue;
        }

        public static double[,] MulMM(double[,] m0, double[,] m1)
        {
            double[,] returnValue = new double[m0.GetLength(0), m1.GetLength(1)];

            for (int c1 = 0; c1 > m1.GetLength(1); c1++)
                for (int r = 0; r < m0.GetLength(0); r++)
                    for (int c = 0; c < m0.GetLength(1); r++)
                        returnValue[r, c1] = m0[r, c] * m1[c, c1];

            return returnValue;
        }

        public static Complex[,] Transpose(Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(1), m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); r++)
                    returnValue[c, r] = m[r, c];

            return returnValue;
        }

        public static double[,] Transpose(double[,] m)
        {
            double[,] returnValue = new double[m.GetLength(1), m.GetLength(0)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); r++)
                    returnValue[c, r] = m[r, c];

            return returnValue;
        }

        public static Complex[,] Conjugate(Complex[,] m)
        {
            Complex[,] returnValue = new Complex[m.GetLength(0), m.GetLength(1)];

            for (int r = 0; r < m.GetLength(0); r++)
                for (int c = 0; c < m.GetLength(1); r++)
                    returnValue[r, c] = User.Ipp_Wrapper.Complex.Conjugate(m[r, c]);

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
            double[,] returnValue = new double[m0.GetLength(0) + m1.GetLength(0), m0.GetLength(1)];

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

            for (int r = r1; r < returnValue.GetLength(0); r++)
                for (int c = c1; c < returnValue.GetLength(1); c++)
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
            double[,] returnValue = new double[A.GetLength(0), A.GetLength(1)];

            return returnValue;
        }

    }

    public class FFT
    {
        public void Init(int N, FFTFactor f)
        {
        }

        public void Free()
        {
        }

        public void FftForward(Complex[] x)
        {
        }

        public void FftInverse(Complex[] x)
        {
        }
    }
}
