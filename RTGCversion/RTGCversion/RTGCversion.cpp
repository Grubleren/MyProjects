#include "stdafx.h"
#include "Sine.h"

#define BUFFER_SIZE 16384

struct Generator g_Generator;
pGenerator  generator;

struct SineGenertor g_SineGenerator;
pSineGenerator sineGenerator;


int _tmain(int argc, _TCHAR* argv[])
{
	short buffer[2][BUFFER_SIZE];

	generator = &g_Generator;
	sineGenerator = &g_SineGenerator;

	InitializeGenerator(generator);
	generator->bufferSize = BUFFER_SIZE;
	InitializeSineGenerator(sineGenerator);

	generator->Attach(generator, (pGenerator)sineGenerator);

	generator->InitializeTables(generator, 1000, 2000, 10);

	while(TRUE)
	{
		generator->buffer = buffer[0];
		generator->GenerateNextBuffer(generator);
		generator->buffer = buffer[1];
		generator->GenerateNextBuffer(generator);
	}

	return 0;
}

