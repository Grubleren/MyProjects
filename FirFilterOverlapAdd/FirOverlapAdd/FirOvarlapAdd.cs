using System;
using JH.Applications;

namespace FirFilterOverlapAdd
{
    public class FirOverlapAdd
    {
        public double[] Input;
        public double[] Output;
        int M;
        int N;
        int bufferLength;
        int addBufferLength;
        Complex[] frequencyResponse;
        Complex[] dataBuffer;
        double[] addBuffer;
        IppState ippState;

        public FirOverlapAdd()
        {
        }

        public unsafe void Init(int M, int bufferLength, double[] filterCoefficients)
        {
            this.M = M;
            this.bufferLength = bufferLength;

            Output = new double[bufferLength];

            N = 1 << M;
            addBufferLength = N - bufferLength;
            addBuffer = new double[addBufferLength];

            ippState.State = IntPtr.Zero;
            IppWrapper.ippsFFTInitAlloc_C_64fc(ref ippState, M, FFTFactor.IPP_FFT_DIV_INV_BY_N, IppHintAlgorithm.ippAlgHintNone);

            frequencyResponse = new Complex[N];
            dataBuffer = new Complex[N];
 
            for (int i = 0; i < filterCoefficients.Length; i++)
                frequencyResponse[i].re = filterCoefficients[i];

            fixed (Complex* pData = frequencyResponse)
                IppWrapper.ippsFFTFwd_CToC_64fc_I(pData, ippState, null);

        }

        public unsafe void Compute()
        {
            for (int i = 0; i < N; i++)
            {
                dataBuffer[i].re = 0;
                dataBuffer[i].im = 0;
            }

            for (int i = 0; i < bufferLength; i++)
                dataBuffer[i].re = Input[i];

            fixed (Complex* pDataBuffer = dataBuffer)
                IppWrapper.ippsFFTFwd_CToC_64fc_I(pDataBuffer, ippState, null);

            for (int i = 0; i < N; i++)
            {
                double temp = (dataBuffer[i].re * frequencyResponse[i].re - dataBuffer[i].im * frequencyResponse[i].im);
                dataBuffer[i].im = (dataBuffer[i].re * frequencyResponse[i].im + dataBuffer[i].im * frequencyResponse[i].re);
                dataBuffer[i].re = temp;
            }

            fixed (Complex* pDataBuffer = dataBuffer)
                IppWrapper.ippsFFTInv_CToC_64fc_I(pDataBuffer, ippState, null);

            for (int i = 0; i < addBufferLength; i++)
                dataBuffer[i].re += addBuffer[i];

            for (int i = 0; i < bufferLength; i++)
                Output[i] = dataBuffer[i].re;

            for (int i = 0; i < addBufferLength; i++)
                addBuffer[i] = dataBuffer[N - addBufferLength + i].re;
        }
    }
}
