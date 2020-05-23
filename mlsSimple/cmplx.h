#ifndef COMPLEX_H
#define COMPLEX_H

class complex
{

public:
	double real, imag;
	complex operator+(complex ob);
	complex operator-(complex ob);
	complex operator*(complex ob);
	complex operator/(complex ob);
    complex operator-();

};

#endif