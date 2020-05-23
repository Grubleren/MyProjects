#include "math.h"
#include "cnst.h"
#include "fft.h"

void fft(complex *Y, int N)
{
    int I, I1, J, K, L, L1, L2, M, N1, N2;
    complex T, U, W;
    M = (int)floor(log(N) / log(2) + 0.5);
    L1 = N;
 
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

void Rotate90(complex *X, int width) {
	int x, y;
	complex *C0, *C1, *C2, *C3, *Cx0, *Cx1, *Cx2, *Cx3;
	complex Corner;

	C0 = X;
	C1 = C0 + (width - 1) * width;
	C2 = C1 + width - 1;
	C3 = C0 + width - 1;
		for (y = 0; y < width / 2; y++) {
			Cx0 = C0;
			Cx1 = C1;
			Cx2 = C2;
			Cx3 = C3;
			for (x = 0; x < width - 1 - 2 * y; x++) {
				Corner = *Cx0;
				*Cx0 = *Cx3;
				*Cx3 = *Cx2;
				*Cx2 = *Cx1;
				*Cx1 = Corner;			
				Cx0++;
				Cx1 -= width;
				Cx2--;
				Cx3 += width;
			}
			C0 += (width + 1);
			C1 -= (width - 1);
			C2 -= (width + 1);
			C3 += (width - 1);
		}
}
void Rotate270(complex *X, int width) {
	int x, y;
	complex *C0, *C1, *C2, *C3, *Cx0, *Cx1, *Cx2, *Cx3;
	complex Corner;

	C0 = X;
	C1 = C0 + (width - 1) * width;
	C2 = C1 + width - 1;
	C3 = C0 + width - 1;
		for (y = 0; y < width / 2; y++) {
			Cx0 = C0;
			Cx1 = C1;
			Cx2 = C2;
			Cx3 = C3;
			for (x = 0; x < width - 1 - 2 * y; x++) {
				Corner = *Cx0;
				*Cx0 = *Cx1;
				*Cx1 = *Cx2;
				*Cx2 = *Cx3;
				*Cx3 = Corner;			
				Cx0++;
				Cx1 -= width;
				Cx2--;
				Cx3 += width;
			}
			C0 += (width + 1);
			C1 -= (width - 1);
			C2 -= (width + 1);
			C3 += (width - 1);
		}
}

void FFT2Dim(complex *Y, int N) {
	int i;
	complex * Te;

	Te = Y;
	for (i = 0; i < N; i++) {
		fft(Te, N);
		Te += N;
	}
	Rotate90(Y, N);
	Te = Y;
	for (i = 0; i < N; i++) {
		fft(Te, N);
		Te += N;
	}
	Rotate270(Y, N);
}