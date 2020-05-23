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

namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {
        struct Dist
        {
            public byte value;
            public double dist;
        }

        Bitmap map;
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
            FileStream sl = new FileStream("c:/users/jhee/desktop/StereoPictures/left5.raw", FileMode.Open, FileAccess.Read);
            FileStream sr = new FileStream("c:/users/jhee/desktop/StereoPictures/right5.raw", FileMode.Open, FileAccess.Read);
            BinaryReader rl = new BinaryReader(sl);
            BinaryReader rr = new BinaryReader(sr);
            FileStream si = new FileStream("c:/users/jhee/desktop/imp.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter wi = new BinaryWriter(si);

            int M = 9;
            int N = 396;
            int n = 0;
            int an = Math.Abs(n);
            int p = -28;
            int side = 3;
            byte[][] pl = new byte[N][];
            byte[][] pr = new byte[N][];
            Complex[][] pli = new Complex[N][];
            Complex[][] pri = new Complex[N][];
            Dist[][] plo = new Dist[N][];
            Complex[][] pro = new Complex[N][];
            for (int i = 0; i < N; i++)
            {
                pl[i] = new byte[N];
                pr[i] = new byte[N];
                pli[i] = new Complex[N];
                pri[i] = new Complex[N];
                plo[i] = new Dist[N];
                pro[i] = new Complex[N];
            }
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    pl[i][j] = rl.ReadByte();
                    pr[i][j] = rr.ReadByte();
                    plo[i][j].value = 0;
                }
                //rl.ReadBytes(578 - 512);
                //rr.ReadBytes(578 - 512);
            }
            rl.Close();
            rr.Close();


            map = new Bitmap(512, 512);
            Graphics gr = Graphics.FromImage(map);
            for (int r = an; r < N - side-an; r++)
            {
                for (int c = 0; c < N - side; c++)
                {
                    byte min = byte.MaxValue;
                    int dist = 0;
                    for (int j = 0; j < N - side; j++)
                    {
                        byte vp = AvgDiff(side, pl, r, c, pr, r+n, j);
                        if (vp < min)
                        {
                            min = vp;
                            dist = c - j;
                        }
                    }
                    int d = 0;
                    plo[r][c].value = min;
                    plo[r][c].dist = 25100.0/((dist+N-side)/2);
                    byte vpr = (byte)(plo[r][c].dist);
                    byte vpg = vpr;
                    byte vpb = vpr;
                    if (Math.Abs(dist)<d)
                    {
                        vpr = 255;
                        vpg = 0;
                        vpb = 0;
                    }
                    gr.DrawLine(new Pen(Color.FromArgb(vpr, vpg, vpb)), c, r, c + 1, r + 1);
                }
                Invalidate();
            }
            //for (int i = 0; i < N; i++)
            //{
            //    for (int j = 0; j < N; j++)
            //    {
            //        byte vp=(byte)((plo[i][j].dist+N-side)/2);
            //        gr.DrawLine(new Pen(Color.FromArgb(vp, vp, vp)), j, i, j + 1, i + 1);
            //    }
            //}
            //Invalidate();
        }


        byte AvgDiff(int len, byte[][] pl, int il, int jl, byte[][] pr, int ir, int jr)
        {
            double sum = 0;
            try
            {
                for (int i = 0; i < len; i++)
                {
                    for (int j = 0; j < len; j++)
                    {
                        sum += Math.Pow(pl[il + i][jl + j] - pr[ir + i][jr + j], 2);
                    }
                }
                sum = Math.Sqrt(sum / len / len);
                if (sum > 255)
                    return 255;

                return (byte)(sum);
            }
            catch
            { }
            return 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics gr = e.Graphics;
            base.OnPaint(e);
            if (map != null)
                gr.DrawImage(map, 0, 0);

        }

        void Cone(int N, Complex[][] pl)
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    int i1 = i < N / 2 ? i : i - N;
                    int j1 = j < N / 2 ? j : j - N;
                    pl[i][j] *= Math.Sqrt((i1 * i1 + j1 * j1) / (N * N / 4));
                }
            }
        }
        void MinMax(int N, Complex[][] p, out double min, out double max, out int mini, out int minj, out int maxi, out int maxj)
        {
            min = double.MaxValue;
            max = double.MinValue;
            mini = 0;
            minj = 0;
            maxi = 0;
            maxj = 0;

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    double vr = p[i][j].re;
                    double vi = p[i][j].im;
                    double vp = vr * vr + vi * vi;
                    if (vp > max)
                    {
                        max = vp;
                        maxi = i;
                        maxj = j;
                    }
                    if (vp < min)
                    {
                        min = vp;
                        mini = i;
                        minj = j;
                    }
                }
            }

        }
    }
}
