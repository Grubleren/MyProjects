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
        double[] y;
        int[] dist;
        int Nx;
        int md;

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
            FileStream sl = new FileStream("c:/users/jhee/desktop/stue1.raw", FileMode.Open, FileAccess.Read);
            BinaryReader rl = new BinaryReader(sl);
            FileStream si = new FileStream("c:/users/jhee/desktop/imp.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter wi = new BinaryWriter(si);

            int line = 125;
            int fLen = 20;
            md = 40;
            int Ny = 240;
            Nx = 320;
            
            byte[][] pl = new byte[Ny][];
            byte[][] pr = new byte[Ny][];
            dist = new int[Nx];

            y = new double[md];
            for (int i = 0; i < Ny; i++)
            {
                pl[i] = new byte[Nx];
                pr[i] = new byte[Nx];
            }
            for (int i = 0; i < Ny; i++)
            {
                for (int j = 0; j < Nx; j++)
                {
                    byte b1 = rl.ReadByte();
                    byte b2 = rl.ReadByte();
                    byte b3 = rl.ReadByte();
                    pl[i][j] = (byte)((b1 + b2 + b3) / 3);
                }
                for (int j = 0; j < Nx; j++)
                {
                    byte b1 = rl.ReadByte();
                    byte b2 = rl.ReadByte();
                    byte b3 = rl.ReadByte();
                    pr[i][j] = (byte)((b1 + b2 + b3) / 3);
                }
            }
            rl.Close();

            for (int c = 0; c < Nx; c++)
            {
                //Console.WriteLine("{0}    {1}", pl[line][c], pr[line][c]);
            }
            for (int j = 0; j < Nx - fLen - md; j++)
            {
                for (int k = 0; k < md; k++)
                {
                    y[k] = 0;
                    for (int i = 0; i < fLen; i++)
                    {
                        double diff = pl[line][i + j + k] - pr[line][i + j];
                        y[k] += diff * diff * (1 - Math.Cos(2 * Math.PI / fLen * i));
                    }
                    y[k] = Math.Sqrt(y[k] / fLen);
                }

                double min = double.MaxValue;
                int mini = 0;
                for (int k = 2; k < md - 2; k++)
                {
                    if (y[k] < min)
                    {
                        min = y[k];
                        mini = k;
                    }
                }
                Invoke(new Action(() => label1.Text = min.ToString()));
                Console.WriteLine("{3}   {0}    {1}    {2}", y[mini - 1], y[mini], y[mini + 1], j + fLen / 2);

                int l = 6;
                if (mini > 10)
                    mini = 0;
                dist[j + fLen / 2] = mini;
                pictureBox1.Invalidate();
                pictureBox2.Invalidate();
                Thread.Sleep(00);
            }
        }
        
        

        protected void OnPaint1(object sender, PaintEventArgs e)
        {
            if (y == null)
                return;

            Graphics gr = e.Graphics;
            int height = ((PictureBox)sender).Height;
            int width = ((PictureBox)sender).Width;
            float x1;
            float x2;
            float y1;
            float y2;

            double max = 100;
            double min = 0;
            double alpha = max - min;

            for (int i = 0; i < md-1; i++)
            {
                x1 = (float)((float)width / md * i);
                x2 = (float)((float)width / md * (i + 1));
                y1 = (float)(height - height * (y[i] - min) / alpha);
                y2 = (float)(height - height * (y[i + 1] - min) / alpha);
                gr.DrawLine(new Pen(Color.Black), x1, y1, x2, y2);
            }

            for (int i = 0; i <= md; i += 10)
            {
                x1 = (float)((float)width / md * i);

                gr.DrawLine(new Pen(Color.Black), x1, 0, x1, height);
            }
            gr.DrawLine(new Pen(Color.Black), 0, 0, 0, height);
            gr.DrawLine(new Pen(Color.Black), width - 1, 0, width - 1, height - 1);
            gr.DrawLine(new Pen(Color.Black), 0, 0, width - 1, 0);
            gr.DrawLine(new Pen(Color.Black), 0, height - 1, width - 1, height - 1);

        }


        protected void OnPaint2(object sender, PaintEventArgs e)
        {
            if (dist == null)
                return;

            Graphics gr = e.Graphics;
            int height = ((PictureBox)sender).Height;
            int width = ((PictureBox)sender).Width;
            float x1;
            float x2;
            float y1;
            float y2;

            double min = 0;
            double max = 80;
            double alpha = max - min;

            double maxx = Nx;

            for (int i = 0; i < maxx - 1; i++)
            {
                x1 = (float)((float)width / maxx * i);
                x2 = (float)((float)width / maxx * (i + 1));
                y1 = (float)(height - height * (dist[i] - min) / alpha);
                y2 = (float)(height - height * (dist[i + 1] - min) / alpha);
                gr.DrawLine(new Pen(Color.Black), x1, y1, x2, y2);
            }

            gr.DrawLine(new Pen(Color.Black), 0, 0, 0, height);
            gr.DrawLine(new Pen(Color.Black), width - 1, 0, width - 1, height - 1);
            gr.DrawLine(new Pen(Color.Black), 0, 0, width - 1, 0);
            gr.DrawLine(new Pen(Color.Black), 0, height - 1, width - 1, height - 1);

        }

    }
}
