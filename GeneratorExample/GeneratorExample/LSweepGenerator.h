#ifndef LSWEEPGENERATOR_H_
#define LSWEEPGENERATOR_H_

#include "RtgAbstraction.h"

typedef struct LSweepGenerator
{
	// Interface begin
	void(*GenerateNextBuffer)(struct LSweepGenerator*);
	void(*UpdateSettings)(struct LSweepGenerator*);
	void(*Init)(struct LSweepGenerator*);
	struct RtgAbstraction* base;
	// Interface end

	f64_t step;
	f64_t difference;
	f32_t phase;

}*pLSweepGenerator;

void NewLSweepGenerator(pLSweepGenerator);

#endif // LSWEEPGENERATOR_H_
