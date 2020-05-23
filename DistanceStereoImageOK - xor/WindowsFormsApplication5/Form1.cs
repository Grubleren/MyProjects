using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using System.IO;
using System.Threading;

namespace WindowsFormsApplication5
{
    public partial class Form1 : Form
    {

        Bitmap bitmap;
        Bitmap bm;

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
            FileStream sl = new FileStream("c:/users/jhee/desktop/StereoPictures/stue_left.raw", FileMode.Open, FileAccess.Read);
            FileStream sr = new FileStream("c:/users/jhee/desktop/StereoPictures/stue_right.raw", FileMode.Open, FileAccess.Read);
            BinaryReader rl = new BinaryReader(sl);
            BinaryReader rr = new BinaryReader(sr);
            FileStream si = new FileStream("c:/users/jhee/desktop/imp.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter wi = new BinaryWriter(si);

int            Ny = 1944;
int            Nx = 2592;

            byte[][] pl = new byte[Ny][];
            byte[][] pr = new byte[Ny][];
            for (int i = 0; i < Ny; i++)
            {
                pl[i] = new byte[Nx];
                pr[i] = new byte[Nx];
            }
            for (int i = 0; i < Ny; i++)
            {
                for (int j = 0; j < Nx; j++)
                {
                    pl[i][j] = rl.ReadByte();
                    pr[i][j] = rr.ReadByte();
                }
            }
            rl.Close();
            rr.Close();



            Point ol = new Point(600, 500);
            Size sz = new Size(2000, 700);
            bitmap = new Bitmap(sz.Width, sz.Height);

            for (int i = 0; i < sz.Width; i++)
                for (int j = 0; j < sz.Height; j++)
                    bitmap.SetPixel(i, j, Color.FromArgb(255, 255, 255, 255));
                    for (int k = 1; k < Nx; k++)
                    {
                        Invoke(new Action(() => pictureBox.Size = sz));

                        for (int j = ol.Y; j < ol.Y + sz.Height; j++)
                        {
                            for (int i = k + ol.X; i < ol.Y + sz.Width; i++)
                            {
                                byte xor = (byte)(pl[j][i - k] ^ pr[j][i]);
                                byte l;
                                if (xor < 10)
                                    l = (byte)(Math.Min(255,255 / k*10));
                                else
                                    l = 255;
                                byte b = bitmap.GetPixel(i - ol.X - k, j - ol.Y).R;
                                bitmap.SetPixel(i - ol.X - k, j - ol.Y, Color.FromArgb(255, Math.Min(l, b), Math.Min(l, b), Math.Min(l, b)));
                            }
                        }
                        bm = (Bitmap)bitmap.Clone();
                        pictureBox.Invalidate();
                    }
        }     

        protected void OnPaint(object sender, PaintEventArgs e)
        {
            if (bm == null)
                return;

            Graphics graphics = e.Graphics;

            graphics.DrawImage(bm,0,0);
        }


    }
}
