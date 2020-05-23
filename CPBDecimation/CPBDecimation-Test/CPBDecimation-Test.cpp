#include "CPBDecimation.h"
#include "stdlib.h"


int main(int argc, char* argv[])
{
	int i, j;
	struct Structure structur;
	structur.nStages = 9;
	structur.nFilters = 6; 
	int decim[] = { 1, 2, 2, 2, 2, 1, 1, 1, 1 };
	structur.decim = decim;
	Filters filters[6];
	structur.filters = filters;
	for (i = 0; i < 6; i++)
	{
		Stage stages[9];
		filters[i].stages = stages;
		for (j = 0; j < 9; j++)
		{
			int coeff[] = { 1, 2, 3, 4, 5, 6, 7 };
			filters[i].stages[j].coeffs = coeff;
		}
	}
	Init(&structur);

	int input[9600];
	int* output[6];
	for (i = 0; i < 6; i++)
		output[i] = (int*)malloc(3 * 9600 * 4);

	for (i = 0; i < 10000;i++)
	Filter(9600, input, output);

	return 0;
}

