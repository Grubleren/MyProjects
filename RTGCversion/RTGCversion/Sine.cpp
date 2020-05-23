#include "stdafx.h"
#include "Sine.h"
#include "math.h"

#define PI  4 * atan(1)
#define RandomDouble 0

static void Initialize(pSineGenerator this)
{
	pGenerator base = this->base;
	base->Initialize(base);

	this->blockStart = 0;
	this->tableSize = SINE_TABLE_SIZE;
}

static void InitializeTables(pSineGenerator this,  double frequency, double notUsed, double timeDuration)
{
	pGenerator base = this->base;
	int duration;
	double bufferDuration;
	double phi;
	int n;

	Initialize(this);

	base->samplingFrequency = 10000;

	duration = (int)(base->samplingFrequency * timeDuration);
	base->noBlocksToPlay = (int)ceil((double)duration / base->bufferSize);
	base->bufferSizeLast = duration % base->bufferSize;
	if (base->bufferSizeLast == 0)
		base->bufferSizeLast = base->bufferSize;

	bufferDuration = (double)this->tableSize / base->samplingFrequency;
	this->frequency = frequency * bufferDuration;

	phi = 2 * PI / this->tableSize;
	for (n = 0; n < this->tableSize; n++)
		this->sinTable[n] = (short)floor(32765 * sin(phi * n) + 2 * ((RandomDouble - 0.5) + (RandomDouble - 0.5))+0.5);
}

static void GenerateNextBuffer(pSineGenerator this)
{
	pGenerator base = this->base;
	int n;

	for (n = 0; n < base->bufferSize; n++)
	{
		int n1 = n + this->blockStart;
		unsigned long long phi = (unsigned long long)(this->frequency * n1);
		base->buffer[n] = this->sinTable[(unsigned short)phi];
	}

	this->blockStart += base->bufferSize;
	base->blockCounter++;
}

void InitializeSineGenerator(pSineGenerator this)
{
	this->Initialize = &Initialize;
	this->InitializeTables = &InitializeTables;
	this->GenerateNextBuffer = &GenerateNextBuffer;
}