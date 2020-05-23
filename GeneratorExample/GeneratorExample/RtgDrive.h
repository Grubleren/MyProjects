#ifndef RTGDRIVE_H_
#define RTGDRIVE_H_

#include "RtgAbstraction.h"
#include "SineGenerator.h"
#include "LSweepGenerator.h"

pGenerator GetGenerator();
pSineGenerator GetSineGenerator();
pLSweepGenerator GetLSweepGenerator();

void RtgDrive();

#endif // RTGDRIVE_H_
