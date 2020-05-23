#if !defined GENERATOR_H_
#define GENERATOR_H_

typedef struct Generator
{
	// Interface begin
	void (*Initialize)(struct Generator*);
	void (*InitializeTables)(struct Generator*, double, double, double);
	void (*GenerateNextBuffer)(struct Generator*);
	struct Generator* base;
	// Interface end

	void (*Attach)(struct Generator*, struct Generator*);

	struct Generator* implementor;
	int bufferSize;
	int bufferSizeLast;
	int noBlocksToPlay;
	int blockCounter;
	short* buffer;
	int samplingFrequency;
}*pGenerator;

void InitializeGenerator(pGenerator);

#endif