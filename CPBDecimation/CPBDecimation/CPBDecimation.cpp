#include "CPBDecimation.h"
#include "stdlib.h"

static pStructure structure;

DLLEXPORT void DLLCALL Init(pStructure structur)
{
	int i, j, k;

	structure = (pStructure)malloc(sizeof(struct Structure));
	structure->nStages = structur->nStages;
	structure->nFilters = structur->nFilters;
	structure->decim = (int*)malloc(structur->nStages * 4);
	for (i = 0; i < structur->nStages; i++)
		structure->decim[i] = structur->decim[i];
	structure->filters = (pFilters)malloc(structur->nFilters * sizeof(struct Filters));
	for (i = 0; i < structur->nFilters; i++)
	{
		structure->filters[i].stages = (pStage)malloc(structur->nStages * sizeof(struct Stage));
		for (j = 0; j < structur->nStages; j++)
		{
			structure->filters[i].stages[j].delayLine = (int*)malloc(3 * 4);
			for (k = 0; k < 3; k++)
			{
				structure->filters[i].stages[j].delayLine[k] = 0;
			}
			structure->filters[i].stages[j].coeffs = (int*)malloc(7 * 4);
			for (k = 0; k < 7; k++)
			{
				structure->filters[i].stages[j].coeffs[k] = structur->filters[i].stages[j].coeffs[k];
			}
		}
	}
}

DLLEXPORT void DLLCALL Filter(int length, int* input, int** output)
{
	int i, j, k;
	int N = length;
	int* data[6];
	data[0] = input;
	data[1] = output[0];
	data[2] = output[0];
	data[3] = output[2];
	data[4] = input;
	data[5] = output[4];

	int index = 0; 
	int offset = 0;
	for (i = 0; i < structure->nStages; i++)
	{

		for (j = 0; j < structure->nFilters; j++)
		{
			int w_1 = structure->filters[j].stages[i].delayLine[0];
			int w_2 = structure->filters[j].stages[i].delayLine[1];
			int w_3 = structure->filters[j].stages[i].delayLine[2];
			int a1 = structure->filters[j].stages[i].coeffs[0];
			int a2 = structure->filters[j].stages[i].coeffs[1];
			int a3 = structure->filters[j].stages[i].coeffs[2];
			int b0 = structure->filters[j].stages[i].coeffs[3];
			int b1 = structure->filters[j].stages[i].coeffs[4];
			int b2 = structure->filters[j].stages[i].coeffs[5];
			int b3 = structure->filters[j].stages[i].coeffs[6];
			index = offset;

			int w;
			for (k = 0; k < N; k += structure->decim[i])
			{
				w = data[j][k] - (((long long)a1 * w_1) >> 32) - (((long long)a2 * w_2) >> 32) - (((long long)a3 * w_3) >> 32);
				w <<= 2;
				output[j][index] = (((long long)b0 * w) >> 32) + (((long long)b1 * w_1) >> 32) + (((long long)b2 * w_2) >> 32) + (((long long)b3 * w_3) >> 32);
				index++;

				w_2 = w_1;
				w_1 = w;
			}
			structure->filters[j].stages[i].delayLine[0] = w_1;
			structure->filters[j].stages[i].delayLine[1] = w_2;
			structure->filters[j].stages[i].delayLine[2] = w_3;

		}
		N = index - offset;
		offset = index;
		if (i == 0)
		{
			data[0] = output[0];
			data[4] = output[0];

		}
	}
}


