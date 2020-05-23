// smart.cpp : Defines the entry point for the DLL application.
//

#include "stdafx.h"
#include "math.h"

#define jint int
#define jlong long long

typedef struct Complex
{
	jint re;
	jint im;
} Complex;

#ifdef __cplusplus
extern "C" {
#endif

__declspec(dllexport) void FFT(jint, Complex*, Complex*, jint*);

#ifdef __cplusplus
}
#endif

#define CLZ(m) abs(m)

void FFT(jint M, Complex* Y, Complex* W, jint* blockExponent)
{
	jint N = 1 << M;
	jint l1;
	jint l2 = 1;

	jint phi = 0;
	jint dphi =  N >> 1;

	printf("%d   %d\n", M, phi);

	int r0;
	int r1;
	int r2;
	int r3;
	int r4;
	int r5;
	int r6;
	int r7;
	int r8;
	int r9;
	int r10;
	int r11;

	*blockExponent = 0;

	r8 = 31;
	for (jint i = 0; i < N; i++)
	{
		r1 = Y[i].re;
		r0 = r1 ^ (r1 >> 31);
		r0 = r0 - (r1 >> 31);
		r0 = r0 == 0 ? 31 : CLZ(r0);
		r8 = r0 < r8 ? r0 : r8;

		r1 = Y[i].im;
		r0 = r1 ^ (r1 >> 31);
		r0 = r0 - (r1 >> 31);
		r0 = r0 == 0 ? 31 : CLZ(r0);
		r8 = r0 < r8 ? r0 : r8;
	}

	for (jint l = 0; l < M; l++)
	{
		r0 = 0;
		r1 = 0;

		if (l == 0 || l == 1)
		{
			if (r8 == 1)
				r0 = 1;
			else if (r8 > 2)
				r1 = r8 - 2;
		}
		else
		{
			if (r8 <= 2)
				r0 = 3 - r8;
			else if (r8 > 3)
				r1 = r8 - 3;
		}

		if (r0 > 0)
		{
			*blockExponent += r0;
			for (jint i = 0; i < N; i++)
			{
				Y[i].re >>= r0;
				Y[i].im >>= r0;
			}
		}
		else if (r1 > 0)
		{
			*blockExponent -= r1;
			for (jint i = 0; i < N; i++)
			{
				Y[i].re <<= r1;
				Y[i].im <<= r1;
			}
		}

		r8 = 31;
		l2 <<= 1;
		l1 = l2 >> 1;
		phi = 0;
		for (r9 = 0; r9 < l1; r9++)
		{
			r4 = W[phi].re;
			r5 = W[phi].im;
			for (r10 = r9; r10 < N; r10 += l2)
			{
				r11 = r10 + l1;

				r0 = Y[r10].re;
				r1 = Y[r10].im;
				r2 = Y[r11].re;
				r3 = Y[r11].im;

				//T.re = (jint)(((long long)Y[i1].re * w.re - (long long)Y[i1].im * w.im) >> 30);
				r6 = (int)(((long long)r2 * r4 - (long long)r3 * r5) >> 31);
				//T.im = (jint)(((long long)Y[i1].re * w.im + (long long)Y[i1].im * w.re) >> 30);
				r7 = (int)(((long long)r2 * r5 + (long long)r3 * r4) >> 31);
				//Y[i1].re = Y[i].re - T.re;
				//Y[i1].im = Y[i].im - T.im;
				r2 = r0 - (r6);
				r3 = r1 - (r7);
				Y[r11].re = r2;
				Y[r11].im = r3;
				//Y[i].re += T.re;
				//Y[i].im += T.im;
				r0 = r0 + (r6);
				r1 = r1 + (r7);
				Y[r10].re = r0;
				Y[r10].im = r1;

				r6 = r0 ^ (r0 >> 31);
				r6 = r6 - (r0 >> 31);
				r6 = r6 == 0 ? 31 : CLZ(r6);
				r8  = r6 < r8 ? r6 : r8;

				r6 = r1 ^ (r1 >> 31);
				r6 = r6 - (r1 >> 31);
				r6 = r6 == 0 ? 31 : CLZ(r6);
				r8  = r6 < r8 ? r6 : r8;

				r6 = r2 ^ (r2 >> 31);
				r6 = r6 - (r2 >> 31);
				r6 = r6 == 0 ? 31 : CLZ(r6);
				r8  = r6 < r8 ? r6 : r8;

				r6 = r3 ^ (r3 >> 31);
				r6 = r6 - (r3 >> 31);
				r6 = r6 == 0 ? 31 : CLZ(r6);
				r8  = r6 < r8 ? r6 : r8;
			}
			phi += dphi;
		}
		dphi >>= 1;
	}
}



BOOL APIENTRY DllMain( HANDLE hModule, 
                       DWORD  ul_reason_for_call, 
                       LPVOID lpReserved
					 )
{
    return TRUE;
}

