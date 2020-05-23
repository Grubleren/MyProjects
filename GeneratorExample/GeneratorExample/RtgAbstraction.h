#ifndef RTGABSTRACTION_H_
#define RTGABSTRACTION_H_

#define NULL 0
#define f32_t float
#define s32_t int
#define f64_t double
#define u64_t unsigned long long

typedef struct RtgAbstraction
{
	// Interface begin
	void(*GenerateNextBuffer)(struct RtgAbstraction*);
	void(*UpdateSettings)(struct RtgAbstraction*);
	void(*Init)(struct RtgAbstraction*);
	struct RtgAbstraction* base;
	// Interface end

	void (*Attach)(struct RtgAbstraction*, struct RtgAbstraction*);

	void(*SetFrequency)(struct RtgAbstraction*, f32_t);
	void(*SetStartFrequency)(struct RtgAbstraction*, f32_t);
	void(*SetStopFrequency)(struct RtgAbstraction*, f32_t);
	void(*SetDuration)(struct RtgAbstraction*, f32_t);

	struct RtgAbstraction* implementor;

	f32_t samplingFrequency;
	f32_t frequency;
	f32_t startFrequency;
	f32_t stopFrequency;
	f32_t duration;

	s32_t bufferSize;
	f32_t* buffer;

}*pGenerator;

void NewGenerator(pGenerator);

#endif // RTGABSTRACTION_H_
