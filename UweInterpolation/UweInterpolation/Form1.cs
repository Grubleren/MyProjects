using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        double omc;
        int fs;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Lagrange));
            thread.Start();
        }

        void Uwe()
        {
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 48000;
            int N = 1000000;
            
            fs = 43200;
            double fc = 20000;
            omc = 2 * Math.PI * fc / fs;
            
            int L = 10;
            int P = 2 * L;

            double[] output = new double[1200000];
            double[] data = new double[N];
            double[,] result;
            double[,] matrix = new double[P, P];
            double[] vector = new double[P];

            for (int r = 0; r < P; r++)
            {
                for (int c = 0; c < P; c++)
                {
                    int h = r - c;
                    matrix[r, c] = Si(omc * h);
                }
            }

            InvertNbyN invert = new InvertNbyN();
            invert.Invert(matrix, out result);

            for (int i = 0; i < N; i++)
            {
                data[i] = 20000 * Math.Sin(2 * Math.PI / fs * i * 20000);
            }

            double delta = 0.9;
            double epsx = 0.1 * delta;
            double x = 0;
            int j = L - 1;
            int count = 0;
            while (j < -L + N)
            {
                for (int r = 0; r < P; r++)
                {
                    vector[r] = Si(omc * ((r - L + 1) - x));
                }
                double[] coef = Matrix.MulMC(result, vector);

                double y = 0;
                for (int r = 0; r < P; r++)
                {
                    y += data[j - L + 1 + r] * coef[r];
                }

                x += delta;
                if (x > 1 - epsx)
                {
                    x -= 1;
                    j++;
                }

                output[count]=y;
                count++;
            }
            waveIO.SaveRealData("c:/users/jhee/uwe.wav", output, 1);
        }

        void Lagrange()
        {
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 48000;
            int N = 1000000;

            fs = 43200;
            double fc = 20000;
            omc = 2 * Math.PI * fc / fs;

            int L = 10;
            int P = 2 * L;

            double[] output = new double[1200000];
            double[] data = new double[N];
            double[,] result;
            double[,] matrix = new double[P, P];
            double[] vector = new double[P];

            for (int r = 0; r < P; r++)
            {
                for (int c = 0; c < P; c++)
                {
                    int h = r - c;
                    matrix[r, c] = Si(omc * h);
                }
            }

            InvertNbyN invert = new InvertNbyN();
            invert.Invert(matrix, out result);

            for (int i = 0; i < N; i++)
            {
                data[i] = 20000 * Math.Sin(2 * Math.PI / fs * i * 20000);
            }

            double delta = 0.9;
            double epsx = 0.1 * delta;
            double x = 0;
            int j = 0;
            int count = 0;
            while (j < -2*L + N)
            {
                double y = 0;
                for (int n = -L+1; n <=L; n++)
                {
                    double prod =1;
                    for (int m = -L + 1; m <= L; m++)
                    {
                        if (m != n)
                            prod *= (x - m) / (n - m);
                    }
                    y += data[j+n+L-1] * prod;
                }

                x += delta;
                if (x > 1 - epsx)
                {
                    x -= 1;
                    j++;
                }

                output[count] = y;
                count++;
            }
            waveIO.SaveRealData("c:/users/jhee/lagrange.wav", output, 1);

        }

        double Si(double x)
        {
            double y;
            if (x == 0)
                return 1;

            y = Math.Sin(x) / x;

            return y;
        }

    }
}
