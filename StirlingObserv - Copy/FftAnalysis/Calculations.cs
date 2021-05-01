using System;
using JH.Applications;
using System.IO;

namespace JH.Applications
{
    public partial class FftAnalysis : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        public class Calculations
        {
            Complex[] temp;
            Complex[] temp1;
            Complex[] temp2;
            double[] hanning;
            double factor;
            double alpha;
            double beta;
            int autoSpectrumLength;
            FFT fft;
            public AveragingType averagingType;
            public int numberOfAverages;
            double[] timeSignal;
            Complex[] instSpectrum;
            Complex[] instSpectrum1;
            Complex[] instSpectrum2;
            double[] autoSpectrum;
            double[] autoSpectrum1;
            double[] autoSpectrum2;
            Complex[] crossSpectrum;
            Complex[] frf;
            double[] autocorrelation;
            double[] autocorrelationII;
            DataObjectElement pCount;
            int count;
            double max;

            public void Calculate(double[] input)
            {
                if (averagingType == AveragingType.Linear || count < numberOfAverages)
                    alpha = (double)count / (count + 1);
                else
                    alpha = 1 - 2.0 / (numberOfAverages + 1);
                beta = 1 - alpha;

                for (int i = 0; i < input.Length; i++)
                {
                    timeSignal[i] = input[i];
                    temp[i].re = input[i] * hanning[i];
                    temp[i].im = 0;
                }

                fft.FftForward(temp);

                for (int i = 0; i < temp.Length; i++)
                    instSpectrum[i] = temp[i] * factor;
                for (int i = 0; i < autoSpectrumLength; i++)
                {
                    double power = Complex.AbsSqr(instSpectrum[i]);
                    if (i == 0)
                        power *= 0.5;
                    autoSpectrum[i] = autoSpectrum[i] * alpha + power * beta;
                }

                int N = temp.Length;
                for (int i = 0; i < N; i++)
                {
                    temp[i] = new Complex(0, 0);
                }
                for (int i = 0; i < autoSpectrum.Length; i++)
                {
                    temp[i].re = autoSpectrum[i];
                }


                double min = double.MaxValue;
                for (int i = 0; i < autoSpectrum.Length; i++)
                    if (temp[i].re > 0 && temp[i].re < min)
                        min = temp[i].re;

                for (int i = 0; i < autoSpectrum.Length; i++)
                    if (temp[i].re == 0)
                        temp[i].re = min;

                for (int i = 0; i < autoSpectrum.Length; i++)
                    temp[i].re = Math.Log(temp[i].re);
                for (int i = autoSpectrum.Length; i <= N / 2; i++)
                    temp[i].re = temp[autoSpectrum.Length - 1].re;

                for (int i = 1; i < N / 2; i++)
                    temp[N - i].re = temp[i].re;

                fft.FftInverse(temp);

                temp[0] *= 0.5;
                temp[N/2] *= 0.5;
                int n4 = N / 2 + 1;
                for (int i = n4; i < N; i++)
                {
                    temp[i] = new Complex(0, 0);
                }


                fft.FftForward(temp);

                max = double.MinValue;
                for (int i = 0; i < N; i++)
                    if (temp[i].im > max)
                        max = temp[i].im;

                min = double.MaxValue;
                for (int i = 0; i < N; i++)
                    if (temp[i].im < min)
                        min = temp[i].im;

                WaveIO waveIO = new WaveIO();
                waveIO.SamplingFrequency = 5;
                // waveIO.SaveImagPart("c:/users/jhee/impavgim.wav", temp, 1000);

                //waveIO.SaveRealPart("c:/users/jhee/impavgre.wav", temp, 1000);

                for (int i = 0; i < autoSpectrum.Length; i++)
                {
                    temp[i] = Math.Exp(temp[i].re) * new Complex(Math.Cos(temp[i].im), Math.Sin(temp[i].im));
                }
                for (int i = autoSpectrum.Length; i < N / 2; i++)
                {
                    temp[i] = temp[autoSpectrum.Length - 1];
                }
                for (int i = N / 2; i < N; i++)
                {
                    temp[i] = new Complex(0, 0);
                }

                fft.FftInverse(temp);

                int skip = (int)(0.005 * 51200);
                max = double.MinValue;
                for (int i = skip; i < N; i++)
                {
                    if (Math.Abs(temp[i].re) > max)
                        max = Math.Abs(temp[i].re);
                }
                double factor1 = 30000 / max;
                for (int i = skip; i < N; i++)
                    temp[i - skip] = temp[i] * factor1;
                for (int i = N - skip; i < N; i++)
                    temp[i] = new Complex(0, 0);
                autocorrelation[N / 2 - 1] = 0;
                for (int i = 0; i < N / 2 - 1; i++)
                {
                    autocorrelation[N / 2 - i - 2] = autocorrelation[N / 2 - i - 1] + temp[N / 2 - i - 1].re * temp[N / 2 - i - 1].re;
                    autocorrelationII[i] = temp[i].re * temp[i].re + temp[i].im * temp[i].im;
                }
 //               Console.WriteLine(RT(autocorrelationII));
                count++;
                pCount.data = count;
            }

