#if !defined SINE_GENERTOR_H_
#define SINE_GENERTOR_H_
#include "rtgc.h"

#define SINE_TABLE_SIZE 0x00010000

typedef struct SineGenertor
{
	// Interface begin
	void (*Initialize)(struct SineGenertor*);
	void (*InitializeTables)(struct SineGenertor*, double, double, double);
	void (*GenerateNextBuffer)(struct SineGenertor*);
	struct Generator* base;
	// Interface end

	int blockStart;
    double frequency;
	short sinTable[SINE_TABLE_SIZE];
	int tableSize;
}*pSineGenerator;

void InitializeSineGenerator(pSineGenerator);

#endif