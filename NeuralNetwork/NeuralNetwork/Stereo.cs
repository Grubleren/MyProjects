using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int wh;
        byte[,] leftImage;
        byte[,] rightImage;
        double[] D;

        void RunStereo()
        {
            nSources = 20000;
            nLayer = 2;
            nRow = 16;
            nResults = 1;

            AllocateNN();
            InitNN();
            while (true)
            {
                LearnNN(100, LearnVectorStereo);
                TestStereo();
            }

        }

        private void TestStereo()
        {
            int nTest = 100;

            int nError = 0;
            double error=0;
            for (int k = 0; k < nTest; k++)
            {
                GenerateLRImages(wh, leftImage, rightImage, D);
                for (int j = 0; j < wh; j++)
                    for (int i = 0; i < wh; i++)
                        sources[j * wh + i].output = leftImage[j, i];

                for (int j = 0; j < wh; j++)
                    for (int i = 0; i < wh; i++)
                        sources[wh * wh + j * wh + i].output = rightImage[j, i];

                terminal.SetExpected(0);

                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();
                error = 0;
                for (int i = 0; i < nResults; i++)
                    error += Math.Abs(terminal.Y[i]-D[i]);

                Console.WriteLine("Error rate: {0:0.0}",  error);
                Thread.Sleep(1000);
            }
        }

        private void LearnVectorStereo(bool testMode)
        {
            wh = (int)Math.Sqrt(nSources / 2);
            leftImage = new byte[wh, wh];
            rightImage = new byte[wh, wh];
            D = new double[nResults];

            GenerateLRImages(wh, leftImage, rightImage, D);
            Invalidate();
            Thread.Sleep(2000);
            for (int j = 0; j < wh; j++)
                for (int i = 0; i < wh; i++)
                    sources[j * wh + i].output = leftImage[j,i];

            for (int j = 0; j < wh; j++)
                for (int i = 0; i < wh; i++)
                    sources[wh * wh + j * wh + i].output = rightImage[j, i];

            terminal.SetExpected(0);
        }

        void GenerateLRImages(int wh, byte[,] leftImage, byte[,] rightImage, double[] D)
        {
            double maxx1 = double.MinValue;
            double minx1 = double.MaxValue;
            double maxz1 = double.MinValue;
            double minz1 = double.MaxValue;
            for (int i =0;i< 1;i++)
            { 
            double r = 3;
            double d = 4;
            double phi = 2 * Math.PI *random.RandomDouble();
            double theta = Math.PI * (random.RandomDouble() - 0.5);
            double p1x = r * Math.Cos(phi) * Math.Cos(theta);
            double p1y = r * Math.Sin(phi) * Math.Cos(theta);
            double p1z = r * Math.Sin(theta);

            Map(-1, wh, leftImage, d, p1x, p1y, p1z, ref maxx1, ref minx1, ref maxz1, ref minz1);
            Map(1, wh, rightImage, d, p1x, p1y, p1z, ref maxx1, ref minx1, ref maxz1, ref minz1);
            D[0] = p1y + d;
            }
        }

        private void Map(int lr, int wh, byte[,] image, double d, double p1x, double p1y, double p1z, ref double maxx1, ref double minx1, ref double maxz1, ref double minz1)
        {
            double b = 0.08;
            double f = 0.02;
            int N = 2000;
            for (int i = 0; i <= N; i++)
            {
                double y = p1y - 2 * p1y * i / N + d;
                double x = p1x - 2 * p1x * i / N;
                double z = p1z - 2 * p1z * i / N;
                // (x,y,z)+t*(x-b/2*lr,y-0,z-0)=(x1,-f,z1)
                double t = (-f - y) / y;
                double x1 = (x + t * (x - b / 2 * lr)- 0.0402*lr)/0.0052*10 +50;
                double z1 = (z + t * z)/0.0052*10+50;
                maxx1 = Math.Max(maxx1, x1);
                minx1 = Math.Min(minx1, x1);
                maxz1 = Math.Max(maxz1, z1);
                minz1= Math.Min(minz1, z1);
                image[(int)z1, (int)x1] = 255;
            }
        }

        //protected override void OnPaint(PaintEventArgs e)
        //{
        //    base.OnPaint(e);

        //    if (wh == 0)
        //        return;
        //    Graphics graphics = e.Graphics;
        //    Bitmap bitmap = new Bitmap(wh*10,wh);
        //    for (int i = 0; i < wh; i++)
        //        for (int j = 0; j < wh; j++)
        //              bitmap.SetPixel(j, i, Color.FromArgb(255, ( rightImage[i, j]), 0,0));
        //    graphics.DrawImage(bitmap, 100, 100);
        //    bitmap = new Bitmap(wh * 10, wh);
        //    for (int i = 0; i < wh; i++)
        //        for (int j = 0; j < wh; j++)
        //            bitmap.SetPixel(j+2*wh, i, Color.FromArgb(255, 0, ( leftImage[i, j]), 0));
        //   graphics.DrawImage(bitmap, 100, 100);
        //}
    }
}