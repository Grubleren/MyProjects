#include "StdAfx.h"
#include "math.h"
#include "fft.h"

void fft(complex *X, complex *Y, int N) {
  int I, I1, J, K, L, L1, L2, M, N1, N2;
  complex T, U, W;

  M = (int)floor(log(N) / log(2) + 0.5);
  L1 = N;
  
  for (I = 0; I < N; I++)
  {
	Y[I].real = X[I].real;
	Y[I].imag = X[I].imag;
  }

  for (L = 0; L < M; L++)
  {
    L2 = L1 >> 1;
    U.real = 1;
    U.imag = 0;
    W.real = cos(pi / L2);
    W.imag = -sin(pi / L2);
    for (J = 0; J < L2; J++)
	{
      for (I = J; I < N; I = I + L1)
	  {
        I1 = I + L2;
        T = Y[I] + Y[I1];
        Y[I1] = (Y[I] - Y[I1]) * U;
        Y[I] = T;
      }
      U = U * W;
    }
	L1 = L1 >> 1;
  }

  N2 = N >> 1;
  N1 = N - 1;
  J = 0;
  for (I = 0; I < N1; I++)
  {
    if (I < J)
	{
      T = Y[J];
      Y[J] = Y[I];
      Y[I] = T;
    }
    K = N2;
	while (K <= J)
	{
      J = J - K;
      K = K >> 1;
    }
    J = J + K;
  }
}

void hanning(complex *time, int N)
{
	for (int i = 0; i < N; i++)
	{
		time[i].real *= 1 - cos(2 * pi / N * i);
		time[i].imag *= 1 - cos(2 * pi / N * i);
	}
}
