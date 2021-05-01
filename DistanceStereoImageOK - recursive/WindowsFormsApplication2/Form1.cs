using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using JH.Applications;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        int M;
        int N;
        int Nx;
        int md;
        int offsetX;
        int offsetY;
        double[][] distance;
        byte[][] pl;
        byte[][] pr;
        bool draw;
        Bitmap bitmap;
        bool running;
        int k;
        int x0;
        int y0l;
        int y0r;
        byte[,] pictureL;
        byte[,] pictureR;
        byte[,] pictureD;
        int off;
        byte[] slL;
        byte[] slR;
        byte[] stepL;
        byte[] stepR;
        int[] slopeL;
        int[] slopeR;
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

            M = 9;
            N = 1 << M;
            int Ny = 1944;
            Nx = 2592;

            pl = new byte[Ny][];
            pr = new byte[Ny][];
            distance = new double[11][];

            for (int i = 0; i < Ny; i++)
            {
                pl[i] = new byte[Nx];
                pr[i] = new byte[Nx];
            }
            for (int i = 0; i < Ny; i++)
            {
                for (int j = 0; j < Nx; j++)
                {
                    pl[i][j] = rl.ReadByte();
                    pr[i][j] = rr.ReadByte();
                }
            }
            rl.Close();
            rr.Close();

            Complex[] sliceL = new Complex[2 * N];
            Complex[] sliceR = new Complex[2 * N];
            pictureL = new byte[N, N];
            pictureR = new byte[N, N];
            pictureD = new byte[N, N];
            x0 = 1200;
            y0l = 700;
            y0r = y0l - 5;
            int L1 = 0;
            int L2 = 256;
            FFT fft = new FFT();
            fft.Init(M + 1, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    sliceL[j].re = pl[i + y0l][j + x0];
                    sliceL[j].im = 0;
                    sliceL[2 * N - 1 - j].re = 0;
                    sliceL[2 * N - 1 - j].im = 0;
                    sliceR[j].re = pr[i + y0r][j + x0];
                    sliceR[j].im = 0;
                    sliceR[2 * N - 1 - j].re = 0;
                    sliceR[2 * N - 1 - j].im = 0;
                }
                fft.FftForward(sliceL);
                fft.FftForward(sliceR);

                for (int j = L1; j < L2; j++)
                {
                    sliceL[j] *= 0.5 * (1 + Math.Cos(Math.PI * (j - L1) / (L2 - L1)));
                    sliceR[j] *= 0.5 * (1 + Math.Cos(Math.PI * (j - L1) / (L2 - L1)));
                }
                for (int j = L2; j < 2 * N; j++)
                {
                    sliceL[j].re = 0;
                    sliceL[j].im = 0;
                    sliceR[j].re = 0;
                    sliceR[j].im = 0;
                }

                fft.FftInverse(sliceL);
                fft.FftInverse(sliceR);
                for (int j = 0; j < N; j++)
                {
                    pictureL[i, j] = (byte)(Math.Round(sliceL[j].re));
                    pictureR[i, j] = (byte)(Math.Round(sliceR[j].re));
                }
            }
            List<Point> list = null;
            double[,] distMap = new double[N, N];
            double maxDist = double.MinValue;
            for (off = 0; off < N; off++)
            {
                list = new List<Point>();
                slL = new byte[N];
                slR = new byte[N];
                stepL = new byte[N];
                stepR = new byte[N];
                for (int j = 0; j < N - 1; j++)
                {
                    slL[j] = pictureL[off, j];
                    slR[j] = pictureR[off, j];
                }
                bool state = slL[0] < slL[1];
                int currentSummit;
                int prevSummit = 0;
                int k = 2;
                while (k < N)
                {
                    int slope = Math.Sign(slL[k] - slL[k - 1]);
                    if (state)
                    {
                        if (slope < 0)
                        {
                            currentSummit = k - 1;
                            for (int i = prevSummit; i < (prevSummit + currentSummit) / 2; i++)
                                stepL[i] = slL[prevSummit];
                            for (int i = (prevSummit + currentSummit) / 2; i < currentSummit; i++)
                                stepL[i] = slL[currentSummit];
                            prevSummit = currentSummit;
                            state = false;
                        }
                    }
                    else
                    {
                        if (slope > 0)
                        {
                            currentSummit = k - 1;
                            for (int i = prevSummit; i < (prevSummit + currentSummit) / 2; i++)
                                stepL[i] = slL[prevSummit];
                            for (int i = (prevSummit + currentSummit) / 2; i < currentSummit; i++)
                                stepL[i] = slL[currentSummit];
                            prevSummit = currentSummit;
                            state = true;
                        }
                    }
                    k++;
                }
                state = slR[0] < slR[1];
                prevSummit = 0;
                k = 2;
                while (k < N)
                {
                    int slope = Math.Sign(slR[k] - slR[k - 1]);
                    if (state)
                    {
                        if (slope < 0)
                        {
                            currentSummit = k - 1;
                            for (int i = prevSummit; i < (prevSummit + currentSummit) / 2; i++)
                                stepR[i] = slR[prevSummit];
                            for (int i = (prevSummit + currentSummit) / 2; i < currentSummit; i++)
                                stepR[i] = slR[currentSummit];
                            prevSummit = currentSummit;
                            state = false;
                        }
                    }
                    else
                    {
                        if (slope > 0)
                        {
                            currentSummit = k - 1;
                            for (int i = prevSummit; i < (prevSummit + currentSummit) / 2; i++)
                                stepR[i] = slR[prevSummit];
                            for (int i = (prevSummit + currentSummit) / 2; i < currentSummit; i++)
                                stepR[i] = slR[currentSummit];
                            prevSummit = currentSummit;
                            state = true;
                        }
                    }
                    k++;
                }

                slopeL = new int[N];
                slopeR = new int[N];

                for (int i = 0; i < N - 1; i++)
                {
                    slopeL[i] = stepL[i + 1] - stepL[i];
                    slopeR[i] = stepR[i + 1] - stepR[i];
                }
                int jmax = 100;
                for (int i = N - 12; i > jmax; i--)
                {
                    if (Peak(i, slopeR))
                    {
                        int min = int.MaxValue;
                        int mini = 0;
                        for (int j = 10; j < jmax; j++)
                        {
                            if (Peak(i - j, slopeL) && !InList(list, new Point(j, i)))
                            {
                                if (Math.Abs(slopeL[i - j] - slopeR[i]) < min)
                                {
                                    min = Math.Abs(slopeL[i - j] - slopeR[i]);
                                    mini = i - j;
                                }
                            }
                        }
                        if (mini > 0)
                            list.Add(new Point(i - mini, i));
                    }
                }
                double level;
                double gamma = 84 * 2500;
                int cnt = list.Count;
                if (cnt == 0)
                    continue;
                double levelStart = gamma / list[cnt - 1].X;
                int jStart = 0;
                for (int i = cnt - 1; i >= 0; i--)
                {
                    for (int j = 0; j < list[i].Y - jStart; j++)
                    {
                        level = levelStart + j * (gamma / list[i].X - levelStart) / (list[i].Y - jStart);
                        distMap[off, j + jStart] = level;
                        if (level > maxDist)
                            maxDist = level;
                    }
                    jStart = list[i].Y;
                    levelStart = gamma / list[i].X;
                }
                for (int j = list[0].Y; j < N; j++)
                {
                    level = gamma / list[0].X;
                    distMap[off, j] = level;
                    if (level > maxDist)
                        maxDist = level;
                }
            }
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    pictureD[i, j] = (byte)(255-distMap[i, j] / maxDist * 255);

            for (int i = 0; i < list.Count; i++)
                Console.WriteLine("{0}    {1}    {2}", list[i].Y, list[i].X, slopeR[list[i].Y]);

            off = -100;
            draw = true;
            pictureBox1.Invalidate();
            pictureBox2.Invalidate();
            pictureBox3.Invalidate();

        }

        bool InList(List<Point> list, Point p)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i].X == p.X && list[i].Y == p.Y)
                    return true;
            return false;
        }

        bool Peak(int i, int[] sl)
        {
            int limit = 20;

            bool p = sl[i] > limit && sl[i] > sl[i - 1] && sl[i] > sl[i + 1];
            p |= sl[i] < -limit && sl[i] < sl[i - 1] && sl[i] < sl[i + 1];
            return p;
        }

        protected void Paint1(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;

            Graphics graphics = e.Graphics;

            RectangleF r = graphics.ClipBounds;
            Pen penBlack = new Pen(Color.Black);
            Pen penRed = new Pen(Color.Red);
            float offRy = off;
            float offLy = off;
            float offLy1 = -0;
            float offRx = 0;

            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                {
                    byte rgb = pictureD[i, j];
                    graphics.DrawLine(new Pen(Color.FromArgb(rgb, rgb, rgb)), j, i, j + 1, i + 1);
                }
            graphics.DrawLine(penRed, 0, off, N, off);
            for (int j = 0; j < N - 12; j++)
            {
                //graphics.DrawLine(penBlack, j, offRy - pictureR[off, j], j + 1, offRy - pictureR[off, j + 1]);
                //graphics.DrawLine(penBlack, j, offRy - stepR[j], j + 1, offRy - stepR[j + 1]);
                graphics.DrawLine(penRed, j + offRx, offRy - slopeR[j], j + 1 + offRx, offRy - slopeR[j + 1]);
                //graphics.DrawLine(penRed, j, offLy - pictureL[off, j], j + 1, offLy - pictureL[off, j + 1]);
                //graphics.DrawLine(penRed, j, offLy - stepL[j], j + 1, offLy - stepL[j + 1]);
                //graphics.DrawLine(penRed, j, offLy + offLy1 - slopeL[j], j + 1, offLy + offLy1 - slopeL[j + 1]);
            }

        }
        protected void Paint3(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;

            Graphics graphics = e.Graphics;

            RectangleF r = graphics.ClipBounds;
            Pen penBlack = new Pen(Color.Black);
            Pen penRed = new Pen(Color.Red);
            float offRy = r.Height - 250;
            float offLy = off;
            float offLy1 = -0;
            float offRx = 0;


            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                {
                    byte rgb = pictureR[i, j];
                    graphics.DrawLine(new Pen(Color.FromArgb(rgb, rgb, rgb)), j, i, j + 1, i + 1);
                }
            graphics.DrawLine(penRed, 0, off, N, off);
            for (int j = 0; j < N - 12; j++)
            {
                //graphics.DrawLine(penBlack, j, offRy - pictureR[off, j], j + 1, offRy - pictureR[off, j + 1]);
                //graphics.DrawLine(penBlack, j, offRy - stepR[j], j + 1, offRy - stepR[j + 1]);
//                graphics.DrawLine(penBlack, j + offRx, offRy - slopeR[j], j + 1 + offRx, offRy - slopeR[j + 1]);
                //graphics.DrawLine(penRed, j, offLy - pictureL[off, j], j + 1, offLy - pictureL[off, j + 1]);
                //graphics.DrawLine(penRed, j, offLy - stepL[j], j + 1, offLy - stepL[j + 1]);
                graphics.DrawLine(penRed, j, offLy + offLy1 - slopeL[j], j + 1, offLy + offLy1 - slopeL[j + 1]);
            }

        }
        protected void Paint2(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;

            Graphics graphics = e.Graphics;
            RectangleF r = graphics.ClipBounds;
            Pen penBlack = new Pen(Color.Black);
            Pen penRed = new Pen(Color.Red);
            float offRy = r.Height - 250;
            float offLy = r.Height -250;
            float offLy1 = -0;
            float offRx = -27;

            for (int j = 0; j < N -12; j++)
            {
                //graphics.DrawLine(penBlack, j, offRy - pictureR[off, j], j + 1, offRy - pictureR[off, j + 1]);
                //graphics.DrawLine(penBlack, j, offRy - stepR[j], j + 1, offRy - stepR[j + 1]);
                graphics.DrawLine(penBlack, j + offRx, offRy - slopeR[j], j + 1 + offRx, offRy - slopeR[j + 1]);
                //graphics.DrawLine(penRed, j, offLy - pictureL[off, j], j + 1, offLy - pictureL[off, j + 1]);
                //graphics.DrawLine(penRed, j, offLy - stepL[j], j + 1, offLy - stepL[j + 1]);
                graphics.DrawLine(penRed, j, offLy+offLy1 - slopeL[j], j + 1, offLy+offLy1 - slopeL[j + 1]);
            }



        }
    }
}