
#include "RtgAbstraction.h"

static void SetFrequency(pGenerator this, f32_t frequency)
{
	this->frequency = frequency;

	this->implementor->UpdateSettings(this->implementor);
} // SetFrequency

static void SetStartFrequency(pGenerator this, f32_t startFrequency)
{
	this->startFrequency = startFrequency;

	this->implementor->UpdateSettings(this->implementor);
} // SetStartFrequency

static void SetStopFrequency(pGenerator this, f32_t stopFrequency)
{
	this->stopFrequency = stopFrequency;

	this->implementor->UpdateSettings(this->implementor);
} // SetStopFrequency

static void SetDuration(pGenerator this, f32_t duration)
{
	this->duration = duration;

	this->implementor->UpdateSettings(this->implementor);
} // SetDuration

static void Attach(pGenerator this, pGenerator implementor)
{
	this->implementor = implementor;
	implementor->base = this;
} // Attach

static void GenerateNextBuffer(pGenerator this)
{
	this->implementor->GenerateNextBuffer(this->implementor);
} // GenerateNextBuffer

static void Init(pGenerator this)
{
	this->samplingFrequency = 8192;
	this->frequency = 1000.0f;
	this->startFrequency = 500.0f;
	this->stopFrequency = 5500.0f;
	this->duration = 30.0f;

	this->implementor->Init(this->implementor);
} // Init

void NewGenerator(pGenerator this)
{
	this->SetFrequency = &SetFrequency;
	this->SetStartFrequency = &SetStartFrequency;
	this->SetStopFrequency = &SetStopFrequency;
	this->SetDuration = &SetDuration;

	this->Attach = &Attach;

	this->GenerateNextBuffer = &GenerateNextBuffer;
	this->UpdateSettings = NULL;
	this->Init = &Init;
} // NewGenerator
