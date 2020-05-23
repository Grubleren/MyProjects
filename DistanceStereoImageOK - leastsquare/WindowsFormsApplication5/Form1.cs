using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using System.IO;
using System.Threading;

using JH.Applications;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;



namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {
        int Nx;

        double[,] J;
        double[,] matrix;
        double[] vector;
        double[] f;
        double[] d;
        double[] dNew;
        double[] hlm;
        double ny = 2;
        double my;
        double tau = 1;
        double eps1 = 0;
        double eps2 = 0;
        double rho;
        bool found;
        int k;
        SolveNbyN solve;

        double[] x;
        byte[] pl;
        byte[] pr;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            FileStream sl = new FileStream("c:/users/jhee/desktop/StereoPictures/stue_left.raw", FileMode.Open, FileAccess.Read);
            FileStream sr = new FileStream("c:/users/jhee/desktop/StereoPictures/stue_right.raw", FileMode.Open, FileAccess.Read);
            BinaryReader rl = new BinaryReader(sl);
            BinaryReader rr = new BinaryReader(sr);
            FileStream si = new FileStream("c:/users/jhee/desktop/imp.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter wi = new BinaryWriter(si);

            int line = 1322;
            int Ny = 1944;
            Nx = 2592;

            pl = new byte[Nx];
            pr = new byte[Nx];

            for (int i = 0; i < line; i++)
            {
                for (int j = 0; j < Nx; j++)
                {
                    rl.ReadByte();
                    rr.ReadByte();
                }
            }
            for (int j = 0; j < Nx; j++)
            {
                pl[j] = rl.ReadByte();
                pr[j] = rr.ReadByte();
            }
            rl.Close();
            rr.Close();


            solve = new JH.Applications.SolveNbyN();

            int i1 = 1200;
            int i2 = 1500;

            x = CalcX(i1, i2);

            pictureBox2.Invalidate();

            d = new double[i2 - i1];
            f = CalcFunction(x, pl, pr, d);
            J = CalcJacobi(x, pl, pr, d);
            matrix = Matrix.MulMM(Matrix.Transpose(J), J);
            vector = Matrix.MulMC(Matrix.Transpose(J), f);
            found = Math.Abs(Vector.Max(vector)) < eps1;
            my = tau * Matrix.MaxDiagonal(matrix);
            while (!found && k < 10000)
            {
                k++;
                double[] vec = Vector.Scale(vector, -1);
                solve.Solve(Matrix.Add(matrix, Matrix.Scale(Matrix.Unit(x.Length), my)), vec, out hlm);
                if (Math.Sqrt(Vector.SumSqr(hlm) / (hlm.Length)) <= eps2 * (Math.Sqrt(Vector.SumSqr(d)) / d.Length) + eps2)
                {
                    found = true;
                }
                else
                {
                    dNew = Vector.Summa(d, hlm);
                    rho = (F(x, pl, pr, d) - F(x, pl, pr, dNew)) / L(my, hlm, vector);
                    if (rho > 0)
                    {
                        d = dNew;
                        f = CalcFunction(x, pl, pr, dNew);
                        J = CalcJacobi(x, pl, pr, dNew);
                        matrix = Matrix.MulMM(Matrix.Transpose(J), J);
                        vector = Matrix.MulMC(Matrix.Transpose(J), f);
                        //found = Math.Abs(Vector.Max(vector)) <= eps1;
                        my *= Math.Max(0.33333, 1 - Math.Pow(2 * rho - 1, 3));
                        ny = 2;
                    }
                    else
                    {
                        my *= ny;
                        ny *= 2;
                    }
                }
            }
            pictureBox1.Invalidate();
            Console.WriteLine("Finito");
        }


        double L(double my, double[] hlm, double[] vector)
        {
            double[] x = Vector.Scale(hlm, my);
            x = Vector.Summa(x, Vector.Scale(vector, -1));
            double l = Vector.Dot(hlm, x);

            return 0.5 * l;

        }

        double F(double[] x, byte[] pl, byte[] pr, double[] d)
        {
            double[] f;

            f = CalcFunction(x, pl, pr, d);

            return Vector.Sum(Vector.Sqr(f));
        }

        double[] CalcFunction(double[] x, byte[] pl, byte[] pr, double[] d)
        {
            double[] f = new double[x.Length];

            for (int i = 0; i < x.Length; i++)
                f[i] = pl[Int(x[i])] - pr[Int(x[i] + d[i])];

            return f;
        }

        double[,] CalcJacobi(double[] x, byte[] pl, byte[] pr, double[] d)
        {
            double[,] t = new double[x.Length, d.Length];

            t[0, 0] = 0;
            t[x.Length - 1, d.Length - 1] = 0;
            for (int j = 1; j < x.Length - 1; j++)
            {
                t[j, j] = 0.5 * ((pl[Int(x[j + 1])] - pr[Int(x[j + 1] + d[j + 1])]) - (pl[Int(x[j-1])] - pr[Int(x[j-1] + d[j-1])]));
            }

            return t;
        }

        double[] CalcX(int i1, int i2)
        {
            double[] x = new double[i2 - i1];

            for (int i = 0; i < i2 - i1; i++)
            {
                x[i] = i+i1;
            }
            return x;
        }

        int Int(double i)
        {
            if (i < 0)
                return 0;
            if (i > Nx)
                return Nx - 1;
            return (int)i;
        }

        void OnPaint1(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            if (x == null)
                return;

            for (int i = 0; i < x.Length - 1; i++)
            {
                float y1 = (float)((pictureBox1.Height / 2 - 10 * d[i]));
                float y2 = (float)((pictureBox1.Height / 2 - 10 * d[i + 1]));
                graphics.DrawLine(new Pen(Color.Black), i, y1, i + 1, y2);
            }
        }

        void OnPaint2(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            if (x == null)
                return;

            for (int i = 0; i < x.Length-1; i++)
            {
                float y1 = (float)(pictureBox2.Height - pl[Int(x[i])]);
                float y2 = (float)(pictureBox2.Height - pl[Int(x[i + 1])]);
                graphics.DrawLine(new Pen(Color.Black), i, y1, i + 1, y2);
            }
            for (int i = 0; i < x.Length - 1; i++)
            {
                float y1 = (float)(pictureBox2.Height - pr[Int(x[i])]);
                float y2 = (float)(pictureBox2.Height - pr[Int(x[i + 1])]);
                graphics.DrawLine(new Pen(Color.Red), i, y1, i + 1, y2);
            }
        }
    }
}