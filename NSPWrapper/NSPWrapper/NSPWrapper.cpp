// NSPWrapper.cpp : Defines the exported functions for the DLL application.
//

#include "stdafx.h"
#include "NSPWrapper.h"


extern "C" __declspec(dllexport) void IirInit(double* biQuads, int noBiQuads, NSPIirState** state)
{
	NSPIirType type = NSP_IirDefault;

	*state = new NSPIirState();

	nspdIirInitBq(type, biQuads, noBiQuads, *state);
}

extern "C" __declspec(dllexport) void IirFree(NSPIirState* state)
{
	nspIirFree(state);
}

extern "C" __declspec(dllexport) void Iir(NSPIirState* state, double* input, double* output, int noSamples)
{
	nspdbIir(state, input, output, noSamples);
}