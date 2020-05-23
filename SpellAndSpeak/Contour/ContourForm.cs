using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace Contour
{
    public partial class ContourForm : Form
    {
        Bitmap bitmap;
        FileStream stream;

        public ContourForm()
        {
            InitializeComponent();
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.FromArgb(255, 255, 255));

            int nFreq = 16*4+1;
            int size = 50;
            int nPlot = 10;
            double[][] sum = new double[size][];
            for (int i = 0; i < size; i++)
                sum[i] = new double[nFreq];
            try
            {
                int k0 = 1;
                for (int k = k0; k <= nPlot; k++)
                {
                    FileStream stream1 = new FileStream("En" + k.ToString() + ".dat", FileMode.Open, FileAccess.Read);
                    double[][] data1 = GetWord(stream1, nFreq);
                    stream1.Close();

                    for (int i = 0; i < size; i++)
                        for (int j = 0; j < nFreq; j++)
                        {
                            sum[i][j] += Math.Pow(10, data1[i][j] / 10);
                            int level = data1[i][j] <= 0 ? 0 : (int)data1[i][j] * 4;
                            for (int p = 0; p < 4; p++)
                                for (int q = 0; q < 4; q++)
                                    bitmap.SetPixel(j * 4 + p + (k-k0) * (nFreq + 2) * 4, i * 4 + q, Color.FromArgb(level, level, level));
                        }
                }
            }
            catch { }
            for (int i = 0; i < size; i++)
                for (int j = 0; j < nFreq; j++)
                {
                    sum[i][j] = 10 * Math.Log10(sum[i][j] / nPlot);
                }


            //for (int i = 0; i < size; i++)
            //    for (int j = 0; j < nFreq; j++)
            //    {
            //        int level = sum[i][j] <= 0 ? 0 : (int)sum[i][j] * 4;
            //        for (int p = 0; p < 4; p++)
            //            for (int q = 0; q < 4; q++)
            //                bitmap.SetPixel(j * 4 + p, i * 4 + q, Color.FromArgb(level, level, level));
            //    }

            //stream = new FileStream("Fem.dat", FileMode.Create, FileAccess.Write);
            //for (int i = 0; i < size; i++)
            //{
            //    byte[] bytes = new byte[sum[i].Length * 8];

            //    Buffer.BlockCopy(sum[i], 0, bytes, 0, bytes.Length);

            //    stream.Write(bytes, 0, bytes.Length);
            //}
            //stream.Close();


        }



        double[][] GetWord(FileStream stream, int n)
        {
            byte[] bytes = new byte[stream.Length];

            int c1 = n;
            int c2 = bytes.Length / c1 / 8;

            double[][] data = new double[c2][];
            for (int i = 0; i < c2; i++)
                data[i] = new double[c1];

            stream.Read(bytes, 0, bytes.Length);

            for (int i = 0; i < c2; i++)
                Buffer.BlockCopy(bytes, 8 * c1 * i, data[i], 0, c1 * 8);

            return data;
        }



        private void ContourForm_Load(object sender, EventArgs e)
        {

        }

        void OnDraw(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.DrawImage(bitmap, 0, 0);

        }
    }
}
