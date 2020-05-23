#include <math.h>
#include "fft.h"
#include "util.h"


/****************************************************************/

void bitReverse( int N, complex X[] )
{
  register int     j,i,k;
  int              Ndiv2;
  complex          C;

  j = 0;
  Ndiv2 = N / 2;
  for (i=0; i!=N-2; i++)
     {
	if (i < j) {
	  C = X[i];
	  X[i] = X[j];
	  X[j] = C;
	}
	k = Ndiv2;
        while (k <= j) { j -= k;  k >>= 1; }
	j += k;
      }
};


/****************************************************************

  Split-radix decimation in time FFT algorithm
  
****************************************************************/
void radix2FFT( int N, complex X[] )
{
  int           M, Nm1, N2, N4;
  register int  i0, i1, i2, i3, id, is, k, j;
  real          r1, r2, r3, A1, A3, cc1, ss1, cc3, ss3, s1, s2, w;                  
  
  bitReverse( N, X );
  M = (int) (log( (double) N )/log(2));
  Nm1 = N-1;
  is = 0;
  id = 4;
  do {
    i0 = is;
    while (i0 <= Nm1)
	{
          i1 = i0 + 1;
          r1 = X[i0].re;
          X[i0].re = r1 + X[i1].re;
          X[i1].re = r1 - X[i1].re;
          r1 = X[i0].im;
          X[i0].im = r1 + X[i1].im;
          X[i1].im = r1 - X[i1].im;
          i0 += id;
        }
    is = 2*id-2; id *= 4;
  }
  while (is < Nm1);
  for (k=2,N2=2; k<=M; k++)
      {
        N2 <<= 1;
        N4 = N2 >> 2;
        w  = 2*M_PI/N2;
        for (j=0; j<N4; j++)
	  {
	    if (j==0) { ss1 = ss3 = 0; cc1 = cc3 = 1; }
            else {
              A1 = j * w;
              A3 = 3 * A1;
              cc1 = cos( A1 );  cc3 = cos( A3 );
              ss1 = sin( A1 );  ss3 = sin( A3 );
	    }
            is = j;
            id = N2 << 1;
            do {
	      i0 = is;
              while (i0 <= Nm1)
		  {
		    i1 = i0 + N4;
                    i2 = i1 + N4;
                    i3 = i2 + N4;
                    if (j==0) {
		      r1 = X[i2].re;  s1 = X[i2].im;
                      r2 = X[i3].re;  s2 = X[i3].im;
		    }
		    else {
		      r1 = X[i2].re*cc1 + X[i2].im*ss1;
                      s1 = X[i2].im*cc1 - X[i2].re*ss1;
                      r2 = X[i3].re*cc3 + X[i3].im*ss3;
                      s2 = X[i3].im*cc3 - X[i3].re*ss3;
		    }
                    r3 = r1 + r2;
                    r2 = r1 - r2;
                    r1 = s1 + s2;
                    s2 = s1 - s2;
                    X[i2].re = X[i0].re - r3;  X[i0].re = X[i0].re + r3;
                    X[i3].re = X[i1].re - s2;  X[i1].re = X[i1].re + s2;
                    X[i2].im = X[i0].im - r1;  X[i0].im = X[i0].im + r1;
                    X[i3].im = X[i1].im + r2;  X[i1].im = X[i1].im - r2;
                    i0 = i0 + id;
		  }
              is = 2 * id - N2 + j;
              id *= 4;
	    }
	    while (is < Nm1);
	  }
      }
}; /*  radix2FFT  */












