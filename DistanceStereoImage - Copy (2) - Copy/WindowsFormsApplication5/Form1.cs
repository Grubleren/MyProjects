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
        Complex[] y;
        int[] dist;
        int Nx;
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

            int Ny = 1944;
            Nx = 2592;
            int M = 12;
            int N = 1 << M;
            byte[][] pl = new byte[Ny][];
            byte[][] pr = new byte[Ny][];
            Complex[] x = new Complex[N];
            dist = new int[Nx];

            y = new Complex[N];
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

            int line = 1322;

                for (int c = 0; c < Nx; c++)
                {
                        //Console.WriteLine("{0}    {1}", pl[line][c], pr[line][c]);
                }
            int fLen = 128;
            int fPos = 0;
            for (int j = 0; j < Nx - fLen; j += 1)
            {
                fPos = j;
                Invoke(new Action(() => label1.Text = j.ToString()));
                for (int i = 0; i < N; i++)
                {
                    y[i] = new Complex(0, 0);
                    x[i] = new Complex(0, 0);
                }
                double sum = 0;
                for (int i = fPos; i < fPos + fLen; i++)
                {
                    sum += pl[line][i];
                }
                sum /= fLen;
                for (int i = fPos; i < fPos + fLen; i++)
                {
                    x[i].re = pl[line][i]-sum;
                }
                for (int i = 0; i < Nx; i++)
                {
                    y[i].re = pr[line][i];
                }


                FFT fft = new FFT();
                fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
                fft.FftForward(x);
                fft.FftForward(y);
                for (int i = 0; i <= N / 2; i++)
                {
                    y[i] = y[i] * Complex.Conjugate(x[i]) * (1 - Math.Cos(2*Math.PI / N * i)) * N;
                }
                for (int i = 1; i < N / 2; i++)
                {
                    y[N - i] = Complex.Conjugate(y[i]);
                }
                fft.FftInverse(y);

                int md = 80;
                double[] s = new double[md];
                for (int i = 0; i < md; i++)
                    s[i] = y[i].re;

                Array.Sort(s);
                double med = s[40];

                double maxy = double.MinValue;
                int maxi = 0;
                double sum2=0;
                for (int i = 0; i < md; i++)
                {
                    sum2+=(y[i].re-med)*(y[i].re-med);
                    if (y[i].re > maxy)
                    {
                        maxy = y[i].re;
                        maxi = i;
                    }
            }
                sum2 =Math.Sqrt(sum2/md);
                if ( maxy - med < 4*sum2)
                    maxi=0;
                dist[j+fLen/2] = maxi;
                pictureBox1.Invalidate();
                pictureBox2.Invalidate();
                Thread.Sleep(50);
            }
        }

        protected void OnPaint1(object sender, PaintEventArgs e)
        {
            Graphics gr = e.Graphics;
            if (y == null)
                return;

            int height = ((PictureBox)sender).Height;
            int width = ((PictureBox)sender).Width;
            float x1;
            float x2;
            float y1;
            float y2;

            double max = double.MinValue;
            double min = double.MaxValue;
            for (int i = 0; i < y.Length; i++)
            {
                if (y[i].re > max)
                    max = y[i].re;
                if (y[i].re < min)
                    min = y[i].re;
            }

            //max = 120000;
            //min = -120000;
            double alpha = max - min;

            if (alpha == 0)
                return;

            double maxx = 750;

            for (int i = 0; i < maxx; i++)
            {
                x1 = (float)((float)width / maxx * i);
                x2 = (float)((float)width / maxx * (i + 1));
                y1 = (float)(height - height * (y[i].re - min) / alpha);
                y2 = (float)(height - height * (y[i + 1].re - min) / alpha);
                gr.DrawLine(new Pen(Color.Black), x1, y1, x2, y2);
            }
            for (int i = 0; i <= 80; i += 10)
            {
                x1 = (float)((float)width / maxx * i);

                gr.DrawLine(new Pen(Color.Black), x1, 0, x1, height);
            }
            gr.DrawLine(new Pen(Color.Black), 0, 0, 0, height);
            gr.DrawLine(new Pen(Color.Black), width - 1, 0, width - 1, height - 1);
            gr.DrawLine(new Pen(Color.Black), 0, 0, width - 1, 0);
            gr.DrawLine(new Pen(Color.Black), 0, height - 1, width - 1, height - 1);

        }


        protected void OnPaint2(object sender, PaintEventArgs e)
        {
            Graphics gr = e.Graphics;
            if (y == null)
                return;

            int height = ((PictureBox)sender).Height;
            int width = ((PictureBox)sender).Width;
            float x1;
            float x2;
            float y1;
            float y2;

            double max = double.MinValue;
            double min = double.MaxValue;
            for (int i = 0; i < y.Length; i++)
            {
                if (y[i].re > max)
                    max = y[i].re;
                if (y[i].re < min)
                    min = y[i].re;
            }
            min = 0;
            max = 100;
            double alpha = max - min;

            if (alpha == 0)
                return;

            double maxx = Nx;

            for (int i = 0; i < maxx - 1; i++)
            {
                x1 = (float)((float)width / maxx * i);
                x2 = (float)((float)width / maxx * (i + 1));
                y1 = (float)(height - height * (dist[i] - min) / alpha);
                y2 = (float)(height - height * (dist[i + 1] - min) / alpha);
                gr.DrawLine(new Pen(Color.Black), x1, y1, x2, y2);
            }
            for (int i = 0; i <= 80; i += 10)
            {
                x1 = (float)((float)width / maxx * i);

                gr.DrawLine(new Pen(Color.Black), x1, 0, x1, height);
            }
            gr.DrawLine(new Pen(Color.Black), 0, 0, 0, height);
            gr.DrawLine(new Pen(Color.Black), width - 1, 0, width - 1, height - 1);
            gr.DrawLine(new Pen(Color.Black), 0, 0, width - 1, 0);
            gr.DrawLine(new Pen(Color.Black), 0, height - 1, width - 1, height - 1);

        }

    }
}
