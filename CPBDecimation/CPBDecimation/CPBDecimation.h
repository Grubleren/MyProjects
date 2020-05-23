#ifndef _CPBDecim
#define _CPBDecim

#ifdef PLATFORM_NT
#define DLLEXPORT __declspec(dllexport)
#define DLLCALL _cdecl
#else
#endif

typedef struct Stage
{
	int* delayLine;
	int* coeffs; // 7
}*pStage;

typedef struct Filters
{
	pStage stages; // nStages
}*pFilters;

typedef struct Structure
{
	int nStages;
	int nFilters;
	int* decim;    // nStages
	pFilters filters; // 6
}* pStructure;

#ifdef __cplusplus

extern "C" {
#endif

	DLLEXPORT void DLLCALL Init(pStructure structure);

	DLLEXPORT void DLLCALL Filter(int length, int* input, int** output);

#ifdef __cplusplus
}
#endif
#endif