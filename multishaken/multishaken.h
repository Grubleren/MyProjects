#ifndef __COMMON__
#include "common.h"
#endif

#ifndef __COMPLEX__
#include "complex.h"
#endif

void ReadImage(int ImageNo, UINT16 *Buffer);

void CalcCros(dir Direction, int Step, int NoLines, int LineLength, UINT16 *InputtBuf, UINT16 *OutputBuf, complex *CrossSpectrum);

void CalcPhase(complex *CrossSpectrum, double *CrossPhase, int LineLength);

void GetLine(int Line, dir Direction, int LineLength, UINT16 *Buf, complex *ImageLine);
