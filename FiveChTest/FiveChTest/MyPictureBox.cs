using System;
using System.Windows.Forms;
using System.Drawing;

namespace FiveChTest
{
    public class MyPictureBox : PictureBox
    {
        Pen penBlack = new Pen(Color.Black, 1);
        Pen penWhite = new Pen(Color.White, 1);
        public int[] data;
        public int[] lastData;
        private int noLines;

        public void Initialize(Point location, Size size)
        {
            Name = "PictureBox";
            Location = location;
            Size = size;
            Paint += new PaintEventHandler(On_Paint);
            BackColor = Color.White;
            noLines = size.Width - 2;
            data = new int[noLines];
            lastData = new int[noLines];
            Rectangle rectangle = new Rectangle(0, 0, noLines + 2, 130);
            Bitmap bitmap = new Bitmap(rectangle.Width, rectangle.Height);
            DrawToBitmap(bitmap, rectangle);
        }

        private void On_Paint(object sender, PaintEventArgs e)
        {
            PictureBox control = (PictureBox)sender;
            Graphics graphics = e.Graphics;
            Size size = new Size(control.Size.Width - 1, control.Size.Height - 1);
            Rectangle background = new Rectangle(new Point(0, 0), size);
            graphics.DrawRectangle(penBlack, background);
            double xScale = (double)size.Width / (noLines - 1);
            int buttom = -4000;
            int range = 8000;
            double yScale = (double)size.Height / range;
            double yButtom = buttom * yScale;
            double yTop = (buttom + range) * yScale;

            DrawGraph(graphics, yTop, yScale);
        }

        void DrawGraph(Graphics graphics, double yTop, double yScale)
        {
            if (data == null)
                return;

            for (int i = 0; i < noLines; i++)
            {
                int x = i + 1;

                int yRms = (int)(yTop - lastData[i] * yScale);
                Point p1 = new Point(x, (int)yTop);
                Point p2 = new Point(x, yRms);

                graphics.DrawLine(penWhite, p1, p2);

                yRms = (int)(yTop - data[i] * yScale);
                lastData[i] = data[i];
                p1 = new Point(x, (int)yTop);
                p2 = new Point(x, yRms);

                graphics.DrawLine(penBlack, p1, p2);
            }
           // Console.WriteLine(data[10]);
        }

    }
}