            private double RT(double[] decay)
            {
                double rt;
                double sumX = 0;
                double sumX2 = 0;
                double sumY = 0;
                double sumY2 = 0;
                double sumXY = 0;
                int count = 0;
                int startIndex = 9600;
                int stopIndex = 48000-9600;

                for (int i = startIndex; i < stopIndex; i++)
                {
                    double level = 10*Math.Log10(decay[i]);
                    sumX += i;
                    sumY += level;
                    sumX2 += i * i;
                    sumY2 += level * level;
                    sumXY += i * level;
                    count++;
                }

                if (count < 2)
                {
                    rt = 0;
                    return 0;
                }

                rt = -60/((count * sumXY - sumX * sumY) / (count * sumX2 - sumX * sumX) * 48000);
//                beta = sumY / count - alpha * sumX / count;
//                xi = 1000 * (1 - (Math.Pow((count * sumXY - sumX * sumY), 2) / ((count * sumX2 - sumX * sumX) * (count * sumY2 - sumY * sumY))));
                return rt;
            }

            public void Calculate(double[] input1, double[] input2)
            {
                if (averagingType == AveragingType.Linear || count < numberOfAverages)
                    alpha = (double)count / (count + 1);
                else
                    alpha = 1 - 2.0 / (numberOfAverages + 1);
                beta = 1 - alpha;

                for (int i = 0; i < input1.Length; i++)
                {
                    temp1[i].re = input1[i] * hanning[i];
                    temp1[i].im = 0;
                    temp2[i].re = input2[i] * hanning[i];
                    temp2[i].im = 0;
                }

                fft.FftForward(temp1);
                fft.FftForward(temp2);

                for (int i = 0; i < temp1.Length; i++)
                {
                    instSpectrum1[i] = temp1[i] * factor;
                    instSpectrum2[i] = temp2[i] * factor;
                }
                for (int i = 0; i < autoSpectrumLength; i++)
                {
                    double power1 = Complex.AbsSqr(instSpectrum1[i]);
                    double power2 = Complex.AbsSqr(instSpectrum2[i]);
                    double cre = instSpectrum1[i].re * instSpectrum2[i].re + instSpectrum1[i].im * instSpectrum2[i].im;
                    double cim =  -instSpectrum1[i].re * instSpectrum2[i].im + instSpectrum1[i].im * instSpectrum2[i].re;
                    if (i == 0)
                    {
                        power1 *= 0.5;
                        power2 *= 0.5;
                        cre *= 0.5;
                        cim *= 0.5;
                    }
                    autoSpectrum1[i] = autoSpectrum1[i] * alpha + power1 * beta;
                    autoSpectrum2[i] = autoSpectrum2[i] * alpha + power2 * beta;
                    crossSpectrum[i].re = crossSpectrum[i].re * alpha + cre * beta;
                    crossSpectrum[i].im = crossSpectrum[i].im * alpha + cim * beta;
                    frf[i] = crossSpectrum[i] / autoSpectrum1[i];
                }

            }

            public void Reset()
            {
                for (int i = 0; i < autoSpectrumLength; i++)
                {
                    autoSpectrum[i] = 0;
                    autoSpectrum1[i] = 0;
                    autoSpectrum2[i] = 0;
                    crossSpectrum[i].re = 0;
                    crossSpectrum[i].im = 0;
                }

                for (int i = 0; i < autocorrelation.Length; i++)
                {
                    autocorrelation[i] = 0;
                    autocorrelationII[i] = 0;
                }
                count = 0;
                pCount.data = count;
            }

            public void Allocate(int M, DataObjectElement[] outputData)
            {
                int N = 1 << M;
                autoSpectrumLength = (int)(N / 2.56) +1;

                factor = Math.Sqrt(2) / N;

                temp = new Complex[N];
                temp1 = new Complex[N];
                temp2 = new Complex[N];
                hanning = new double[N];

                for (int i = 0; i < N; i++)
                    hanning[i] = (1 - Math.Cos(2 * Math.PI / N * i));

                timeSignal = new double[N];
                instSpectrum = new Complex[N];
                instSpectrum1 = new Complex[N];
                instSpectrum2 = new Complex[N];
                autoSpectrum = new double[autoSpectrumLength];
                autoSpectrum1 = new double[autoSpectrumLength];
                autoSpectrum2 = new double[autoSpectrumLength];
                crossSpectrum = new Complex[autoSpectrumLength];
                frf = new Complex[autoSpectrumLength];
                autocorrelation = new double[N];
                autocorrelationII = new double[N];
                outputData[(int)FftSignal.Timesignal].data = timeSignal;
                outputData[(int)FftSignal.InstSpectrum].data = instSpectrum;
                outputData[(int)FftSignal.AutoSpectrum].data = autoSpectrum;
                outputData[(int)FftSignal.Autocorrelation].data = autocorrelation;
                outputData[(int)FftSignal.AutocorrelationII].data = autocorrelationII;
                outputData[(int)FftSignal.Frf].data = frf;
                outputData[(int)FftSignal.AutoSpectrum1].data = autoSpectrum1;
                outputData[(int)FftSignal.AutoSpectrum2].data = autoSpectrum2;
                pCount = outputData[(int)FftSignal.Count];

                fft = new FFT();
                fft.Free();
                fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            }
        }
    }
}