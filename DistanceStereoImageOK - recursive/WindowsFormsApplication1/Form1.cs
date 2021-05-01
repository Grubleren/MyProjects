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

namespace WindowsFormsApplication1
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
            N = 1 << M;
            md = 72;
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

            int width = 512;
            int height = 512;
            int subTile = 128;

            bitmap = new Bitmap(width * 3, height);

            int x0 = 1200;
            int y0l = 700;
            int y0r = y0l-5;
            draw = true;
            k = 0;
            while(true)
            {

                for (int i = 0; i < width/subTile; i++)
                    for (int j = 0; j < height / subTile; j++)
                    {
                        int sum = 0;
                        for (int i1 = 0; i1 < subTile; i1++)
                            for (int j1 = 0; j1 < subTile; j1++)
                            {
                                   sum += Math.Abs(pl[j*subTile + y0l+j1][i*subTile+i1 - k + x0] - pr[j*subTile + y0r+j1][i*subTile+i1 + x0]);
                            }
                        sum /= subTile * subTile;
                        int rgb = sum;
                        for (int i1 = 0; i1 < subTile; i1++)
                            for (int j1 = 0; j1 < subTile; j1++)
                        bitmap.SetPixel(i*subTile+i1, j*subTile+j1, Color.FromArgb(rgb, rgb, rgb));
                    }

                pictureBox1.Invalidate();
                Thread.Sleep(100);
                while (!running)
                    Thread.Sleep(10);
                running = false;
            }

        }

        protected void OnPaint1(object sender, PaintEventArgs e)
        {
            if (!draw)
                return;

            Graphics graphics = e.Graphics;
            int width = ((PictureBox)sender).Width;
            int height = ((PictureBox)sender).Height;

            graphics.DrawImage(bitmap, 0, 0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            running = true;
            k++;
            label1.Text=k.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            running = true;
            k--;
            label1.Text = k.ToString();
        }

    }
}
