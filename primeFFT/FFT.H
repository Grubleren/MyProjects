#ifndef __FFT__
#define __FFT__

typedef float real;

typedef struct{ real re,im; } complex;

void radix2FFT( int N, complex X[] );

#endif