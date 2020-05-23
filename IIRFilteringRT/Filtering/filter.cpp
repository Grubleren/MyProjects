#include "stdafx.h"
#include "Filtering.h"
#include "filter.h"

struct ResonanceSetup
{
	float a1;
	float a2;
	float level;
};

ResonanceSetup setup[5];
float delayLine[6][2];

DLLEXPORT void DLLCALL Init(float* delayLine)
{
	delayLine = (float*)malloc(20 * 4);
}

DLLEXPORT void DLLCALL SetResonance(int resonance, float a1, float a2, float level)
{
	setup[resonance].a1 = a1;
	setup[resonance].a2 = a2;
	setup[resonance].level = level;
}

void Filtering(short* inputBuffer, short* outputBuffer, int bufferLength)
{
	float v, y, z;
	for (int i = 0; i < bufferLength; i++)
	{
		y = 0;
		for (int j = 0; j < 5; j++)
		{
			v = setup[j].level * inputBuffer[i] - setup[j].a1 * delayLine[j][0] - setup[j].a2 * delayLine[j][1];
			y += (v + 2 * delayLine[j][0] + delayLine[j][1]);
			delayLine[j][1] = delayLine[j][0];
			delayLine[j][0] = v;
		}

		z = y - delayLine[5][0];
		delayLine[5][0] = z;

		outputBuffer[i] = (short)z;
	}
}

