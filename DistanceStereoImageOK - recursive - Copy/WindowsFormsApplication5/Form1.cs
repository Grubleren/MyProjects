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

            M = 10;
            N = 1<<M;
            md = 72;
            int Ny = 1944;
            Nx = 2592;
            offsetX = 0;
            offsetY = 0;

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

            FindDistance(0, 0, 1200, 700, N, 0);
            draw = true;
            pictureBox2.Invalidate();
            while (true)
            {
                pictureBox1.Invalidate();
                Thread.Sleep(1500);
            }
        }

        void FindDistance(int level, int index, int x, int y, int size, int x0)
        {
            if (size == 0)
                return;

            if (index == 0)
                distance[level] = new double[(1 << level) * (1 << level)];

            double dist = Distance(x, y, size, x0);

            distance[level][index] = dist;

            int newSize = size / 2;
            int newLevel = level+1;

            for (int i = 0; i < 4; i++)
            {
                int x1 = (i % 2) * newSize;
                int y1 = i / 2 * newSize;
                FindDistance(newLevel, i + 4 * index, x + x1, y + y1, newSize, 0);
                //    Console.WriteLine("{0}    {1}", level, i + 4 * index);
            }
        }

        double Distance(int x, int y, int size, int x0)
        {
            double max = double.MinValue;
            double min = double.MaxValue;
            int maxk = 0;
            int mink = 0;
            double[] d = new double[md];
            for (int k = 0; k < md; k++)
            {
                double sum = 0;
                for (int i = y; i < y + size; i++)
                {
                    for (int j = x; j < x + size; j++)
                    {
                        double di = Math.Abs(pl[i][j - k] - pr[i - 5][j]);
                        sum += di;
                    }
                }
                double dist = sum / (size * size);
                d[k] = dist;
                if (dist > max)
                {
                    max = dist;
                    maxk = k;
                }
                if (dist < min)
                {
                    min = dist;
                    mink = k;
                }
            }
            int la = 6;
            if (mink - 2 < 0)
            {
                if (min + la > d[mink + 2])
                    return -1;
                else
                    return mink;
            }
            else if (mink + 2 >= md)
            {
                if (min + la > d[mink - 2])
                    return -1;
                else
                    return mink;
            }
            else if (min + la > d[mink - 2] || min + la > d[mink + 2])
                return -1;

                    return mink;
        }



        protected void OnPaint1(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;
            Random random = new Random();
            Pen penBlack = new Pen(Color.Black);
            Pen penBlue = new Pen(Color.Blue);

            Graphics graphics = e.Graphics;
            int width = ((PictureBox)sender).Width;
            int height = ((PictureBox)sender).Height;

            graphics.DrawLine(penBlack, 0, height - 100, 0, height - 1);
            graphics.DrawLine(penBlack, 0, height - 100, 100, height - 100);
            graphics.DrawLine(penBlack, 100, height - 1, 100, height - 100);
            graphics.DrawLine(penBlack, 100, height - 1, 0, height - 1);

            int index = 0;
            for (int i = 0; i < M; i++)
            {
                int index1 = 4 * index;
                index1 += (int)(4 * random.NextDouble());
                graphics.DrawLine(penBlue, i * 10, (float)(height - distance[i][index] - 1), (i + 1) * 10, (float)(height - distance[i + 1][index1] - 1));
                index = index1;
            }
        }

        protected void OnPaint2(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;

            Pen[] pen = new Pen[11];
            pen[0] = new Pen(Color.Black);
            pen[1] = new Pen(Color.White);
            pen[2] = new Pen(Color.Red);
            pen[3] = new Pen(Color.Blue);
            pen[4] = new Pen(Color.Green);
            pen[5] = new Pen(Color.Orange);
            pen[6] = new Pen(Color.Purple);
            pen[7] = new Pen(Color.Turquoise);
            pen[8] = new Pen(Color.Violet);
            pen[9] = new Pen(Color.Yellow);
            pen[10] = new Pen(Color.Gray);

            Graphics graphics = e.Graphics;
            int width = ((PictureBox)sender).Width;
            int height = ((PictureBox)sender).Height;
            M = M-3 ;
            N=1<<M;
            int nPix = N * N;
            int size = 1;
            int n = N;

            for (int i = M; i >=0; i--)
            {
                double max = int.MinValue;
                double min = int.MaxValue;
                for (int j = nPix - 1; j >= 0; j--)
                {
                    if (distance[i][j] != -1 && distance[i][j] != 71)
                    {
                        if (distance[i][j] > max)
                            max = distance[i][j];
                        if (distance[i][j] < min)
                            min = distance[i][j];
                    }
                }

                for (int j = nPix-1; j >= 0; j--)
                {
                    if (distance[i][j] != -1 && distance[i][j] != 71)
                    { 
                    double factor = (double)(distance[i][j] - min) / (md - min);
                    Pen pen1 = new Pen(Color.FromArgb((byte)((double)pen[i].Color.R * factor), (byte)((double)pen[i].Color.G * factor), (byte)((double)pen[i].Color.B * factor)));
                    int x = (j % n);// *size + size / 2;
                    int y = (j / n);// *size + size / 2;
                    
                    graphics.DrawLine(pen1, x, y, x+1, y+1);
                }
                }
                nPix /= 4;
                size *= 2;
                n /= 2;
            }
        }
    }
}
