#include <math.h>
#include "util.h"
  
#define ODD( X ) ((X % 2) == 1)
#define TRUE 1

/***********************************************************

**********************************************************/
void primeFactorStr( factorType X, char *str )
{
  char tmp[20];
  int  i,j,numb;

  for (numb=1,i=0; i<X.n; i++)
    for (j=0; j<X.q[i]; j++) numb *= X.p[i];
  
  sprintf( str, "number = %d, factors :", numb );
  for (i=0; i<X.n; i++) {
     if (X.q[i]==1)
       sprintf( tmp, " %d %s", X.p[i], (i<X.n-1) ? "*" : "" );
     else sprintf( tmp, " %d^%d %s", X.p[i], X.q[i], (i<X.n-1) ? "*" : "" );
     strcat( str, tmp );
  }
} /*** primeFactorStr ***/


/***********************************************************
  Convert a positive number into its prime components
**********************************************************/
void primeFactorize( unsigned int  Number,
		     factorType    *primeFactors )
{ 
  unsigned int  k,kMax;
  void          putPrime( unsigned int, factorType* );
    
  primeFactors->n = 0;
  if (Number > 1) {
    kMax = (int) sqrt((float) Number);
    for (k=2; (k<=kMax) || (Number!=1); k++)
      {
	while (Number % k == 0) {
	  Number /= k;
	  putPrime(k, primeFactors);
        }
      }
    if (Number > 1) putPrime(Number, primeFactors);
  }
} /*** primeFactorize ***/

  
/***********************************************************
    + a convient convience function 
***********************************************************/
void putPrime( unsigned int  prime,
	       factorType    *primeFactors )
{
  int *n = &primeFactors->n;
  
  if (*n > 0) {
    if (prime != primeFactors->p[*n-1]) {
      primeFactors->p[*n] = prime;
      primeFactors->q[*n] = 1;
      (*n)++;
    }
    else primeFactors->q[*n-1]++;
  }
  else {
    *n = 1;
    primeFactors->q[0] = 1;
    primeFactors->p[0] = prime;
  }
} /*** putPrime ***/


/***********************************************************
  The function calulates: (a^b modulo m) in a feasible way,
  i.e. there is no restriction on a and b.
***********************************************************/
int moduloExp( int a, int b, int m )
{
  double x,y,z;

  x = 1; y = a; z = m;
  do {
    if (ODD(b)) x = fmod( y*x, z );
    b /= 2;
    y = fmod( y*y, z );
  }
  while (b!=0);

  return (int) x;

} /*** moduloExp  ***/


/***********************************************************
  The function finds a primitive root for a prime.

  These numbers is the p-roots from a test
  used to find the largest p-roots.
  
  --- primitive root : 5, 2
  --- primitive root : 7, 3
  --- primitive root : 23, 5
  --- primitive root : 41, 6
  --- primitive root : 71, 7
  --- primitive root : 191, 19
  --- primitive root : 409, 21
  --- primitive root : 2161, 23
  --- primitive root : 5881, 31
  --- primitive root : 36721, 37
  --- primitive root : 55441, 38
  --- primitive root : 71761, 44
  --- primitive root : 110881, 69
  
***********************************************************/
int primitiveRoot( int prime )
{
  factorType  primeFactors;
  int         n,i,totient,pRoot;
  
  totient = prime - 1;
  primeFactorize( totient, &primeFactors );
  pRoot = 1;
  do {
    for (pRoot++,i=0; i<primeFactors.n; i++)
       {
	 n = totient / primeFactors.p[i];
         if (moduloExp(pRoot, n, prime)==1) break;
       }
    if (i==primeFactors.n) return pRoot;
    }
  while (TRUE);
  
} /*** primitiveRoot ***/
  









