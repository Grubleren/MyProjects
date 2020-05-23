#include <math.h>
#include "raderDFT.h"
#include "util.h"
#include "fft.h"
  
#define MAXPRIME  20


/*****************************************************************************/
void permuteSamples( int      prime,
                     int      pRoot,
                     complex  X[],
                     int      ix,
                     complex  Y[] )
{
  register int  j,i,k;
  
  for (j=1,i=(prime-2); i>=0; i--)
      {
	j = (j*pRoot) % prime;
	k = j*ix;
	Y[i] = X[k];
      }
}


/*****************************************************************************/
void permuteFourierKoeff( int      prime,
                          int      pRoot,
                          complex  X[],
                          complex  Y[], 
                          int      iy )
{
  register int  j,i,k;
  
  for (j=0,i=0; i<(prime-1); i++)
      {
	if (j==0) j = 1; else j = (j*pRoot) % prime;
	k = j*iy;
	Y[k] = X[i];
      }
}


/*****************************************************************************/
void twiddle( int      prime,
              int      pRoot,
 	      complex  X[] )
{
  register int  j,i;
  float         w,x;

  w = 2*M_PI/prime;
  
  for (j=0,i=0; i<(prime-1); i++)
      {
	if (j==0) j = 1; else j = (j*pRoot) % prime;
	x = j*w;
	X[i].re = cos( x );
	X[i].im = - sin( x );
      }
}


/*****************************************************************************/
void sumCvCs( int      N,
 	      complex  X[],
	      complex  *x )
{
  register complex  *p;
  float             xr,xi;

  xr = 0;  xi = 0;

  for (p=X; p<&X[N]; p++) { xr += p->re; xi += p->im; }

  x->re = xr;  x->im = xi;
}


/*****************************************************************************/
void mulCvCv( int      N,
 	      complex  X[],
	      complex  Y[] )
{
  register complex  *xp,*yp;
  register float    x;

   for (yp=Y,xp=X; xp<&X[N]; xp++,yp++)
       {
	  x      = xp->re * yp->re - xp->im * yp->im;
	  yp->im = xp->re * yp->im + xp->im * yp->re;
	  yp->re = x;
       }
}

/*****************************************************************************/
void addCsCv( int      N,
	      complex  x,
 	      complex  X[] )
{
  register complex  *p;
  float             xr,xi;

  xr = x.re;  xi = x.im;

  for (p=X; p<&X[N]; p++) { p->re += xr; p->im += xi; }
}


/*****************************************************************************/
void radersDFT2( int      M,
 	         int      N,
	         int      pRoot,
	         int      twiddleInit,
	         complex  buffer[],
	         complex  X[] )
{
  register int  i,j;
  complex       *Y,*Z,*p,x0;
  float         iM;
  int           K = N-1;

  x0 = X[0];
  iM = 1.0/M;

  Y = buffer;  Z = &buffer[M];

  for (p=Y; p<&Y[M-N]; p++) { p->re=0; p->im=0; }

  permuteSamples( N, pRoot, X,1, &Y[M-N+1] ); 
 
  sumCvCs( N-1, &Y[M-N+1], &X[0] );

  X[0].re += x0.re;
  X[0].im += x0.im;
  
  radix2FFT( M, Y );

  if (twiddleInit) {
    twiddle( N, pRoot, Z );
    for (j=0,i=K; i<M; i++) { Z[i] = Z[j]; j = ++j % K;  } 
    radix2FFT( M, Z );
  }

  mulCvCv( M, Z, Y );

  for (p=Y; p<&Y[M]; p++) { p->im = -p->im; }

  radix2FFT( M, Y );

  for (p=Y; p<&Y[N-1]; p++) { p->re *= iM; p->im *= -iM; }
  
  addCsCv( N-1, x0, Y );

  permuteFourierKoeff( N, pRoot, Y, X,1 );
 
}






