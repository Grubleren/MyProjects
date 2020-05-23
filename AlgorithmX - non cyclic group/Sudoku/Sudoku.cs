using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Drawing;

namespace JH.Applications
{
    public partial class Sudoku : Form
    {
        int P = 8;
        int count;
        AlgorithmX algorithmX;
        int[,] sudoku;
        PictureBox pictureBox;
        Bitmap graphArea;
        Graphics graphGraphics;
        int scaling;
        int width;
        int height;
        Font font = new Font("Courier", 10, FontStyle.Regular);
        SolidBrush brushBlack = new SolidBrush(Color.Black);
        SolidBrush brushWhite = new SolidBrush(Color.White);

        public Sudoku()
        {
            InitializeComponent();

            sudoku = new int[P, P];
            scaling = 30;
            width = P;
            height = P;
            pictureBox = new PictureBox();
            pictureBox.Location = new Point(10, 10);
            pictureBox.Size = new Size(scaling * width, scaling * height);
            pictureBox.Paint += new PaintEventHandler(OnDraw);
            Controls.Add(pictureBox);

            graphArea = new Bitmap(pictureBox.Width, pictureBox.Height);
            graphGraphics = Graphics.FromImage(graphArea);
            graphGraphics.Clear(Color.White);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Name = "MyThread";
            thread.Start();
        }

        void Go()
        {
            algorithmX = new AlgorithmX();
            algorithmX.callBack = CallBack;
            Node[,] tableau = new Node[P * P * P, 3 * P * P + (P * P - P) / 2 * P];

            for (int i = 0; i < P; i++)
            {
                for (int j = 0; j < P; j++)
                {
                    if (j == 0)
                        sudoku[i, j] = i;
                    else
                        if (i == 0)
                            sudoku[i, j] = j;
                        else
                            sudoku[i, j] = -1;
                }
            }
            //sudoku[1, 1] = 0;
            //sudoku[1, 2] = 3;
            //sudoku[1, 3] = 2;
            //sudoku[2, 1] = 3;
            //sudoku[2, 2] = 0;
            //sudoku[2, 3] = 1;
            //sudoku[3, 1] = 2;
            //sudoku[3, 2] = 1;
            //sudoku[3, 3] = 0;
            sudoku[1, 1] = 2;
            sudoku[1, 2] = 3;
            sudoku[1, 3] = 0;
            sudoku[2, 1] = 3;
            sudoku[2, 2] = 0;
            sudoku[2, 3] = 1;
            sudoku[3, 1] = 0;
            sudoku[3, 2] = 1;
            sudoku[3, 3] = 2;

            Print();
            int tc = 0;
            for (int r = 0; r < P; r++)
                for (int c = 0; c < P; c++)
                {
                    for (int n = 0; n < P; n++)
                    {
                        if (sudoku[r, c] == -1 || sudoku[r, c] == n)
                        {
                            int tr = P * P * r + P * c + n;
                            tableau[tr, tc] = new Node(tr, tc);
                        }
                    }
                    tc++;
                }

            for (int r = 0; r < P; r++)
                for (int n = 0; n < P; n++)
                {
                    for (int c = 0; c < P; c++)
                    {
                        if (sudoku[r, c] == -1 || sudoku[r, c] == n)
                        {
                            int tr = P * P * r + P * c + n;
                            tableau[tr, tc] = new Node(tr, tc);
                        }
                    }
                    tc++;
                }

            for (int c = 0; c < P; c++)
                for (int n = 0; n < P; n++)
                {
                    for (int r = 0; r < P; r++)
                    {
                        if (sudoku[r, c] == -1 || sudoku[r, c] == n)
                        {
                            int tr = P * P * r + P * c + n;
                            tableau[tr, tc] = new Node(tr, tc);
                        }
                    }
                    tc++;
                }

            for (int r = 0; r < P - 1; r++)
                for (int c = r + 1; c < P; c++)
                    for (int n = 0; n < P; n++)
                    {
                        int tr = P * P * r + P * c + n;
                        tableau[tr, tc] = new Node(tr, tc);
                        for (int m = 0; m < P; m++)
                        {
                            if (m != n)
                            {
                                tr = P * P * c + P * r + m;
                                tableau[tr, tc] = new Node(tr, tc);
                            }
                        }
                        tc++;
                    }


            bool retVal = true;

            algorithmX.Init(tableau);

            DateTime t0 = DateTime.Now;
            retVal = algorithmX.Search();
            DateTime t1 = DateTime.Now;

            if (retVal)
                Console.WriteLine("\nCongratulations !, solved in {0} ms", (t1 - t0).TotalMilliseconds);
            else
                Console.WriteLine("\nSorry, no solution !");

            Console.WriteLine(count);
        }

        void CallBack(int index, bool draw)
        {
            int r, c, v;
            Decode(index, out r, out c, out v);

            //PrintCell(r, c, v, draw);
            //pictureBox.Invalidate();
            //Thread.Sleep(2000);
            if (draw && algorithmX.result.Count == P * P)
            {
                if (!CheckSolution(algorithmX.result))
                {
                    Print();
                    count++;
                    Console.WriteLine(count);
                    Thread.Sleep(2000);
                }
            }
        }
        private bool CheckSolution(List<int> list)
        {
            int r, c, v;
            foreach (int cell in list)
            {
                Decode(cell, out r, out c, out v);
                sudoku[r, c] = v;
            }

            for (int i = 0; i < P; i++)
            {
                for (int j = 0; j < P; j++)
                {
                    for (int k = 0; k < P; k++)
                    {
                        if (sudoku[sudoku[i, j], k] != sudoku[i, sudoku[j, k]])
                        {
                            return true;
                        }
                    }
                }
            }

            bool error = false;

            for (int g = 1; g < P; g++)
            {
                error = true;
                r = g;
                for (int j = 0; j < P - 2; j++)
                {
                    int gn = sudoku[r, g];
                    if (gn == 0)
                    {
                        error = false;
                        break;
                    }
                    r = gn;
                }
                if (error)
                    return true;
            }

            return false;
        }

        void Decode(int cell, out int r, out int c, out int v)
        {
            r = cell / (P * P);
            c = (cell - P * P * r) / P;
            v = cell - P * P * r - P * c;
        }

        void Print()
        {
            for (int i = 0; i < P; i++)
                for (int j = 0; j < P; j++)
                    PrintCell(i, j, sudoku[i, j], sudoku[i, j] != -1);

            pictureBox.Invalidate();
        }

        void PrintCell(int r, int c, int v, bool draw)
        {
            graphGraphics.FillRectangle(brushWhite, new Rectangle(scaling * c, scaling * r, scaling, scaling));

            if (draw)
                graphGraphics.DrawString(v.ToString(), font, brushBlack, scaling * c, scaling * r);
        }

        protected void OnDraw(object sender, PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;

            graphics.DrawImage(graphArea, 0, 0);
        }

    }
}