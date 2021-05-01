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
        int ilmin = int.MaxValue;
        int irmin = int.MaxValue;
        int jmin = int.MaxValue;
        int ilmax = int.MinValue;
        int irmax = int.MinValue;
        int jmax = int.MinValue;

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
            FileStream sl = new FileStream("c:/users/jhee/desktop/StereoPictures/left.raw", FileMode.Open, FileAccess.Read);
            FileStream sr = new FileStream("c:/users/jhee/desktop/StereoPictures/right.raw", FileMode.Open, FileAccess.Read);
            BinaryReader rl = new BinaryReader(sl);
            BinaryReader rr = new BinaryReader(sr);
            FileStream si = new FileStream("c:/users/jhee/desktop/imp.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter wi = new BinaryWriter(si);

            int N = 512;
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
            for (int i = 0; i < 11; i++)
            {
                for (int j = 0; j < 578; j++)
                {
                    rr.ReadByte();
                }
            }
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    pl[i][j] = rl.ReadByte();
                    pr[i][j] = rr.ReadByte();
                    plo[i][j].value = 0;
                }
                rl.ReadBytes(578 - 512);
                rr.ReadBytes(578 - 512);
            }
            rl.Close();
            rr.Close();

            int dmax = 50;
            map = new Bitmap(512, 512);
            Graphics gr = Graphics.FromImage(map);
            for (int h = 0; h < 512-side; h++)
            {
                for (int d = 0; d < dmax; d++)
                {
                    for (int w = d; w < 512 - side; w++)
                    {
                        double vp = AvgDiff(side, pl, pr, w, w-d, h);
                        plo[d][w].value = (byte)(vp);
                    }
                }
                //Console.WriteLine();

                for (int d = 0; d < dmax; d++)
                    for (int w = d; w < 512; w++)
                        gr.DrawLine(new Pen(Color.FromArgb(255, plo[d][w].value, plo[d][w].value, plo[d][w].value)), w, d, w + 1, d + 1);
                Invalidate();
            }
        }


        double AvgDiff(int len, byte[][] pl, byte[][] pr, int l, int r,int h)
        {
            double suml = 0;
            double sumr = 0;
  
            for (int i = 0; i < len; i++)
            {
                for (int j = 0; j < len; j++)
                {
                    suml += pl[h + i][l + j];
                    sumr += pr[h + i][r + j];
                }
            }
            suml = suml / len / len;
            sumr = sumr / len / len;

            //Console.WriteLine("{0,10:#.0}     {1,10:#.0}", suml, sumr);
            double ret = Math.Abs(suml - sumr);

            return ret;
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
