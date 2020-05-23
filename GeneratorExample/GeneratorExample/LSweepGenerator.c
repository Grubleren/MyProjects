
#include "LSweepGenerator.h"
#include "RtgAbstraction.h"

extern f32_t Sine(f32_t);

static void GenerateNextBuffer(pLSweepGenerator this)
{
	pGenerator base = this->base;
	s32_t n;

	for (n = 0; n < base->bufferSize; n++)
	{
		base->buffer[n] = Sine(this->phase);

		f32_t phase = (f32_t)(this->phase + this->step);
		this->phase = phase - (f32_t)(256 * (s32_t)(phase * 0.00390625f));
		this->step += this->difference;
	}

} // GenerateNextBuffer

static void UpdateSettings(pLSweepGenerator this)
{
	pGenerator base = this->base;

	f32_t sweepRate = (base->stopFrequency - base->startFrequency) / base->duration;

	this->phase = 0;
	this->step = (f64_t)(base->startFrequency + 0.5 * sweepRate);
	this->difference = sweepRate;
} // Initialize

static void Init(pLSweepGenerator this)
{
	UpdateSettings(this);
} // Init

void NewLSweepGenerator(pLSweepGenerator this)
{
	this->GenerateNextBuffer = &GenerateNextBuffer;
	this->UpdateSettings = &UpdateSettings;
	this->Init = &Init;
} // NewLSweepGenerator
