using System;
using System.Windows.Forms;
using System.Threading;

using JH.Applications;

namespace JH.Calculations
{
    public partial class Form1 : Form
    {
        int samplingFrequency;
        int N;
        int M;

        double f1;
        double f2;
        double f3;
        double f4;

        WaveIO waveIO;

        Complex[] D;
        Complex[] quotient;
        double[] denominatorLast;

        enum Type
        {
            Numerator,
            Denominator
        }

        int numeratorOrder;
        int denominatorOrder;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            samplingFrequency = 48000;
            M = 16;
            N = (int)Math.Pow(2, M);
            D = new Complex[N];
            Complex[] numerator = new Complex[N];
            Complex[] denominator = new Complex[N];
            denominatorLast = new double[N];
            quotient = new Complex[N];


            waveIO = new WaveIO();
            waveIO.SamplingFrequency = N / 48;

            CalculateAfilterConstants();

            LeastMeanSquare linearRegression = new LeastMeanSquare();
            linearRegression.Aevent += new AEventHandler(Aevent);
            linearRegression.Devent += new DEventHandler(Devent);
            double[] result;

            InitialGuessNumerator(numerator);
            InitialGuessDenominator(denominator);

            NewGuess(denominator, Type.Denominator);

            while (true)
            {
                Complex scale;
                int refLine = N*1000/48000;

                double epsilon = linearRegression.GeneralComplex(numeratorOrder, N, out result);
                Console.WriteLine("Epsilon: " + epsilon);
                Console.WriteLine("Numerator:");
                foreach (double r in result)
                    Console.WriteLine(r);

                scale = new Complex(0, 0);
                for (int j = 0; j < result.Length; j++)
                    scale += result[j] * exp(j, -refLine);
                scale = scale * PZAssumption(refLine) / denominator[refLine];
                scale.re = Math.Sqrt(Complex.AbsSqr(scale));

                for (int i = 0; i < N; i++)
                {
                    numerator[i] = new Complex(0, 0);
                    for (int j = 0; j < result.Length; j++)
                        numerator[i] += result[j] * exp(j, -i) / scale.re;
                    quotient[i] = numerator[i] * PZAssumption(i) / denominator[i];
                }

                CheckQuotient();

                waveIO.SaveMagnitude("C:/A/Magresult.wav", quotient, 50);
                waveIO.SaveWrapedPhase("C:/A/Phaseresult.wav", quotient);
                waveIO.SaveMagnitude("C:/A/Numresult.wav", numerator, 60);
                waveIO.SaveWrapedPhase("C:/A/NumPresult.wav", numerator);
                waveIO.SaveMagnitude("C:/A/Denomresult.wav", denominator, 60);
                waveIO.SaveWrapedPhase("C:/A/DenomPresult.wav", denominator);

                NewGuess(numerator, Type.Numerator);

                epsilon = linearRegression.GeneralComplex(denominatorOrder, N, out result);
                Console.WriteLine("Epsilon: " + epsilon);
                Console.WriteLine("Denominator:");
                foreach (double r in result)
                    Console.WriteLine(r);

                scale = new Complex(0, 0);
                for (int j = 0; j < result.Length; j++)
                    scale += result[j] * exp(j, -refLine);
                scale = numerator[refLine] * PZAssumption(refLine) / scale;
                scale.re = Math.Sqrt(Complex.AbsSqr(scale));

                for (int i = 0; i < N; i++)
                {
                    denominator[i] = new Complex(0, 0);
                    for (int j = 0; j < result.Length; j++)
                        denominator[i] += result[j] * exp(j, -i) * scale.re;
                    quotient[i] = numerator[i] * PZAssumption(i) / denominator[i];
                }

                CheckQuotient();

                waveIO.SaveMagnitude("C:/A/Magresult.wav", quotient, 50);
                waveIO.SaveWrapedPhase("C:/A/Phaseresult.wav", quotient);
                waveIO.SaveMagnitude("C:/A/Numresult.wav", numerator, 60);
                waveIO.SaveWrapedPhase("C:/A/NumPresult.wav", numerator);
                waveIO.SaveMagnitude("C:/A/Denomresult.wav", denominator, 60);
                waveIO.SaveWrapedPhase("C:/A/DenomPresult.wav", denominator);

                NewGuess(denominator, Type.Denominator);
            }
        }

        private void NewGuess(Complex[] newGuess, Type type)
        {
            if (type == Type.Numerator)
                Denominator(D, newGuess);
            else if (type == Type.Denominator)
                Numerator(D, newGuess);

            PowerHilbert(M, D);

            for (int i = 0; i < N; i++)
                D[i] = Math.Exp(D[i].re) * new Complex(Math.Cos(D[i].im), Math.Sin(D[i].im));

            waveIO.SaveMagnitude("C:/A/Dresult.wav", D, 60);
            waveIO.SaveWrapedPhase("C:/A/DPhaseresult.wav", D);
}

        private void Denominator(Complex[] data, Complex[]  numerator)
        {
            for (int i = 1; i < data.Length / 2 + 1; i++)
            {
                double f = Frequency(i);
                data[i].re = Math.Log(Complex.AbsSqr(numerator[i] * PZAssumption(i) / FrequencyResponseA(f)));
                if (data[i].re < -10000 || data[i].re > 10000 || double.IsNaN(data[i].re) || double.IsNaN(data[i].re))
                    throw new InvalidProgramException("Sludder");
                data[i].im = 0;
                data[N - i] = data[i];
            }
            data[0] = 2 * data[1] - data[2];
        }

