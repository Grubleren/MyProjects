using JH.Applications;
using System;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class LinearPrediction : Form
    {
        double w0;
        double[] w;
        double[] result;
        double[] result1;
        int P;

        public LinearPrediction()
        {
            InitializeComponent();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            int samplingFrequency = 48000;
            int L = 15;
            int N = L / 2 + 1;
            P = 1000;
            double pInv = 1.0 / P;

            w0 = 100 * 2 * Math.PI / samplingFrequency;

            w = new double[P];
            for (int p = 0; p < P; p++)
                w[p] = p * pInv * Math.PI;

            LeastMeanSquare leastMeanSquare = new LeastMeanSquare();
            leastMeanSquare.Adevent += new ADEventHandler(A);
            leastMeanSquare.Ddevent += new DDEventHandler(D);

            leastMeanSquare.GeneralReal(N, P, out result);
            result1 = (double[])result.Clone();

            CheckResult(1, N, result);

            leastMeanSquare.Ddevent -= new DDEventHandler(D);
            leastMeanSquare.Ddevent += new DDEventHandler(D1);

            leastMeanSquare.GeneralReal(N, P, out result);

            Check(N, result1, result);

            leastMeanSquare.Adevent -= new ADEventHandler(A);
            leastMeanSquare.Ddevent -= new DDEventHandler(D1);

            this.Close();
        }

        private double A(int n, int p)
        {
            double wp = w[p];

            if (n == 0)
                return 1;
            else
                return 2 * Math.Cos(wp * n);
        }

        private double D(int p)
        {
            double wp = w[p];

            if (wp < w0)
                return 1;
            else
                return Math.Sqrt(wp / w0);
        }

        private double D1(int p)
        {
            double wp = w[p];

            if (wp < w0)
                return 1;
            else
                return 1 / Math.Sqrt(wp / w0) * Response(p, result1.Length, result1);
        }

        private void CheckResult(int q, int N, double[] result)
        {
            int P1 = 1000;

            double[] ratio = new double[P1];
            double[] response = new double[P1];
            double[] org = new double[P1];
            double max = double.MinValue;
            double min = double.MaxValue;
            double r0;

            if (q == 1)
                r0 = D((int)(w0 / Math.PI * P)) / Response((int)(w0 / Math.PI * P), N, result);
            else
                r0 = D1((int)(w0 / Math.PI * P)) / Response((int)(w0 / Math.PI * P), N, result);

            for (int p1 = 0; p1 < P1; p1++)
            {
                int p = (int)((double)p1 / P1 * P);
                response[p1] = 20 * Math.Log10(Response(p, N, result));
                if (q == 1)
                    org[p1] = 20 * Math.Log10(D(p));
                else
                    org[p1] = 20 * Math.Log10(D1(p));

                ratio[p1] = org[p1] - response[p1];
                max = Math.Max(max, ratio[p1]);
                min = Math.Min(min, ratio[p1]);
            }

        }

        private void Check(int N, double[] result1, double[] result)
        {
            int P1 = 1000;

            double[] ratio = new double[P1];
            double[] response = new double[P1];
            double[] response1 = new double[P1];
            double[] org = new double[P1];
            double max = double.MinValue;
            double min = double.MaxValue;

            for (int p1 = 0; p1 < P1; p1++)
            {
                int p = (int)((double)p1 / P1 * P);
                response1[p1] = Response(p, N, result1);
                response[p1] = Response(p, N, result);
                org[p1] = D(p);

                ratio[p1] = response[p1] / response1[p1] /org[p1];
                max = Math.Max(max, ratio[p1]);
                min = Math.Min(min, ratio[p1]);
            }

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = 4;

            waveIO.SaveRealData("C:/response1.wav", response1, 30000);
            waveIO.SaveRealData("C:/response.wav", response, 30000);
            waveIO.SaveRealData("C:/ratio.wav", ratio, 30000);
            waveIO.SaveRealData("C:/org.wav", org, 30000);

        }

        private double Response(int p, int N, double[] result)
        {
            double response = 0;
            for (int i = 0; i < N; i++)
                response += result[i] * A(i, p);

            return response;
        }
    }
}
