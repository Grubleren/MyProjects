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
using JH.Applications;


namespace CompareWords
{

    public partial class Form1 : Form
    {
        FileStream stream1;
        FileStream stream2;
        FileStream stream3;
        BinaryWriter writer3;
        DisplayComponent display;

        public Form1()
        {
            InitializeComponent();
            display = new DisplayComponent();
            Controls.Add(display);
            display.Width = 400;
            display.Height = 300;
            display.Location = new Point(100, 100);
            display.min_x = 0;
            display.max_x = 16;
            display.min_y = 0;
            display.max_y = 80;
            display.min_tic_x = 0;
            display.tic_intv_x = 1;
            display.min_tic_y = display.min_y;
            display.tic_intv_y = 10;
            display.frame = 50;

            string word = "En2";

            stream1 = new FileStream(word + ".dat", FileMode.Open, FileAccess.Read);
            stream2 = new FileStream("En3" + ".dat", FileMode.Open, FileAccess.Read);
            stream3 = new FileStream(word + ".sig", FileMode.Create, FileAccess.Write);
            writer3 = new BinaryWriter(stream3);

            int nFreq = 17;
            double[][] data1 = GetWord(stream1, nFreq);
            double[][] data2 = GetWord(stream2, nFreq);

            int size = Math.Min(data1.Length, data2.Length);

            double[,] graphData = new double[nFreq, 2];
            display.SizeChanged();
            for (int j = 0; j < size; j++)
            {


                for (int i = 0; i < graphData.GetLength(0); i++)
                {
                    graphData[i, 0] = i + display.min_x;
                    double v = data1[j][i];
                    graphData[i, 1] = 10 * Math.Log10(v);

                       Console.Write("{0,4:0}",graphData[i, 1]);

                }
                Console.WriteLine();
                display.graphData = graphData;
                display.DrawGraphNoClear();
            }


            int M = (int)Math.Ceiling(Math.Log10(size * 2) / Math.Log10(2));
            int N = 1 << M;

            double[] corr = new double[N];
            double max;
            int[] maxIndex = new int[nFreq];

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            for (int j = 0; j < nFreq; j++)
            {
                Complex[] d1 = new Complex[N];
                Complex[] d2 = new Complex[N];
                for (int i = 0; i < size; i++)
                    d1[i].re = 10 * Math.Log10(data1[i][j]);
                for (int i = 0; i < size; i++)
                    d2[i].re = 10 * Math.Log10(data2[i][j]);

                fft.FftForward(d1);
                fft.FftForward(d2);

                for (int i = 0; i < N; i++)
                    d1[i] *= Complex.Conjugate(d2[i]);

                fft.FftInverse(d1);

                for (int i = 0; i < N; i++)
                    corr[i] = d1[i].re;

                if (j == 9)
                    for (int i = N / 2; i < 3 * N / 2; i++)
                        Console.WriteLine("{0,5:0}         {1,25:0.0000}", i % N, corr[i % N]);

                max = double.MinValue;
                maxIndex[j] = 0;
                for (int i = 0; i < N; i++)
                    if (corr[i] > max)
                    {
                        max = corr[i];
                        maxIndex[j] = i > 127 ? i - N: i;
                    }
                Console.WriteLine("{0,10:0}",  max);

                writer3.Write(max);


            }
            fft.Free();
            stream3.Close();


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

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
