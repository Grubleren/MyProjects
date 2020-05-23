#ifndef __COMPLEX__
#define __COMPLEX__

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