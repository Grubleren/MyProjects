using System;
using System.Drawing;
using System.Windows.Forms;

namespace JH.Applications
{
    public class GraphicsDisplay : PictureBox
    {
        double[] dataR;
        double[] dataP;

        public void SetData(double[] dataR, double[] dataP)
        {
            lock (this)
            {
                this.dataR = (double[])dataR.Clone();
                this.dataP = (double[])dataP.Clone();

            }

        }
        protected override void OnPaint(PaintEventArgs e)
        {
            lock (this)
            {
                if (dataR == null || dataP == null)
                    return;
                base.OnPaint(e);

                double fullScale = 20; // dB
                double referenceLevel = 0; // dB
                double range = 80; //dB reference level - bottom level

                Graphics graphics = e.Graphics;
                Rectangle r = ClientRectangle;
                double scale = r.Height / (fullScale - referenceLevel + range);

                float x1c = 0;
                float y1c = (float)(-(dataR[0] - fullScale) * scale); 
                float x1p = 0;
                float y1p = (float)(-(dataP[0] - fullScale) * scale);

                graphics.DrawLine(new Pen(Color.Black), 0, (float)(fullScale * scale), r.Width, (float)(fullScale * scale));
                for (int i = 0; i < dataR.Length; i++)
                {
                    float xc = (float)(r.Width * i / dataR.Length);
                    float yc = (float)(-(dataR[i] - fullScale) * scale);
                    float xp = (float)(r.Width * i / dataP.Length);
                    float yp = (float)(-((dataP[i]) - fullScale) * scale);

                    graphics.DrawLine(new Pen(Color.Red), x1c, y1c, xc, yc);
                    x1c = xc;
                    y1c = yc;
                    graphics.DrawLine(new Pen(Color.Blue), x1p, y1p, xp, yp);
                    x1p = xp;
                    y1p = yp;
                }
                graphics.DrawRectangle(new Pen(Color.Black), new Rectangle(r.X, r.Y, r.X + r.Width - 1, r.Y + r.Height - 1));
            }
        }
    }
}
