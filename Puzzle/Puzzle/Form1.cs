using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Puzzle
{
    public partial class Form1 : Form
    {
        Point[] coordinates;
        Point[][] items;

        public Form1()
        {
            InitializeComponent();
            coordinates = new Point[20];
            for (int iy = 0; iy < 5; iy++)
                for (int ix = 0; ix < 4; ix++)
                {
                    int i = ix + 4 * iy;
                    coordinates[i] = new Point(ix, iy);
                }
            items = new Point[11][];
            items[0] = null;
            items[1] = new Point[2];
            items[2] = new Point[4];
            items[3] = new Point[2];
            items[4] = new Point[2];
            items[5] = new Point[2];
            items[6] = new Point[2];
            items[7] = new Point[1];
            items[8] = new Point[1];
            items[9] = new Point[1];
            items[10] = new Point[1];
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Form1_VisibleChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Location = new Point(0,0);

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics gr = pictureBox1.CreateGraphics();
            gr.FillRectangle(Brushes.Blue, 0, 0, pictureBox1.Width, pictureBox1.Height);
            gr.DrawLine(Pens.White, 0, 0, pictureBox1.Width - 1, pictureBox1.Height - 1);
            gr.DrawLine(Pens.White, pictureBox1.Width - 1, 0, 0, pictureBox1.Height - 1);
            gr.Dispose();


        }
    }
}
