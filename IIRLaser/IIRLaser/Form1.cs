using JH.Applications;
using JH.Applications;
using System;
using System.Threading;
using System.Windows.Forms;

namespace IIRLaser
{
    public partial class Form1 : Form
    {
        AutoResetEvent evnt = new AutoResetEvent(false);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Start));
            thread.Start();

            evnt.WaitOne();
            Close();
        }

        private void Start()
        {
            int M = 18;
            int N = 1 << M;
            int order = 7;

            Complex[] dataIn = new Complex[N];
            Complex[] dataOut = new Complex[N];
            double[] x = new double[order + 1];
            double[] y = new double[order + 1];
            double[] a = new double[]{1, -4.635224459281135, 9.503495593148996, -11.089169381746473, 7.920984117024474, -3.453347362318108, 0.849082221942866, -0.090660318522486};
            //a[1] = 4.824399;
            //a[2] = -10.64609;
            //a[3] = 13.73417;
            //a[4] = -11.11714;
            //a[5] = 5.623224;
            //a[6] = -1.641968;
            //a[7] = 0.2132024;
            double[] b = new double[] {0.002522944222613, -0.004047837406924, 0.005520360898625, -0.001415262590246, -0.001415262590246, 0.005520360898625, -0.004047837406924, 0.002522944222613 };
            //b[0] = 0.3478958e-2;
            //b[1] = -0.4541443e-2;
            //b[2] = 0.7218781e-2;
            //b[3] = -0.1057617e-2;
            //b[4] = -0.1057617e-2;
            //b[5] = 0.7218781e-2;
            //b[6] = -0.4541443e-2;
            //b[7] = 0.3478958e-2;

            GenerateDataIn(dataIn);

            int i, j;
            double vn, yout;
            for (int n = 0; n < N; n++)
            {
                vn = dataIn[n].re;

                for (j = 0; j < 7; j++)
                    vn += -a[j + 1] * y[j];

                yout = b[0] * vn;
                for (j = 0; j < 7; j++)
                    yout += b[j + 1] * y[j];
                dataOut[n].re = yout;

                for (j = 7 - 1; j >= 1; j--)
                    y[j] = y[j - 1];
                y[0] = vn;
            }

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 8192;
            waveIO.SaveRealPart("C:/IIRResp.wav", dataOut, 100);

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftForward(dataOut);

            waveIO.SamplingFrequency = 1;
            waveIO.SaveMagnitude("C:/IIRFRF.wav", dataOut, 50000);
            evnt.Set();
        }

        private void GenerateDataIn(Complex[] dataIn)
        {
            double fs = 8192;
            double f0 = 2000 / fs;
            double f1 = 3200 / fs;
            double duration = 30 * fs;
            double S = (f1 - f0) / duration;
            double scale = 1;

            for (int i = 0; i < dataIn.Length; i++)
            {
                double f = S * i + f0;
                if (f * fs > 1500 && f * fs < 1510)
                    scale = 5;
                else
                    scale = 1;

                dataIn[i].re = 0;//scale * Math.Sin(2 * Math.PI * (0.5 * S * i * i + f0 * i)) * Math.Sin(2 * Math.PI * (0.5 * S * i * i + f0 * i));
            }
            dataIn[0].re = 1;
        }

    }
}
