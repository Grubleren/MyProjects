using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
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
            // Setup parameters:
            // nAvg: number of averages at end
            int nAvg = 100;

            bitmap = new Bitmap(1200, 600);
            Graphics graphics = Graphics.FromImage(bitmap);

            decays = ReadDecays(56, 27, "C:/users/jhee/desktop/MM1 baloon reverb 5-10-2020.txt");

            for (int k = 0; k < decays.Length; k++)
            {
                long[] decay = decays[k];
                back = new double[decay.Length];

                long peak = 0;
                int peakIndex = 0;
                for (int i = 0; i < decay.Length; i++)
                    if (peak < decay[i])
                    {
                        peak = decay[i];
                        peakIndex = i;
                    }

                double sum = 0;
                for (int i = decay.Length - 1; i > decay.Length - 1 - nAvg; i--)
                    sum += decay[i];
                double avgPwr = sum / nAvg;

                startIndex = decay.Length - 2;
                for (int i = decay.Length - 2; i > peakIndex; i--)
                {
                    if (decay[i] >= sum && decay[i + 1] <= sum || decay[i] <= sum && decay[i + 1] >= sum)
                        startIndex = i;
                }
                
                double alpha = Math.Log(peak / avgPwr) / (startIndex - peakIndex);
                double inteInf = avgPwr / alpha;

                back[startIndex + 1] = inteInf;
                for (int i = startIndex; i >= 0; i--)
                {
                    back[i] = back[i + 1] + decay[i];
                }

                for (int i = 0; i < startIndex; i++)
                {
                    back[i] = 10 * Math.Log10(back[i]);
                }

                for (int i = startIndex; i < decay.Length; i++)
                    back[i] = back[startIndex - 1];

                //          double beta = (back[pkIndex] - back[pkIndex + 10]) / 10;

                float xScale = 5;
                float yScale = 5f;
                float yOffset = 00;
                if (k>2)
                for (int i = 0; i < decay.Length-1; i++)
                {
                    graphics.DrawLine(new Pen(Color.FromArgb(0,0,0)), i * xScale, (float)(bitmap.Height - back[i] * yScale-yOffset), (i + 1) * xScale, (float)(bitmap.Height - back[i + 1] * yScale-yOffset));
                }

            }
            running = true;
            Invalidate();
        }

        long[][] ReadDecays(int startLine, int nDecays, string filename)
        {
            StreamReader reader = new StreamReader(filename);
            long[][] decays = new long[nDecays][];
            string s;

            for (int i = 0; i < startLine - 1; i++)
                reader.ReadLine();

            for (int i = 0; i < nDecays; i++)
            {
                s = reader.ReadLine();

                string[] split = s.Split('\t');
                decays[i] = new long[split.Length-2];
                for (int j = 0; j < decays[i].Length; j++)
                    decays[i][j] = long.Parse(split[j+1]);
            }

            reader.Close();

            return decays;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graphics = e.Graphics;

            if (!running)
                return;

            graphics.DrawImage(bitmap, 50, 50);
        }
        int startIndex;
        double[] back;

        long[][] decays;
        Bitmap bitmap;
        bool running = false;
    }
}