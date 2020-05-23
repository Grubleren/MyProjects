using System;
using System.Windows.Forms;

using JH.Applications;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int fs = 1;
        double f1;
        double f2;
        double f3;
        double f4;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CalculateA_weighting();
            CalculateC_weighting();
            CalculateC_weightingStep();
            Close();
        }

        private void CalculateC_weightingStep()
        {
            double[] data = new double[1000];
            for (int i = 0; i < 1000; i++)
            {
                data[i] = StepResponseC(i /48000.0);
            }
        }

        private void CalculateA_weighting()
        {
            CalculateConstants();
            double scale = Math.Sqrt(Complex.AbsSqr(FrequencyResponseA(1000)));
            int length = fs / 10;
            double[] data = new double[length];
            for (int i = 0; i < length; i++)
                data[i] = 25000 + 500 * 10 * Math.Log10(Complex.AbsSqr(FrequencyResponseA((double)i / length * fs / 2) / scale));
            WaveIO w = new WaveIO();
            w.SamplingFrequency = 2000 * length / fs;
            w.SaveRealData("C:/users/jhee/A-weighting.wav", data, 1);
        }

        private void CalculateC_weighting()
        {
            CalculateConstants();
            double scale = Math.Sqrt(Complex.AbsSqr(FrequencyResponseC(1000)));
            int length = fs / 10;
            double[] data = new double[length];
            for (int i = 0; i < length; i++)
                data[i] = 25000 + 500 * 10 * Math.Log10(Complex.AbsSqr(FrequencyResponseC((double)i / length * fs / 2) / scale));
            WaveIO w = new WaveIO();
            w.SamplingFrequency = 2000 * length / fs;
            w.SaveRealData("C:/users/jhee/C-weighting.wav", data, 1);
        }

        private double Omega(double f)
        {
            return 2 * Math.PI / fs * f;
        }

        private void CalculateConstants()
        {
            double D = 1 / Math.Sqrt(2);
            double fr = 1000;
            double fl = Math.Pow(10, 1.5);
            double fh = Math.Pow(10, 3.9);
            double fa = Math.Pow(10, 2.45);
            double b = 1 / (1 - D) * (fr * fr + fl * fl * fh * fh / fr / fr - D * (fl * fl + fh * fh));
            double c = fl * fl * fh * fh;
            f1 = -Math.Sqrt((-b - Math.Sqrt(b * b - 4 * c)) / 2);
            f4 = -Math.Sqrt((-b + Math.Sqrt(b * b - 4 * c)) / 2);
            f2 = -(3 - Math.Sqrt(5)) / 2 * fa;
            f3 = -(3 + Math.Sqrt(5)) / 2 * fa;
        }

        private Complex FrequencyResponseA(double f)
        {
            //FR = f4*f4*f*f*f*f / ((f * f + f1 * f1) * Math.Sqrt(f * f + f2 * f2) * Math.Sqrt(f * f + f3 * f3) * (f * f + f4 * f4));
            Complex zw = new Complex(Math.Cos(Omega(f)), -Math.Sin(Omega(f)));
            double s1 = Omega(f1);
            double s2 = Omega(f2);
            double s3 = Omega(f3);
            double s4 = Omega(f4);
            double p1 = (2 + s1) / (2 - s1);
            double p2 = (2 + s2) / (2 - s2);
            double p3 = (2 + s3) / (2 - s3);
            double p4 = (2 + s4) / (2 - s4);
            Complex biQuad1 = (1 - zw) * (1 - zw) / ((1 - p1 * zw) * (1 - p1 * zw));
            Complex biQuad2 = (1 - zw) * (1 - zw) / ((1 - p2 * zw) * (1 - p3 * zw));
            Complex biQuad3 = (1 + 0.24 * zw) * (1 + 0.24 * zw) / ((1 - p4 * zw) * (1 - p4 * zw));
            Complex FR = biQuad1 * biQuad1 * biQuad1;
            return FR;
        }

        private Complex FrequencyResponseC(double f)
        {
            //FR = f4*f4*f*f / ((f * f + f1 * f1) * (f * f + f4 * f4));
            Complex zw = new Complex(Math.Cos(Omega(f)), -Math.Sin(Omega(f)));
            double s1 = Omega(f1);
            double s4 = Omega(f4);
            double p1 = (2 + s1) / (2 - s1);
            double p4 = (2 + s4) / (2 - s4);
            Complex biQuad1 = (1 - zw) * (1 - zw) / ((1 - p1 * zw) * (1 - p1 * zw));
            Complex biQuad2 = (1 + 0.24 * zw) * (1 + 0.24 * zw) / ((1 - p4 * zw) * (1 - p4 * zw));
            Complex FR = biQuad1 * biQuad2;
            return FR;
        }

        private double StepResponseC(double t)
        {
            double A1 = -Omega(f1 + f4) / Math.Pow(Omega(f1 - f4), 3);
            double A2 = Omega(f1) / Math.Pow(Omega(f1 - f4), 3);

            double B1 = -Omega(f1 + f4) / Math.Pow(Omega(f4 - f1), 3);
            double B2 = Omega(f4) / Math.Pow(Omega(f4 - f1), 3);

            return (A1 * Math.Exp(Omega(f1) * t) + A2 * t * Math.Exp(Omega(f1) * t) + B1 * Math.Exp(Omega(f4) * t) + B2 * t * Math.Exp(Omega(f4) * t)) * Omega(f4) * Omega(f4);

        }
    }
}
