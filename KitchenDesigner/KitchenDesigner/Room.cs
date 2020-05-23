using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{

    class Room
    {
        public double H;
        double phi;
        double psi;
        public double Ox;
        public double Oy;
        public double Oz;
        public double Bx;
        public double By;
        public double Bz;
        public double Rx;
        double Ry;
        double Rz;
        double Px;
        double Py;
        double Pz;
        double R1x;
        double R1y;
        double R1z;
        double R2x;
        double R2y;
        double R2z;

        protected List<Element> elements;
        object monitor = new object();
        Bitmap bitmap;
        Graphics graphics;
        Pen penBlack;
        Brush brushWhite;
        Brush brushBlack;

        void DrawElement(Element element)
        {
            Monitor.Enter(monitor);

            Point[] points = new Point[4];

            PointsBT(element,points);

            if (element.location.rotation == 0)
            {
                PointsL(element, points);
                PointsB(element, points);
                PointsR(element, points);
            }
            else if (element.location.rotation == 1)
            {
                PointsB(element, points);
                PointsR(element, points);
                PointsL(element, points);
            }
            else if (element.location.rotation == 2)
            {
                PointsR(element, points);
                PointsL(element, points);
                PointsB(element, points);
            }
            else
            {
                PointsL(element, points);
                PointsB(element, points);
                PointsR(element, points);
            }

            PointsT(element, points);

            Monitor.Exit(monitor);
        }

        void PointsBT(Element element, Point[] points)
        {
            points[0] = new Point((int)element.mCorners[0, 0, 0, 0], (int)element.mCorners[0, 0, 0, 1]);
            points[1] = new Point((int)element.mCorners[1, 0, 0, 0], (int)element.mCorners[1, 0, 0, 1]);
            points[2] = new Point((int)element.mCorners[1, 1, 0, 0], (int)element.mCorners[1, 1, 0, 1]);
            points[3] = new Point((int)element.mCorners[0, 1, 0, 0], (int)element.mCorners[0, 1, 0, 1]);
            graphics.FillPolygon(brushWhite, points);
            graphics.DrawPolygon(penBlack, points);
        }

        void PointsL(Element element, Point[] points)
        {
            points[0] = new Point((int)element.mCorners[0, 0, 0, 0], (int)element.mCorners[0, 0, 0, 1]);
            points[1] = new Point((int)element.mCorners[0, 1, 0, 0], (int)element.mCorners[0, 1, 0, 1]);
            points[2] = new Point((int)element.mCorners[0, 1, 1, 0], (int)element.mCorners[0, 1, 1, 1]);
            points[3] = new Point((int)element.mCorners[0, 0, 1, 0], (int)element.mCorners[0, 0, 1, 1]);
            graphics.FillPolygon(brushWhite, points);
            graphics.DrawPolygon(penBlack, points);
        }

        void PointsR(Element element, Point[] points)
        {
            points[0] = new Point((int)element.mCorners[1, 0, 0, 0], (int)element.mCorners[1, 0, 0, 1]);
            points[1] = new Point((int)element.mCorners[1, 1, 0, 0], (int)element.mCorners[1, 1, 0, 1]);
            points[2] = new Point((int)element.mCorners[1, 1, 1, 0], (int)element.mCorners[1, 1, 1, 1]);
            points[3] = new Point((int)element.mCorners[1, 0, 1, 0], (int)element.mCorners[1, 0, 1, 1]);
            graphics.FillPolygon(brushWhite, points);
            graphics.DrawPolygon(penBlack, points);
        }

        void PointsB(Element element, Point[] points)
        {
            points[0] = new Point((int)element.mCorners[0, 1, 0, 0], (int)element.mCorners[0, 1, 0, 1]);
            points[1] = new Point((int)element.mCorners[1, 1, 0, 0], (int)element.mCorners[1, 1, 0, 1]);
            points[2] = new Point((int)element.mCorners[1, 1, 1, 0], (int)element.mCorners[1, 1, 1, 1]);
            points[3] = new Point((int)element.mCorners[0, 1, 1, 0], (int)element.mCorners[0, 1, 1, 1]);
            graphics.FillPolygon(brushWhite, points);
            graphics.DrawPolygon(penBlack, points);
        }

        void PointsT(Element element, Point[] points)
        {
            points[0] = new Point((int)element.mCorners[0, 0, 1, 0], (int)element.mCorners[0, 0, 1, 1]);
            points[1] = new Point((int)element.mCorners[1, 0, 1, 0], (int)element.mCorners[1, 0, 1, 1]);
            points[2] = new Point((int)element.mCorners[1, 1, 1, 0], (int)element.mCorners[1, 1, 1, 1]);
            points[3] = new Point((int)element.mCorners[0, 1, 1, 0], (int)element.mCorners[0, 1, 1, 1]);
            graphics.FillPolygon(brushWhite, points);
            graphics.DrawPolygon(penBlack, points);
        }

        public void Draw(PictureBox pictureBox)
        {

            bitmap = new Bitmap(800, 600);
            graphics = Graphics.FromImage(bitmap);
            penBlack = new Pen(Color.Black, 1);
            brushWhite = new SolidBrush(Color.White);
            brushBlack = new SolidBrush(Color.LightGray);
            Rectangle rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            //Ox = 1200;
            //Oy = -400;
            //Oz = 600;

            //Bx = 180;
            //By = 180;
            //Bz = 100;

            //H = 15000;

            while(true)
            {

                phi = -Math.Atan2(Bx - Ox, By - Oy);
                psi = -Math.Atan2(Bz - Oz, Math.Sqrt((Bx - Ox) * (Bx - Ox) + (By - Oy) * (By - Oy)));

                double l = Math.Sqrt((Bx - Ox) * (Bx - Ox) + (By - Oy) * (By - Oy) + (Bz - Oz) * (Bz - Oz));
                Rx = (Bx - Ox) / l;
                Ry = (By - Oy) / l;
                Rz = (Bz - Oz) / l;

                Px = Rx * H + Ox;
                Py = Ry * H + Oy;
                Pz = Rz * H + Oz;

                R1x = Math.Cos(phi);
                R1y = Math.Sin(phi);
                R1z = 0;

                R2x = -Math.Sin(psi) * Math.Sin(phi);
                R2y = Math.Sin(psi) * Math.Cos(phi);
                R2z = Math.Cos(psi);

                foreach (Element element in elements)
                {
                    element.MapCorners(bitmap.Width,bitmap.Height,Ox, Oy, Oz, Px, Py, Pz, Rx, Ry, Rz, R1x, R1y, R1z, R2x, R2y, R2z);
                }

                graphics.FillRectangle(brushBlack, rect);
                foreach (Element element in elements)
                    DrawElement(element);

                pictureBox.Invalidate();
                Thread.Sleep(100);
            }

        }

        public void OnPaint(object sender, PaintEventArgs e)
        {
            if (bitmap == null)
                return;
            Monitor.Enter(monitor);
            Graphics graphics = e.Graphics;

            graphics.DrawImage(bitmap, 0, 0);
            Monitor.Exit(monitor);

        }
        public void Print()
        {
            bitmap.Save("c:/users/jhee/kitchen.bmp");
            
        }

    }
}
