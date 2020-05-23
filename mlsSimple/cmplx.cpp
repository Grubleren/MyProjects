#include "cmplx.h"

complex complex::operator+(complex ob)
{
	complex temp;
	temp.real = real + ob.real;
	temp.imag = imag + ob.imag;
	return temp;
}

complex complex::operator-(complex ob)
{
	complex temp;
	temp.real = real - ob.real;
	temp.imag = imag - ob.imag;
	return temp;
}

complex complex::operator*(complex ob)
{
	complex temp;
	temp.real = real * ob.real - imag * ob.imag;
	temp.imag = real * ob.imag + imag * ob.real;
	return temp;
}

complex complex::operator/(complex ob)
{
	complex temp;
	double r;
	r = ob.real * ob.real + ob.imag * ob.imag;
	if (r < 1.0e-24) r = 1.0e-24;
	r = 1 / r;
	temp.real = (real * ob.real + imag * ob.imag) * r;
	temp.imag = (-real * ob.imag + imag * ob.real) * r;
	return temp;
}

complex complex::operator-()
{
  real = -real;
	imag = -imag;
	return *this;
}
