#include <iostream>
#include <vector>
#include "Polynomial.h"

void DisplayPolynomial(const Polynomial & polynomial);
void GetPolynomial(Polynomial & polynomial);

int main(int argc, char* argv[])
{
	Polynomial polynomial;

	GetPolynomial(polynomial);


	int degree = polynomial.Degree();

	std::vector<double> real_vector;
	std::vector<double> imag_vector;

	real_vector.resize(degree);
	imag_vector.resize(degree);

	double * real_vector_ptr = &real_vector[0];
	double * imag_vector_ptr = &imag_vector[0];

	int root_count= 0;

	if (polynomial.FindRoots(real_vector_ptr,
		imag_vector_ptr,
		&root_count) == PolynomialRootFinder::SUCCESS)
	{
		int i = 0;
		FILE* fp;
		fp = fopen("c:/roots.txt", "w");

		for (i = 0; i < root_count; ++i)
		{
			fprintf(fp, "%15.8f  %15.8f\n", real_vector[i], imag_vector[i]);
			std::cout << "Root " << i << " = " << real_vector_ptr[i] << " + i " << imag_vector_ptr[i] << std::endl;
		}
		fclose(fp);
	}
	else
	{
		std::cout << "Failed to find all roots." << std::endl;
	}

	return 0;
}	

void DisplayPolynomial(const Polynomial & polynomial)
{
	int power = 0;

	for (power = polynomial.Degree(); power > 0; --power)
	{
		if (polynomial[power] != 1.0)
		{
			std::cout << polynomial[power];
		}
		if (power > 0)
		{
			std::cout << " X";
		}
		if (power > 1)
		{
			std::cout << "^" << power;
		}
		std::cout << " + ";
	}

	//------------------------------------------------------------------
	//  Display the polynomial's scalar value.
	//------------------------------------------------------------------

	std::cout << polynomial[power] << std::endl;

	return;
}

void GetPolynomial(Polynomial & polynomial)
{
	int degree = 4;
	std::vector<double> coefficient_vector;

	coefficient_vector.resize(degree + 1);

	double * coefficient_vector_ptr = &coefficient_vector[0];

	// ptr[4]*x^4 + ptr[3]*x^3 + ptr[2]*x^2 + ptr[1]*x^1 + ptr[0]

	coefficient_vector_ptr[4] = -2.3223211898395464;
	coefficient_vector_ptr[3] = 8.4770159453963654;
	coefficient_vector_ptr[2] = -11.948310411905874;
	coefficient_vector_ptr[1] = 7.20174700548002;
	coefficient_vector_ptr[0] = -1.7676966188488574;

	polynomial.SetCoefficients(coefficient_vector_ptr, degree);

	return;
}










