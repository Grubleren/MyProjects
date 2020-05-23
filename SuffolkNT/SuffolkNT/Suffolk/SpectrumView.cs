using System.Windows.Forms;
using System.Drawing;
using System;

namespace suffolk
{
    public class SpectrumView : PictureBox
    {
        Pen penBlack;
        Pen penWhite;
        Pen pen;
        RectangleF rect;
        MyBaseClass myClass;
        int[] rmsSpectrum;
        int[] leqSpectrum;
        int[] lastRmsSpectrum;
        int[] lastLeqSpectrum;
        int cursor = 1;
        int noSpectralLines;
        float height;
        float width;
        public double xScale;
        int buttom;
        int range;
        double yScale;
        double yTop;
        int lineWidth1;
        int lineWidth2;

        public SpectrumView() : base()
        {
            penBlack = new Pen(Color.Black);
            penWhite = new Pen(Color.White);
        }

        public void Connect(MyBaseClass myClass, int[] rmsSpectrum, int[] leqSpectrum, int noSpectralLines, int buttom, int range)
        {
            this.buttom = buttom;
            this.range = range;
            this.myClass = myClass;
            this.noSpectralLines = noSpectralLines;
            this.rmsSpectrum = rmsSpectrum;
            this.leqSpectrum = leqSpectrum;
            lastRmsSpectrum = this.rmsSpectrum;
            lastLeqSpectrum = this.leqSpectrum;
            if (this.rmsSpectrum != null)
                lastRmsSpectrum = new int[noSpectralLines];
            if (this.leqSpectrum != null)
                lastLeqSpectrum = new int[noSpectralLines];

        }
        public void SetCursor(int x)
        {
            cursor = (int)((x - 1) / xScale);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics canvas = e.Graphics;
            Console.WriteLine("OnPaint"+Name);
            rect = ClientRectangle;
            height = rect.Height;
            width = rect.Width;
            xScale = (double)width / noSpectralLines;
            yScale = (double)height / range;
            yTop = (buttom + range) * yScale;
            lineWidth1 = (int)xScale - 1 < 1 ? 1 : (int)xScale - 1;
            lineWidth2 = (int)xScale - 2;

            float yRms;
            float p1x;
            float p1y;
            float p2x;
            float p2y;
            float yLeq = 0;
            float heightLeq;
            float r1x;
            float r1y = int.MaxValue;
            float r2x;
            float r2y;

            for (int i = 0; i < noSpectralLines; i++)
            {
                int x = (int)(i * xScale) + 1;

                if (lastLeqSpectrum != null)
                {
                    yLeq = (int)(yTop - lastLeqSpectrum[i] * yScale);
                    heightLeq = height - yLeq;
                    r1x = x;
                    r1y = yLeq;
                    r2x = lineWidth1;
                    r2y = heightLeq;
                    canvas.FillRectangle(Brushes.White, r1x, r1y, r2x, r2y);
                }

                if (lastRmsSpectrum != null)
                {
                    yRms = (int)(yTop - lastRmsSpectrum[i] * yScale);
                    p1x = x;
                    p1y = yRms;
                    p2x = lineWidth1;
                    p2y = p1y;
                    canvas.DrawLine(penWhite, p1x, p1y, p2x, p2y);
                }

                if (leqSpectrum != null)
                {
                    yLeq = (int)(yTop - leqSpectrum[i] * yScale);
                    heightLeq = height - yLeq;
                    r1x = x;
                    r1y = yLeq;
                    r2x = lineWidth1;
                    r2y = heightLeq;
                    canvas.FillRectangle(Brushes.Black, r1x, r1y, r2x, r2y);
                    lastLeqSpectrum[i] = leqSpectrum[i];
                    myClass.SetCursorLeqValue(leqSpectrum[cursor]);
                }
                else
                    myClass.SetCursorLeqValue(int.MinValue);

                if (rmsSpectrum != null)
                {
                    yRms = (int)(yTop - rmsSpectrum[i] * yScale);
                    p1x = x;
                    p1y = yRms;
                    p2x = x+lineWidth1;
                    p2y = p1y;
                    if (yRms < yLeq)
                        pen = penBlack;
                    else
                        pen = penWhite;
                    canvas.DrawLine(pen, p1x, p1y, p2x, p2y);
                    lastRmsSpectrum[i] = rmsSpectrum[i];
                    myClass.SetCursorRmsValue(rmsSpectrum[cursor]);
                }
                else
                    myClass.SetCursorRmsValue(int.MinValue);

                canvas.DrawLine(penBlack, (float)(cursor * xScale + 1 + lineWidth1 / 2), rect.Bottom, (float)(cursor * xScale + 1 + lineWidth1 / 2), rect.Top);
            }

            canvas.DrawRectangle(penBlack, rect.X, rect.Top, rect.Width - 1, rect.Height - 1);
        }
    }
}