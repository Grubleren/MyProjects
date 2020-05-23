using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        double[,] largeIcon;
        double[,] realIcon;
        int upFactor;
        int height = 14;
        int width = 14;
        int M0;
        int N0;
        int N;
        int M;
        FFT fft;

        public Form1()
        {
            InitializeComponent();
            M0 = (int)(Math.Log(Math.Max(height, width)) / Math.Log(2) + 1);
            N0 = 1 << M0;
            int Mupfactor = 0;
            upFactor = 1 << Mupfactor;
            M = M0 + Mupfactor;
            N = 1 << M;
            fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            pictureBox1.Width = N;
            pictureBox1.Height = N;
            pictureBox1.Paint += new PaintEventHandler(onPaint);
        }

        protected void onPaint(object sender, PaintEventArgs e)
        {
            if (realIcon == null)
                return;

            Graphics graphics = e.Graphics;
            Bitmap bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);

            double max = 0;
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                {
                    if (realIcon[i, j] > max)
                        max = realIcon[i, j];
                }

            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                {
                    byte b = (byte)(255 - 255/max * realIcon[i, j]);
                    bitmap.SetPixel(j, i, Color.FromArgb(b, b, b));
                }

            graphics.DrawImage(bitmap, 0, 0);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();

        }
        void Go()
        {
            double[,] icon = new double[N0, N0];
            FileStream fs = new FileStream("c:/users/jhee/icon.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fs);
            for (int i = 0; i < height; i++)
                for (int j = 0; j < width; j++)
                    icon[i, j] = reader.ReadDouble();
            reader.Close();

            largeIcon = Upsampling(icon);
            Complex[,] iconSpectrum = Fourier(largeIcon);
            LpFiltering(iconSpectrum);
            Complex[,] complexIcon = InvFourier(iconSpectrum);
            realIcon = Magnitude(complexIcon);
            pictureBox1.Invalidate();

        }

        private double[,] Magnitude(Complex[,] complexIcon)
        {
            int n1 = complexIcon.GetLength(0);
            int n2 = complexIcon.GetLength(1);
            double[,] realIcon = new double[n1, n2];

            for (int k = 0; k < n1; k++)
                for (int m = 0; m < n2; m++)
                {
                    realIcon[k,m] =Math.Sqrt(Math.Pow(complexIcon[k,m].re,2)+Math.Pow(complexIcon[k,m].im,2));
                }

            return realIcon;
        }

        private Complex[,] InvFourier(Complex[,] iconSpectrum)
        {

            Complex[,] complexIcon = new Complex[N,N];
            Complex[] temp = new Complex[N];

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    temp[m] = iconSpectrum[k, m];
                fft.FftInverse(temp);
                for (int m = 0; m < N; m++)
                    complexIcon[k, m] = temp[m];
            }

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    temp[m] = complexIcon[m, k];
                fft.FftInverse(temp);
                for (int m = 0; m < N; m++)
                    complexIcon[m, k] = temp[m];
            }

            return complexIcon;
        }

        private void LpFiltering(Complex[,] iconSpectrum)
        {
            int n1 = iconSpectrum.GetLength(0);
            int n2 = iconSpectrum.GetLength(1);

            for (int k = 0; k < n1; k++)
                for (int m = 0; m < n2; m++)
                {
                    iconSpectrum[k, m].re *=  Hanning(k, m, n1, n2);
                    iconSpectrum[k, m].im *=  Hanning(k, m, n1, n2);
                }
        }

        private double Hanning(int k, int m, int n1, int n2)
        {
            int r = 10;

            int k1 = k;
            if (k1 >= n1 / 2)
                k1 -= n1;
            int m1 = m;
            if (m1 >= n2 / 2)
                m1 -= n2;

            if (k1 * k1 + m1 * m1 > r * r)
                return 0;
            else
                return 0.5*(Math.Cos(Math.PI / r * Math.Sqrt(k1*k1+m1*m1))+1);

        }

        Complex[,] Fourier(double[,] largeIcon)
        {
            Complex[,] iconSpectrum = new Complex[N, N];
            Complex[] temp = new Complex[N];

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                {
                    temp[m].re = largeIcon[k, m];
                    temp[m].im = 0;
                }
                fft.FftForward(temp);
                for (int m = 0; m < N; m++)
                    iconSpectrum[k, m] = temp[m];
            }

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    temp[m] = iconSpectrum[m, k];
                fft.FftForward(temp);
                for (int m = 0; m < N; m++)
                    iconSpectrum[m, k] = temp[m];
            }

            return iconSpectrum;
        }

        public Complex[,] FftForward(Complex[,] data)
        {
            Complex[,] iconSpectrum = new Complex[N, N];
            Complex[] temp = new Complex[N];

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                {
                    temp[m] = data[k, m];
                }
                fft.FftForward(temp);
                for (int m = 0; m < N; m++)
                    iconSpectrum[k, m] = temp[m];
            }

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    temp[m] = iconSpectrum[m, k];
                fft.FftForward(temp);
                for (int m = 0; m < N; m++)
                    iconSpectrum[m, k] = temp[m];
            }

            return iconSpectrum;
        }

        public Complex[,] FftInverse(Complex[,] data)
        {
            Complex[,] iconSpectrum = new Complex[N, N];
            Complex[] temp = new Complex[N];

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                {
                    temp[m] = data[k, m];
                }
                fft.FftInverse(temp);
                for (int m = 0; m < N; m++)
                    iconSpectrum[k, m] = temp[m];
            }

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    temp[m] = iconSpectrum[m, k];
                fft.FftInverse(temp);
                for (int m = 0; m < N; m++)
                    iconSpectrum[m, k] = temp[m];
            }

            return iconSpectrum;
        }

        private double[,] Upsampling(double[,] icon)
        {
            double[,] largeIcon = new double[N, N];
            int shift = 2;

            for (int i = 0; i < N0 - shift; i++)
                for (int j = 0; j < N0 - shift; j++)
                    largeIcon[upFactor * i + upFactor * shift, upFactor * j + upFactor * shift] = icon[i, j];

            return largeIcon;
        }
    }
}
