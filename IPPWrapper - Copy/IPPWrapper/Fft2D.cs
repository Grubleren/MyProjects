using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JH.Applications
{
    public class FFT2D
    {
        FFT fft;
        int N;
        public void Init(int M)
        {
            N = 1 << M;
            fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
        }

        public void Free()
        {
            fft.Free();
        }

        public void FftForward(Complex[][] dataIn, Complex[][] dataOut)
        {
            for (int k = 0; k < N; k++)
                fft.FftForward(dataIn[k]);

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    dataOut[k][m] = dataIn[m][k];

                fft.FftForward(dataOut[k]);
            }
        }

        public void FftInverse(Complex[][] dataIn, Complex[][] dataOut)
        {
            for (int k = 0; k < N; k++)
                fft.FftInverse(dataIn[k]);

            for (int k = 0; k < N; k++)
            {
                for (int m = 0; m < N; m++)
                    dataOut[k][m] = dataIn[m][k];

                fft.FftInverse(dataOut[k]);
            }
        }

    }
}
