using System;

using JH.Applications;
using System.Collections.Generic;
using System.Threading;

namespace JH.Applications
{
    public class FftAnalysis : IFunctionBlock
    {
        public enum AveragingType
        {
            Linear,
            Exponential
        }

        private BufferData input;
        private FftData output;
        public FftSetup setup;

        private int N;
        private double[] hanning;
        double factor;
        double alpha;
        double beta;

        private FFT fft;

        public FftAnalysis(DataType dataType)
        {
            output = new FftData(dataType);
            fft = new FFT();
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
                double[] inputBuffer = input.buffer;
                if (setup.averagingType == AveragingType.Linear || output.count < setup.numberOfAverages)
                    alpha = (double)output.count / (output.count + 1);
                else
                    alpha = 1 - 2.0 / (setup.numberOfAverages + 1);
                beta = 1 - alpha;

                for (int i = 0; i < N; i++)
                {
                    output.timeSignal[i] = inputBuffer[i];
                    output.instSpectrum[i].re = inputBuffer[i] * hanning[i];
                    output.instSpectrum[i].im = 0;
                }

                fft.FftForward(output.instSpectrum);

                for (int i = 0; i < output.autoSpectrum.Length; i++)
                {
                    double power = Complex.AbsSqr(output.instSpectrum[i]) * factor;
                    if (i == 0)
                        power *= 0.5;
                    output.autoSpectrum[i] = output.autoSpectrum[i] * alpha + power * beta;
                }
                for (int i = 0; i < N; i++)
                {
                    output.instSpectrum[i] = new Complex(0, 0);
                }
                output.instSpectrum[0].re = Math.Sqrt(2*output.autoSpectrum[0]);
                output.instSpectrum[N / 2].re = 0;
                for (int i = 1; i < output.autoSpectrum.Length; i++)
                {
                    output.instSpectrum[i].re = Math.Sqrt(output.autoSpectrum[i]);
                    output.instSpectrum[N - i].re = output.instSpectrum[i].re;
                }
                fft.FftInverse(output.instSpectrum);
                for (int i = 0; i < N / 2; i++)
                {
                    output.autoCorrelation[i] = Math.Abs(output.instSpectrum[i].re);
                }
                output.count++;
                output.newData = true;
            }
            //else
            //    Thread.Sleep(1);
        }

        public void Reset()
        {
            for (int i = 0; i < output.autoSpectrum.Length; i++)
                output.autoSpectrum[i] = 0;

            output.count = 0;
        }

        public void UpdateSettings()
        {
            N = 1 << setup.M;
            output.Allocate(N);
            hanning = new double[N];
            for (int i = 0; i < N; i++)
                hanning[i] = (1 - Math.Cos(2 * Math.PI / N * i));

            fft.Free();
            fft.Init(this.setup.M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            factor = 2.0 / N / N / 1000;
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input = (BufferData)measureData;
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }
    }

    public class FftData : FunctionBlockData
    {
        public FftData(DataType dataType) : base(dataType)
        {

        }

        public void Allocate(int length)
        {
            instSpectrum = new Complex[length];
            autoCorrelation = new double[length / 2];
            autoSpectrum = new double[length / 2];
            timeSignal = new double[length];
        }

        public override object Clone()
        {
            FftData data = new FftData(dataType);
            data.timeSignal = (double[])timeSignal.Clone();
            data.instSpectrum = (Complex[])instSpectrum.Clone();
            data.autoSpectrum = (double[])autoSpectrum.Clone();
            data.autoCorrelation = (double[])autoCorrelation.Clone();
            data.count = count;
            return data;
        }

        public double[] timeSignal;
        public Complex[] instSpectrum;
        public double[] autoSpectrum;
        public double[] autoCorrelation;
        public int count;
    }

    public class FftSetup
    {
        public int M;
        public int overlap;
        public FftAnalysis.AveragingType averagingType;
        public int numberOfAverages;
    }
}
