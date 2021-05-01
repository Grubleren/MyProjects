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
        int Ny;
        byte[][] pl;
        byte[][] pr;
        byte[,] pictureL;
        byte[,] pictureR;
        byte[,] pictureD;
        Complex[] sliceL;
        Complex[] sliceR;
        double[,] distMap;
        int[] stepL;
        int[] stepR;
        int[] step1L;
        int[] step1R;
        bool draw;
        Bitmap bitmap;
        int offy = 0;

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
            FileStream stream = new FileStream("c:/users/jhee/Image/image0.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            M = 10;
            N = 1 << M;
            Ny = 240;
            Nx = 320;
            offy = 120;

            AllocateBuffers();
            CopyImageLR(reader);
            Blurring();

            List<Point> list = null;
            double maxDist = double.MinValue;
            for (int line = 0; line < Ny; line++)
            {
                list = new List<Point>();
                //for (int i = 0; i < 50; i++)
                //    pictureL[offy, i] = 100;
                //for (int i = 50; i < 70; i++)
                //    pictureL[offy, i] = 200;
                //for (int i = 70; i < 100; i++)
                //    pictureL[offy, i] = 50;
                //for (int i = 100; i < 150; i++)
                //    pictureL[offy, i] = 80;
                //for (int i = 150; i < Nx; i++)
                //    pictureL[offy, i] = 10;
                FindSummits(stepL, pictureL, line);
                FindSummits(stepR, pictureR, line);
                if (line == offy)
                    for (int i = 0; i < Nx - 1; i++)
                    {
                        step1L[i] = (pictureL[line, i + 1] - pictureL[line, i]);
                        step1R[i] = (pictureR[line, i + 1] - pictureR[line, i]);
                    }
                for (int i = 0; i < Nx - 1; i++)
                {
                    stepL[i] = (pictureL[line, i + 1] - pictureL[line, i]);
                    stepR[i] = (pictureR[line, i + 1] - pictureR[line, i]);
                }
                FindEdges(list, stepL, stepR);
                FindDistances(line, list, ref maxDist, distMap);
            }
            for (int i = 0; i < Ny; i++)
                for (int j = 0; j < Nx; j++)
                    pictureD[i, j] = (byte)(255 - distMap[i, j] / maxDist * 255);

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

        void AllocateBuffers()
        {
            distMap = new double[N, N];
            sliceL = new Complex[N];
            sliceR = new Complex[N];
            pictureL = new byte[Ny, Nx];
            pictureR = new byte[Ny, Nx];
            pictureD = new byte[Ny, Nx];
            stepL = new int[Nx];
            stepR = new int[Nx];
            step1L = new int[Nx];
            step1R = new int[Nx];

            pl = new byte[Ny][];
            pr = new byte[Ny][];
            for (int i = 0; i < Ny; i++)
            {
                pl[i] = new byte[Nx];
                pr[i] = new byte[Nx];
            }
        }

        void CopyImageLR(BinaryReader reader)
        {
            byte[] lineofimage = new byte[2 * Nx];

            for (int i = 0; i < Ny; i++)
            {
                for (int j = 0; j < 2 * Nx; j++)
                {
                    byte b1 = reader.ReadByte();
                    byte b2 = reader.ReadByte();
                    byte b3 = reader.ReadByte();
                    lineofimage[j] = (byte)((b1 + b2 + b3) / 3.0);
                }
                for (int j = 0; j < Nx; j++)
                {
                    pl[i][j] = lineofimage[j];
                    pr[i][j] = lineofimage[j + Nx];
                }
            }
            reader.Close();
        }

        void Blurring()
        {
            int L = 200;
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            for (int i = 0; i < Ny; i++)
            {
                for (int k = 0; k < N; k++)
                {
                    sliceL[k].re = 0;
                    sliceL[k].im = 0;
                    sliceR[k].re = 0;
                    sliceR[k].im = 0;
                }
                for (int j = 0; j < Nx; j++)
                {
                    sliceL[j].re = pl[i][j];
                    sliceR[j].re = pr[i][j];
                }
                //fft.FftForward(sliceL);
                //fft.FftForward(sliceR);

                //for (int j = 0; j < L; j++)
                //{
                //    sliceL[j] *= 0.5 * (1 + Math.Cos(Math.PI * j / L));
                //    sliceR[j] *= 0.5 * (1 + Math.Cos(Math.PI * j / L));
                //}
                //for (int j = L; j < N; j++)
                //{
                //    sliceL[j].re = 0;
                //    sliceL[j].im = 0;
                //    sliceR[j].re = 0;
                //    sliceR[j].im = 0;
                //}

                //fft.FftInverse(sliceL);
                //fft.FftInverse(sliceR);
                for (int j = 0; j < Nx; j++)
                {
                    pictureL[i, j] = (byte)(Math.Round(sliceL[j].re));
                    pictureR[i, j] = (byte)(Math.Round(sliceR[j].re));
                }
            }

        }

        void FindSummits(int[] step, byte[,] picture, int line)
        {
            int[] slice = new int[Nx];

            for (int j = 0; j < Nx; j++)
                slice[j] = picture[line, j];

            bool state = slice[0] < slice[1];
            int currentSummit;
            int prevSummit = 0;
            int k = 2;
            while (k < Nx)
            {
                int slope = Math.Sign(slice[k] - slice[k - 1]);
                if (state)
                {
                    if (slope < 0)
                    {
                        NewSummit(k, out currentSummit, ref prevSummit, slice, step);
                        state = false;
                    }
                }
                else
                {
                    if (slope > 0)
                    {
                        NewSummit(k, out currentSummit, ref prevSummit, slice, step);
                        state = true;
                    }
                }
                k++;
            }
            for(int i=prevSummit;i<Nx;i++)
                step[i] = slice[Nx-1];
        }

        void NewSummit(int index, out int currentSummit, ref int prevSummit, int[] slice, int[] step)
        {
            currentSummit = index - 1;
            for (int i = prevSummit; i < (prevSummit + currentSummit) / 2; i++)
                step[i] = slice[prevSummit];
            for (int i = (prevSummit + currentSummit) / 2; i < currentSummit; i++)
                step[i] = slice[currentSummit];
            prevSummit = currentSummit;

        }

        void FindEdges(List<Point> list, int[] stepL, int[] stepR)
        {
            int[] slopeL = new int[Nx];
            int[] slopeR = new int[Nx];

            for (int i = 0; i < Nx - 1; i++)
            {
                slopeL[i] = stepL[i + 1] - stepL[i];
                slopeR[i] = stepR[i + 1] - stepR[i];
            }

            int jmax = 100;
            for (int i = Nx - 1; i > jmax; i--)
            {
                if (Peak(i, slopeL))
                {
                    int min = int.MaxValue;
                    int minj = 0;
                    for (int j = 10; j < jmax; j++)
                    {
                        if (Peak(i - j, slopeR) && !InList(list, new Point(j, i)))
                        {
                            int absVal = Math.Abs(slopeL[i - j] - slopeL[i]);
                            if (absVal < min)
                            {
                                min = absVal;
                                minj = j;
                            }
                        }
                    }
                    if (minj > 0)
                        list.Add(new Point(i, minj));
                }
            }
        }

        bool FindDistances(int line, List<Point> list, ref double maxDist, double[,] distMap)
        {
            double level;
            double gamma = 84 * 250;
            int cnt = list.Count;
            if (cnt == 0)
                return false;
            double levelStart = gamma / list[0].X;
            int jStart = 0;
            for (int i = 0; i < cnt; i++ )
            {
                for (int j = 0; j < list[i].Y - jStart; j++)
                {
                    level = levelStart + j * (gamma / list[i].X - levelStart) / (list[i].Y - jStart);
                    distMap[line, j + jStart] = level;
                    if (level > maxDist)
                        maxDist = level;
                }
                jStart = list[i].Y;
                levelStart = gamma / list[i].X;
            }
            for (int j = list[cnt-1].Y; j < Nx; j++)
            {
                level = gamma / list[cnt-1].X;
                distMap[line, j] = level;
                if (level > maxDist)
                    maxDist = level;
            }
            return true;
        }

        protected void Paint1(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;

            Graphics graphics = e.Graphics;

            RectangleF r = graphics.ClipBounds;
            Pen penBlack = new Pen(Color.Black);
            Pen penRed = new Pen(Color.Red);
            float offRy = offy;
            float offLy = offy+180;
 
            for (int i = 0; i < Ny; i++)
                for (int j = 0; j < Nx; j++)
                {
                    byte rgb = pictureL[i, j];
                    graphics.DrawLine(new Pen(Color.FromArgb(rgb, rgb, rgb)), j, i, j + 1, i + 1);
                }
            graphics.DrawLine(penRed, 0, offy, N, offy);
            for (int j = 0; j < Nx - 12; j++)
            {
                //graphics.DrawLine(penBlack, j, offRy - pictureR[off, j], j + 1, offRy - pictureR[off, j + 1]);
                //graphics.DrawLine(penBlack, j, offRy - stepR[j], j + 1, offRy - stepR[j + 1]);
                //graphics.DrawLine(penRed, j + offRx, offRy - slopeR[j], j + 1 + offRx, offRy - slopeR[j + 1]);
                //graphics.DrawLine(penRed, j, offLy - pictureL[off, j], j + 1, offLy - pictureL[off, j + 1]);
                graphics.DrawLine(penBlack, j, offLy - step1L[j], j + 1, offLy - step1L[j + 1]);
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
            float offRy = offy+180;
            float offLy = offy;
 

            for (int i = 0; i < Ny; i++)
                for (int j = 0; j < Nx; j++)
                {
                    byte rgb = pictureR[i, j];
                    graphics.DrawLine(new Pen(Color.FromArgb(rgb, rgb, rgb)), j, i, j + 1, i + 1);
                }
            graphics.DrawLine(penRed, 0, offy, N, offy);
            for (int j = 0; j < Nx - 12; j++)
            {
                //graphics.DrawLine(penBlack, j, offRy - pictureR[off, j], j + 1, offRy - pictureR[off, j + 1]);
                graphics.DrawLine(penRed, j, offRy - step1R[j], j + 1, offRy - step1R[j + 1]);
                //graphics.DrawLine(penBlack, j + offRx, offRy - slopeR[j], j + 1 + offRx, offRy - slopeR[j + 1]);
                //graphics.DrawLine(penRed, j, offLy - pictureL[off, j], j + 1, offLy - pictureL[off, j + 1]);
                //graphics.DrawLine(penRed, j, offLy - stepL[j], j + 1, offLy - stepL[j + 1]);
                //graphics.DrawLine(penRed, j, offLy + offLy1 - slopeL[j], j + 1, offLy + offLy1 - slopeL[j + 1]);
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
            float offLy = r.Height - 150;
            float offRy = r.Height - 100;

            for (int j = 0; j < Nx - 12; j++)
            {
 //               graphics.DrawLine(penBlack, j, offRy - pictureR[offy, j], j + 1, offRy - pictureR[off, j + 1]);
                graphics.DrawLine(penBlack, j, offRy - step1L[j], j + 1, offRy - step1L[j + 1]);
 //               graphics.DrawLine(penBlack, j + offRx, offRy - slopeR[j], j + 1 + offRx, offRy - slopeR[j + 1]);
 //               graphics.DrawLine(penRed, j, offLy - pictureL[offy, j], j + 1, offLy - pictureL[offy, j + 1]);
                graphics.DrawLine(penRed, j, offLy - step1R[j], j + 1, offLy - step1R[j + 1]);
 //               graphics.DrawLine(penRed, j, offLy + offLy1 - slopeL[j], j + 1, offLy + offLy1 - slopeL[j + 1]);
            }



        }
    }
}