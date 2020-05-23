#include <math.h>
#include "util.h"
#include "fft.h"

#define FALSE 0
#define TRUE  1


typedef struct { float re,im; } cmplx;

void primeFactorFFT( int, cmplx[] );

void radersDFT2( int, int, int, int, complex[], complex[] );

int t4( void );
void t3(void);

main()
{
  complex     X[2000],buf[4000];
  
  int         i,g;
  
  int         N = 7;
  int         M = 2048;

  g = primitiveRoot( N );

  for (i=0; i<N; i++) { X[i].re = cos(i*1*2*M_PI/N); X[i].im = cos(i*1*2*M_PI/N); }
  
  radersDFT2( M, N, g, 1, buf, X );

  for (i=0; i<N; i++) printf("%d %e %e\n", i, X[i].re, X[i].im );

}


int t4( void )
{
  factorType  X;
  int         n,p;
  char        s[100];

  for (p=1,n=10; n<100000; n++) {

     primeFactorize( n, &X );
     primeFactorStr( X, s  );

     if ((X.n==1) && (X.q[0]==1)) p++;

     if ((n % 100)==0) printf("\n ---- %10f %s ", n/(float)p, s );
   }
  return 0;
}


void t3()
{
  cmplx     X[10000];
  int       i,N = 336;
  double    x;

  x = 1*2*M_PI/N;
  
  for (i=0; i<N; i++) { X[i].re = cos( i*x); X[i].im = cos( i*x); }

  primeFactorFFT( N, X );

  for (i=0; i<N; i++) printf("%d %e %e\n", i, X[i].re, X[i].im );
  
} 

