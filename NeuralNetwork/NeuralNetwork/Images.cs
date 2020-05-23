using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int figSize;
        int[][] figures;

        int size;
        double[,] pixels;

        double minErrorPercent = double.MaxValue;
        int iMinErrorPercent;

        void RunImages()
        {
            size = 12;
            figSize = 8;
            nSources = size * size;
            nLayer = 3;
            nRow = 64;
            nResults = 4;

            DrawFigures();

            AllocateNN();
            InitNN();

            while (true)
            {
                LearnNN(500, LearnVectorImages);
                TestImages();
            }

        }

        void DrawFigures()
        {
            MemoryStream ms = new MemoryStream();

            figures = new int[5][];
            for (int i = 0; i < figures.Length; i++)
                figures[i] = new int[figSize * figSize];

            Bitmap bitmap;
            Graphics graphics;

            bitmap = new Bitmap(figSize, figSize);
            graphics = Graphics.FromImage(bitmap);
            for (int i = 0; i < figures[0].Length; i++)
                figures[0][i] = (int)(random.RandomDouble() * 2);

            bitmap = new Bitmap(figSize, figSize);
            graphics = Graphics.FromImage(bitmap);

            graphics.DrawEllipse(new Pen(Color.Black), 0, 0, figSize - 1, figSize - 1);
            //graphics.FillEllipse(new SolidBrush(Color.Black), 0, 0, figSize - 1, figSize - 1);

            ReadDataFromBitmap(1, bitmap, ms);

            bitmap = new Bitmap(figSize, figSize);
            graphics = Graphics.FromImage(bitmap);

            graphics.DrawRectangle(new Pen(new SolidBrush(Color.Black)), 2, 2, 3, 3);
            //graphics.FillRectangle(new SolidBrush(Color.Black), 2, 2, 3, 3);

            ReadDataFromBitmap(2, bitmap, ms);

            bitmap = new Bitmap(figSize, figSize);
            graphics = Graphics.FromImage(bitmap);

            Point[] points = new Point[3];
            points[0] = new Point(1, 1);
            points[1] = new Point(6, 1);
            points[2] = new Point(4, 6);
            graphics.DrawPolygon(new Pen(new SolidBrush(Color.Black)), points);
            //graphics.FillPolygon(new SolidBrush(Color.Black), points);

            ReadDataFromBitmap(3, bitmap, ms);

        }

        void ReadDataFromBitmap(int N, Bitmap bitmap, Stream ms)
        {
            BinaryReader reader = new BinaryReader(ms);
            ms.Position = 0;
            bitmap.Save(ms, ImageFormat.Bmp);
            ms.Position = 54;
            for (int i = 0; i < figures[0].Length; i++)
                figures[N][i] = reader.ReadInt32() != 0 ? 1 : 0;

        }

        private void TestImages()
        {
            int nTest = 100;

            int nError = 0;

            for (int k = 0; k < nTest; k++)
            {
                int N = GenerateImages(true);
                for (int i = 0; i < size; i++)
                    for (int j = 0; j < size; j++)
                    {
                        sources[size * i + j].output = pixels[i, j];
                    }

                int expected = N;
                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();

                int found = 0;
                int cSmall = 0;
                double max = double.MinValue;
                for (int i = 0; i < terminal.nW; i++)
                {
                    if (terminal.Y[i] < 0.3)
                        cSmall++;
                    if (terminal.Y[i] > max)
                    {
                        max = terminal.Y[i];
                        found = i;
                    }
                }

                bool result = (expected == found) || (expected == nResults && found == 0);

                for (int i = 0; i < terminal.nW; i++)
                {
                    Console.Write("{0,8:0.000}", terminal.Y[i]);
                }

                Console.Write("{0,8}{1,6}{2,6}", result, expected, found);

                Console.WriteLine();

                if (!result)
                    nError++;
            }
            double errorPercent = 100.0 * nError / nTest;
            if (errorPercent < minErrorPercent)
            {
                iMinErrorPercent = loopCount;
                minErrorPercent = errorPercent;
            }

            Console.WriteLine("Loop count: {0}", loopCount);
            Console.WriteLine("Error %: {0:0.0}", errorPercent);
            Console.WriteLine("Min Error %: {0:0.0} at loop count: {1}", minErrorPercent, iMinErrorPercent);
        }

        int GenerateImages(bool testMode)
        {
            int nFig = nResults;
            if (testMode)
                nFig = nResults+1;
            int N = (int)(nFig * random.RandomDouble());
            int Px = (int)((size - figSize) * random.RandomDouble());
            int Py = (int)((size - figSize) * random.RandomDouble());
            pixels = new double[size, size];

            CopyFigure(N, Px, Py);

            return N;
        }

        void CopyFigure(int N, int x, int y)
        {
            if (N == 0)
            {
                double rp = random.RandomDouble();
                for (int i = 0; i < figSize; i++)
                    for (int j = 0; j < figSize; j++)
                    {
                        double r = random.RandomDouble();
                        figures[N][figSize * i + j] = (r < rp) ? 0 : 1;
                        pixels[x + i, y + j] = (figures[N][figSize * i + j]*random.RandomDouble());
                    }
            }
            else if (N < nResults)
                for (int i = 0; i < figSize; i++)
                    for (int j = 0; j < figSize; j++)
                        pixels[x + i, y + j] = (figures[N][figSize * i + j] * random.RandomDouble());
            else
                for (int i = 0; i < figSize; i++)
                    for (int j = 0; j < figSize; j++)
                    {
//                        pixels[x + i, y + j] = 1;
                        int cnt = 0;
                        for (int k = 1; k < 4; k++)
                        {
                            pixels[x + i, y + j] += (figures[k][figSize * i + j] * random.RandomDouble());
                            cnt++;
                        }
                        pixels[x + i, y + j] /= cnt;
                    }
        }

        private void LearnVectorImages(bool testMode)
        {
            int N = GenerateImages(testMode);

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    sources[size * i + j].output = pixels[i, j];
                }


            terminal.SetExpected(N);
        }

        private static void Sort<T>(T[][] data, int col)
        {
            Comparer<T> comparer = Comparer<T>.Default;
            Array.Sort<T[]>(data, (x, y) => comparer.Compare(x[col], y[col]));
        }
    }
}
