using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BitsAndLines
{
    public partial class Form1 : Form
    {
        JH.Applications.Random random = new JH.Applications.Random();
        Graphics graphics;
        Bitmap bitmap;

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
            int[,] pixels;
            int size = 64;
            int N = 3;
            int[][] points = new int[2*N][];
            for (int i = 0; i < 2 * N; i++)
            {
                points[i] = new int[2];
                for (int j = 0; j < 2; j++)
                {
                    points[i][j] = (int)(size * random.RandomDouble());
                }
                Console.WriteLine("{0}    {1}", points[i][0], points[i][1]);
            }
            pixels = new int[size, size];
            bitmap = new Bitmap(size, size);
            graphics = Graphics.FromImage(bitmap);
            
            graphics.DrawRectangle(new Pen(Color.Black), 0, 0, size - 1, size - 1);
            //points[0][0] = 5;
            //points[1][0] = 32;
            //points[2][0] = 41;
            //points[3][0] = 67;
            //points[4][0] = 37;
            //points[5][0] = 69;
            //points[0][1] = 12;
            //points[1][1] = 7;
            //points[2][1] = 96;
            //points[3][1] = 62;
            //points[4][1] = 64;
            //points[5][1] = 90;
            Sort<int>(points, 0);
            for (int i = 0; i < N; i++)
            {
                int x = points[2 * i][0];
                int y = points[2 * i][1];
                int x1 = points[2 * i + 1][0];
                int y1 = points[2 * i + 1][1];
                double slope = (double)(y1 - y) / (x1 - x);
                double dx;
                double dy;
                if (slope < -1)
                {
                    int temp = x;
                    x = x1;
                    x1 = temp;
                    temp = y;
                    y = y1;
                    y1 = temp;
                }
                if (slope > 1 || slope < -1)
                {
                    dx = x;
                    while (y <= y1)
                    {
                        bitmap.SetPixel(x, y, Color.Black);
                        pixels[x, y] = 1;
                        y++;
                        dx += 1 / slope;
                        x = (int)Math.Round(dx);

                    }
                }
                else
                {
                    dy = y;
                    while (x <= x1)
                    {
                        bitmap.SetPixel(x, y, Color.Black);
                        pixels[x, y] = 1;
                        x++;
                        dy += slope;
                        y = (int)Math.Round(dy);
                        y = (y >= size) ? size - 1 : y;

                    }
                }

            }
            Invalidate();
        }
        private static void Sort<T>(T[][] data, int col)
        {
            Comparer<T> comparer = Comparer<T>.Default;
            Array.Sort<T[]>(data, (x, y) => comparer.Compare(x[col], y[col]));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graphics = e.Graphics;
            graphics.DrawImage(bitmap, 50, 50);
        }
    }
}