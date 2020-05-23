#ifndef __UTIL__
#define __UTIL__

#include "string.h"
#include "stdio.h"

#define MAX_FACTORS 25

#define M_PI 3.14159265358979

typedef struct {
  int n, q[MAX_FACTORS], p[MAX_FACTORS];
} factorType;

void primeFactorize( unsigned int, factorType* );

int primitiveRoot( int );

void primeFactorStr( factorType X, char *str );

#endif