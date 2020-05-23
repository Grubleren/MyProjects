using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using System.IO;
using System.Drawing;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream stream;
        int[][] rmsSpectrum;
        int[] lastRmsSpectrum;
        int[] leqSpectrum;
        int[] lastLeqSpectrum;
        int rms;
        int leq;
        int peak;
        Graphics graphics;
        int noSpectralLines;
        int timer;
        int timerCount;

        public Form1()
        {
            InitializeComponent();
            noSpectralLines = 21;
            timer = 5;
            lastRmsSpectrum = new int[noSpectralLines];
            lastLeqSpectrum = new int[noSpectralLines];
            rmsSpectrum = new int[noSpectralLines][];
            for (int i = 0; i < noSpectralLines; i++)
                rmsSpectrum[i] = new int[timer];
            leqSpectrum = new int[noSpectralLines];
            timer1.Interval = 1000 / timer;
            timer1.Enabled = true;
            timer1.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            graphics = pictureBox.CreateGraphics();
            InvokePaint(pictureBox, new PaintEventArgs(graphics, new Rectangle(0, 0, 1, 1)));
            IPAddress ipAddr = IPAddress.Any;
            client = new TcpClient();
            client.Connect("192.168.0.9", 1812);
            Thread thread = new Thread(new ThreadStart(Communicate));
            thread.Name = "Communicate";
            thread.Start();
        }

        private void Form1_Closed(object sender, EventArgs e)
        {
            stream.Close();
            client.Close();
        }

        private void Communicate()
        {
            byte[] buffer = new byte[9600 * 3];
            int c;
            int cTotal = 0;
            int count = 0;
            try
            {
                while (true)
                {
                    client.ReceiveTimeout = 0;
                    stream = client.GetStream();
                    BinaryReader reader = new BinaryReader(stream);
                    StreamWriter writer = new StreamWriter(stream);
                    FileStream fileStream = new FileStream("c:/stream.raw", FileMode.Create, FileAccess.Write);
                    StreamWriter log = new StreamWriter("c:/log.txt");


                    writer.WriteLine("x.wav");
                    writer.Flush();
                    for (int i = 0; i < 13; i++)
                        while (reader.ReadByte() != 10)
                            ;
                    for (int i = 0; i < 44; i++)
                        reader.ReadByte();
                    DateTime t0;
                    DateTime t1 = DateTime.Now;
                    double avgt = 0;

                    while (true)
                    {
                        Thread.Sleep(10);
                        c = reader.Read(buffer, 0, buffer.Length);
                        fileStream.Write(buffer, 0, c);
                        cTotal += c;
                        if (count % 50 == 0)
                        {
                            t0 = DateTime.Now;
                            avgt = cTotal / (t0 - t1).TotalSeconds;
                            Console.WriteLine("{0}  {1,7}  {2,10:0.000}  {3,10}", DateTime.Now, c, (t0 - t1).TotalSeconds, (int)avgt);
                            //                    log.Flush();
                            fileStream.Flush();
                        }
                        count++;
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.ToString());
                try
                {
                    Invoke(new Action(() => { Close(); }));
                }
                catch
                { 
                }
            }
        }

        private void On_Timer(object sender, EventArgs e)
        {
            lock (this)
            {
                label2.Text = (rms / 100.0).ToString("0.0") + " dB";
                label3.Text = (leq / 100.0).ToString("0.0") + " dB";
                label4.Text = (peak / 100.0).ToString("0.0") + " dB";

                for (timerCount = 0; timerCount < timer; timerCount++)
                {
                    InvokePaint(pictureBox, new PaintEventArgs(graphics, new Rectangle(0, 0, 1, 1)));

                    Thread.Sleep(1000 / timer - 50);

                    for (int i = 0; i < noSpectralLines; i++)
                        lastRmsSpectrum[i] = rmsSpectrum[i][timerCount];
                    for (int i = 0; i < noSpectralLines; i++)
                        lastLeqSpectrum[i] = leqSpectrum[i];
                }
            }
        }

        private void On_Paint(object sender, PaintEventArgs e)
        {
            if (timerCount >= 5)
                return;

            PictureBox control = (PictureBox)sender;
            Graphics graphics = e.Graphics;
            Size size = new Size(control.Size.Width - 1, control.Size.Height - 1);
            Pen penBlack = new Pen(Color.Black, 1);
            Pen penWhite = new Pen(Color.White, 1);
            Pen pen;
            Rectangle background = new Rectangle(new Point(0, 0), size);
            graphics.DrawRectangle(penBlack, background);
            double xScale = (double)size.Width / (noSpectralLines - 1);
            int buttom = 3500;
            int range = 6000;
            double yScale = (double)size.Height / range;
            double yButtom = buttom * yScale;
            double yTop = (buttom + range) * yScale;
            int lineWidth1 = (int)xScale - 1;
            int lineWidth2 = (int)xScale - 2;

            for (int i = 0; i < noSpectralLines - 1; i++)
            {
                int x = (int)(i * xScale) + 1;

                int yRms = (int)(yTop - lastRmsSpectrum[i] * yScale);
                Point p1 = new Point(x, yRms);
                Point p2 = p1 + new Size(lineWidth2, 0);

                int yLeq = (int)(yTop - lastLeqSpectrum[i] * yScale);
                int heightLeq = size.Height - yLeq;
                Rectangle r = new Rectangle(x, yLeq, lineWidth1, heightLeq);

                graphics.DrawLine(penWhite, p1, p2);
                graphics.FillRectangle(Brushes.White, r);

                yRms = (int)(yTop - rmsSpectrum[i][timerCount] * yScale);
                p1 = new Point(x, yRms);
                p2 = p1 + new Size(lineWidth2, 0);

                yLeq = (int)(yTop - leqSpectrum[i] * yScale);
                heightLeq = size.Height - yLeq;
                r = new Rectangle(x, yLeq, lineWidth1, heightLeq);

                if (p2.Y < r.Y)
                    pen = penBlack;
                else
                    pen = penWhite;

                graphics.FillRectangle(Brushes.Black, r);
                graphics.DrawLine(pen, p1, p2);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
