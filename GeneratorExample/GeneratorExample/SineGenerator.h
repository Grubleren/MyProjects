#ifndef SINEGENERATOR_H_
#define SINEGENERATOR_H_

#include "RtgAbstraction.h"

typedef struct SineGenerator
{
	// Interface begin
	void(*GenerateNextBuffer)(struct SineGenerator*);
	void(*UpdateSettings)(struct SineGenerator*);
	void(*Init)(struct SineGenerator*);
	struct RtgAbstraction* base;
	// Interface end

    f64_t step;
	f32_t phase;

}*pSineGenerator;

void NewSineGenerator(pSineGenerator);

#endif // SINEGENERATOR_H_
