
#include "SineGenerator.h"
#include "RtgAbstraction.h"

extern f32_t Sine(f32_t);

static void GenerateNextBuffer(pSineGenerator this)
{
	pGenerator base = this->base;

	s32_t n;

	for (n = 0; n < base->bufferSize; n++)
	{
		base->buffer[n] = Sine(this->phase);

		f32_t phase = (f32_t)(this->phase + this->step);
		this->phase = phase - (f32_t)(256 * (s32_t)(phase * 0.00390625f));
	}
} // GenerateNextBuffer

static void UpdateSettings(pSineGenerator this)
{
	pGenerator base = this->base;

	this->phase = 0;
	this->step = (f64_t)(base->frequency / base->samplingFrequency);
} // SetFrequency

static void Init(pSineGenerator this)
{
	UpdateSettings(this);
} // Init

void NewSineGenerator(pSineGenerator this)
{
	this->GenerateNextBuffer = &GenerateNextBuffer;
	this->UpdateSettings = &UpdateSettings;
	this->Init = &Init;
} // NewSineGenerator
