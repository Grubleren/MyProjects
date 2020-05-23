using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Drawing;

namespace JH.Applications
{
    public partial class EightQueen : Form
    {
        PictureBox pictureBox;
        Bitmap graphArea;
        Graphics graphGraphics;
        int scaling;
        int width;
        int height;
        SolidBrush brushBlack = new SolidBrush(Color.Black);
        SolidBrush brushWhite = new SolidBrush(Color.White);
        int N = 8;

        public EightQueen()
        {
            InitializeComponent();

            scaling = 30;
            width = N+1;
            height = N+1;
            pictureBox = new PictureBox();
            pictureBox.Location = new Point(10, 10);
            pictureBox.Size = new Size(scaling * width, scaling * height);
            pictureBox.Paint += new PaintEventHandler(OnDraw);
            Controls.Add(pictureBox);

            graphArea = new Bitmap(pictureBox.Width, pictureBox.Height);
            graphGraphics = Graphics.FromImage(graphArea);
            graphGraphics.Clear(Color.White);
        }

        private void EightQueen_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Name = "MyThread";
            thread.Start();
        }

        void Go()
        {
            AlgorithmX algorithmX = new AlgorithmX();
            algorithmX.callBack = CallBack;
            Node head = new Node(-1, -1);
            head.name = "head";
            algorithmX.CreateHeaders(head, N * N + (2 * N - 1) * 2, 2 * N + (2 * N - 1) * 2);


            for (int e = 0; e < N * N + (2 * N - 1) * 2; e++)
            {
                int r = e / N;
                int c = e % N;
                for (int rule = 0; rule < 2 * N + (2 * N - 1) * 2; rule++)
                {
                    if (e < N * N && (rule == r || rule == N + c))
                        algorithmX.InsertNode(e, rule);
                    else if (e < N * N && rule == 2 * N + r + c)
                        algorithmX.InsertNode(e, rule);
                    else if (e < N * N && rule == (2 * N - 1) * 2 + 1 + N - 1 - r + c)
                        algorithmX.InsertNode(e, rule);
                    else if (e >= N * N && rule == e - N * N + 2 * N)
                        algorithmX.InsertNode(e, rule);
                }
            }

            bool retVal = true;

            algorithmX.Init();

            DateTime t0 = DateTime.Now;
            retVal = algorithmX.Search();
            DateTime t1 = DateTime.Now;


            if (retVal)
                Console.WriteLine("\nCongratulations !, solved in {0} ms", (t1 - t0).TotalMilliseconds);
            else
                Console.WriteLine("\nSorry, no solution !, not solved in {0} ms", (t1 - t0).TotalMilliseconds);

            CheckSolution(algorithmX.result);
        }

        protected void OnDraw(object sender, PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;

            graphics.DrawImage(graphArea, 0, 0);
        }

        void CallBack(int index, bool draw)
        {
            int r, c, v;
            Decode(index, out r, out c, out v);

            if (v == 0)
                PrintCell(r, c, v + 1, draw);
            pictureBox.Invalidate();

            Thread.Sleep(50);
        }

        private void CheckSolution(List<int> list)
        {
            for (int i = 0; i < list.Count; i++)
                CallBack(list[i], true);
        }

        void Decode(int cell, out int r, out int c, out int v)
        {
            if (cell < N*N)
            {
                r = cell / N;
                c = cell % N;
                v = 0;
            }
            else
            {
                r = -1;
                c = -1;
                v = cell - N*N;
            }
        }

        void PrintCell(int r, int c, int v, bool draw)
        {
            for (int i = 0; i < N+1; i++)
                graphGraphics.DrawLine(new Pen(Color.Black), 0, scaling * i, scaling * N, scaling * i);
            for (int i = 0; i < N+1; i++)
                graphGraphics.DrawLine(new Pen(Color.Black), scaling * i, 0, scaling * i, scaling * N);

            graphGraphics.FillRectangle(brushWhite, new Rectangle(scaling * c, scaling * r, scaling, scaling));

            if (draw)
                graphGraphics.FillRectangle(brushBlack, new Rectangle(scaling * c, scaling * r, scaling, scaling));
        }

    }
}