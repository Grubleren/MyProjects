#include "stdafx.h"
#include "rtgc.h"

static void Initialize(pGenerator this)
{
	this->blockCounter = 0;
}

static void InitializeTables(pGenerator this, double f0, double f1, double T)
{
	pGenerator implementor = this->implementor;
	implementor->InitializeTables(implementor, f0, f1, T);
}

static void GenerateNextBuffer(pGenerator this)
{
	pGenerator implementor = this->implementor;
	implementor->GenerateNextBuffer(implementor);
}

static void Attach(pGenerator this, pGenerator implementor)
{
	this->implementor = implementor;
	implementor->base = this;
}

void InitializeGenerator(pGenerator this)
{
	this->Initialize = &Initialize;
	this->InitializeTables = &InitializeTables;
	this->GenerateNextBuffer = &GenerateNextBuffer;

	this->Attach = &Attach;
}