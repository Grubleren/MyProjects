#include <math.h>
#include "filtering.h"

// Overlap-Add FFT FIR filtering
void Filtering(short* inputBuffer, short* outputBuffer, int bufferLength)
{
	for (int i = 0; i < bufferLength; i++)
		outputBuffer[i] = inputBuffer[i];
}
