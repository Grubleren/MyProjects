
#include "nsp.h"
#include "nspiirl.h"
#include "nspiirh.h"

extern "C" __declspec(dllexport) void IirInit(double* biQuads, int noBiQuads, NSPIirState** state);

extern "C" __declspec(dllexport) void IirFree(NSPIirState* state);

extern "C" __declspec(dllexport) void Iir(NSPIirState* state, double* input, double* output, int noSamples);
