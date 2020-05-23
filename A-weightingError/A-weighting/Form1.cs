using System;
using System.Windows.Forms;
using JH.Applications;
using JH.Applications;

namespace A_weighting
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int samplingFrequency = 48000;
            double f1;
            double f2;
            double f3;
            double f4;
            CalculateConstants(out f1, out f2, out f3, out f4);
            double scaleA = AFrequencyResponse(1000, f1, f2, f3, f4);
            double scaleD = DFrequencyResponsePoles(1000);
            int N = 1024;
            int M = (int)Math.Log10(N);
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = samplingFrequency;
            Complex[] spectrum = new Complex[N];
            for (int i = 1; i < N / 2; i++)
            {
                double f = i * (double)48000 / N;
                spectrum[i].re = Math.Pow(10, -(DFrequencyResponsePoles(f) - scaleD) / 20) / Math.Pow(10, -(AFrequencyResponse(f, f1, f2, f3, f4) - scaleA) / 20);
                spectrum[N - i].re = spectrum[i].re;
                spectrum[i].im = 0;
            }

            spectrum[N - 1] = spectrum[0] = spectrum[1] = spectrum[2];
            spectrum[N / 2] = spectrum[N / 2 - 1];
            waveIO.SaveMagnitude("C:/users/jhee/spectrum.wav", spectrum, 0);
            FFT fft = new FFT();
            fft.Init(N, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftInverse(spectrum);

            waveIO.SaveRealPart("C:/users/jhee/test.wav", spectrum, 1000);
            fft.Free();
            Close();
        }

        private void CalculateConstants(out double f1, out double f2, out double f3, out double f4)
        {
            double D = 1 / Math.Sqrt(2);
            double fr = 1000;
            double fl = Math.Pow(10, 1.5);
            double fh = Math.Pow(10, 3.9);
            double fa = Math.Pow(10, 2.45);
            double b = 1 / (1 - D) * (fr * fr + fl * fl * fh * fh / fr / fr - D * (fl * fl + fh * fh));
            double c = fl * fl * fh * fh;
            f1 = Math.Sqrt((-b - Math.Sqrt(b * b - 4 * c)) / 2);
            f4 = Math.Sqrt((-b + Math.Sqrt(b * b - 4 * c)) / 2);
            f2 = (3 - Math.Sqrt(5)) / 2 * fa;
            f3 = (3 + Math.Sqrt(5)) / 2 * fa;
        }

        private double AFrequencyResponse(double f, double f1, double f2, double f3, double f4)
        {
            return 20 * Math.Log10(f4 * f4 * f * f * f * f / ((f * f + f1 * f1) * Math.Sqrt(f * f + f2 * f2) * Math.Sqrt(f * f + f3 * f3) * (f * f + f4 * f4)));
        }
        private double DFrequencyResponse(double f)
        {
            double fs = 48000;

            BiQuad[] biQuads = new BiQuad[3];
            for (int i = 0; i < biQuads.Length; i++)
            {
                biQuads[i] = new BiQuad();
            }

            biQuads[0].a1 = -1.34730722798;
            biQuads[0].a2 = 0.349057529796;
            biQuads[0].b0 = 0.965250965250;
            biQuads[0].b1 = -1.34730163086;
            biQuads[0].b2 = 0.382050665614;

            biQuads[1].a1 = -1.89387049481;
            biQuads[1].a2 = 0.895159769170;
            biQuads[1].b0 = 0.946969696969;
            biQuads[1].b1 = -1.89393939393;
            biQuads[1].b2 = 0.946969696969;

            biQuads[2].a1 = -1.34730722798;
            biQuads[2].a2 = 0.349057529796;
            biQuads[2].b0 = 0.646665428100;
            biQuads[2].b1 = -0.38362237137;
            biQuads[2].b2 = -0.26304305672;

            double a = 1;
            for (int i = 0; i < 3; i++)
            {
                Complex z = new Complex(Math.Cos(2 * Math.PI * f / fs), Math.Sin(2 * Math.PI * f / fs));
                a *= Complex.AbsSqr(biQuads[i].b0 * z * z + biQuads[i].b1 * z + biQuads[i].b2) / Complex.AbsSqr(z * z + biQuads[i].a1 * z + biQuads[i].a2);
            }
            return 10 * Math.Log10(a);
        }
        private double DFrequencyResponsePoles(double f)
        {
            double fs = 48000;
            double[] p = new double[6];
            double gain = 0.47203647838842;
            double z0 = 0.460572116402958;
            double z1 = -0.371212594063622;
            p[0] = 0.997423813716753;
            p[1] = 0.997191730580167;
            p[2] = 0.985993979692904;
            p[3] = 0.908163292148272;
            p[4] = 0.391259074379383;
            p[5] = 0.391259074379383;

            Complex a = new Complex(gain, 0);
            Complex z = new Complex(Math.Cos(2 * Math.PI * f / fs), Math.Sin(2 * Math.PI * f / fs));
            a *= (z - 1) * (z - 1) * (z - 1) * (z - 1) * (z - z0) * (z - z1);
            for (int i = 0; i < p.Length; i++)
                a /= z - p[i];

            return 10 * Math.Log10(Complex.AbsSqr(a));
        }
    }
}