        private void Numerator(Complex[] data, Complex[] denominator)
        {
            for (int i = 1; i < data.Length / 2 + 1; i++)
            {
                double f = Frequency(i);
                data[i].re = Math.Log(Complex.AbsSqr(denominator[i] * FrequencyResponseA(f) / PZAssumption(i)));
                if (data[i].re < -10000 || data[i].re > 10000 || double.IsNaN(data[i].re) || double.IsNaN(data[i].re))
                    throw new InvalidProgramException("Sludder");
                data[i].im = 0;
                data[N - i] = data[i];
            }
            data[0] = 2 * data[1] - data[2];
        }

        private void CalculateAfilterConstants()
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

        private double FrequencyResponseA(double f)
        {
            double FR = FRA(f) / FRA(1000);
            return FR;
        }

        private double FRA(double f)
        {
            double FR = (f4 * f4 * f * f * f * f) / ((f * f + f1 * f1) * Math.Sqrt(f * f + f2 * f2) * Math.Sqrt(f * f + f3 * f3) * (f * f + f4 * f4));
            return FR;
        }

        private void CheckQuotient()
        {
            double max = double.MinValue;
            double min = double.MaxValue;
            int iMax = 0;
            int iMin = 0;
            for (int i = (int)(10.0 / samplingFrequency * N); i < 20000.0 / samplingFrequency * N; i++)
            {
                double f = Frequency(i);
                double dBdeviation = 10 * Math.Log10(Complex.AbsSqr(quotient[i])) - 20 * Math.Log10(FrequencyResponseA(f));
                if (dBdeviation > max)
                {
                    iMax = i;
                    max = dBdeviation;
                }
                if (dBdeviation < min)
                {
                    iMin = i;
                    min = dBdeviation;
                }
            }
            Console.WriteLine("max - min: {0:0.0}", max - min);
            Console.WriteLine("Frequency of max: {0:0.0} max: {1:0.0}", Frequency(iMax), max);
            Console.WriteLine("Frequency of min: {0:0.0} min: {1:0.0}", Frequency(iMin), min);
        }

        private Complex Aevent(int k, int p)
        {
            return exp(k, -p);
        }

        private Complex Devent(int p)
        {
            return D[p];
        }

        private void InitialGuessNumerator(Complex[] numerator)
        {
            // 0,588795728707327
            // 0,0654092144108714
            //-0,0719964045776773

            numeratorOrder = 3;
            double z20 = 1;
            double z21 = 0;
            double z22 = 0;

            for (int p = 0; p < numerator.Length; p++)
                numerator[p] = SecondOrderFilter(p, z20, z21, z22);
        }

        private void InitialGuessDenominator(Complex[] denominator)
        {
            // 121225,509275973
            //-182790,987435143
            //  76943,7049565694
            // -11019,494631283
            //   3401,88252420282

            denominatorOrder = 5;
            double p20 = 1;
            double p21 = -0.907859101;
            double p22 = 0;

            double p30 = 1;
            double p31 = -0.6;
            double p32 = 0.09;

            denominatorLast[0] = p20 * p30;
            denominatorLast[1] = p20 * p31 + p21 * p30;
            denominatorLast[2] = p20 * p32 + p21 * p31 + p22 * p30;
            denominatorLast[3] = p21 * p32 + p22 * p31;
            denominatorLast[4] = p22 * p32;

            for (int p = 0; p < denominator.Length; p++)
                denominator[p] = SecondOrderFilter(p, p20, p21, p22) * SecondOrderFilter(p, p30, p31, p32);
        }

        private Complex PZAssumption(int p)
        {
            double z00 = 1;
            double z01 = -2;
            double z02 = 1;

            double z10 = 1;
            double z11 = -2;
            double z12 = 1;

            double z20 = 1;
            double z21 = 0;
            double z22 = 0;

            double p00 = 1;
            double p01 = -1.994614195;
            double p02 = 0.994621446;

            double p10 = 1;
            double p11 = -0.986000783;
            double p12 = 0;

            double p20 = 1;
            double p21 = 0;
            double p22 = 0;

            double p30 = 1;
            double p31 = 0;
            double p32 = 0;

            Complex ZC = SecondOrderFilter(p, z00, z01, z02) * SecondOrderFilter(p, z10, z11, z12) * SecondOrderFilter(p, z20, z21, z22);
            Complex PC = SecondOrderFilter(p, p00, p01, p02) * SecondOrderFilter(p, p10, p11, p12) * SecondOrderFilter(p, p20, p21, p22) * SecondOrderFilter(p, p30, p31, p32);
            Complex PZC = ZC / PC;
            return PZC;
        }

        private Complex SecondOrderFilter(int p, double c0, double c1, double c2)
        {
            return c0 + c1 * exp(1, -p) + c2 * exp(2, -p);
        }

        private Complex exp(int k, int p)
        {
            double phi = 2 * Math.PI / N * k * p;
            return new Complex(Math.Cos(phi), Math.Sin(phi));
        }

        private double Frequency(int j)
        {
            return ((double)samplingFrequency / N * j);
        }

        private void PowerHilbert(int M, Complex[] data)
        {
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            fft.FftInverse(data);

            for (int i = 1; i < data.Length / 2; i++)
            {
                data[i + N / 2] = new Complex(0, 0);
            }
            data[0] /= 2;
            data[N / 2] /= 2;
        
            fft.FftForward(data);
            
            fft.Free();
        }
    }
}
