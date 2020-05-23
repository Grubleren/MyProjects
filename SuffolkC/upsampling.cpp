#include "upsampling.h"
#include "stdlib.h"
#include "string.h"

DLLEXPORT jint* DLLCALL Init(jint coefLength, jint downFactor, jint upFactor, jint* coefficients){

	jint subFilterLength = coefLength / upFactor;
	jint delayLineLength = subFilterLength - 1;
	jint size = (4 + 2 * delayLineLength + delayLineLength + coefLength) * 4;
	jint* state = (jint*)malloc(size);

	state[0] = downFactor;
	state[1] = upFactor;
	state[2] = subFilterLength;
	state[3] = coefLength;

	jint* delayLine = state + 4 + 2 * delayLineLength;
	jint* coef = delayLine + delayLineLength;

	for (jint i = 0; i < subFilterLength; i++){
		delayLine[i] = 0;
	}

	for (jint i = 0; i < coefLength; i++){
		coef[i] = coefficients[i];
	}

	return state;
}

DLLEXPORT void DLLCALL Resample(jint length, jint* input, jint* output, jint* state){

	jint downFactor = state[0];
	jint upFactor = state[1];
	jint subFilterLength = state[2];
	jint coefLength = state[3];
	jint delayLineLength = subFilterLength - 1;

	jint* initialPointer = state + 4;
	jint* delayLine = initialPointer + 2 * delayLineLength;
	jint* coef = delayLine + delayLineLength;

	memcpy(initialPointer, delayLine, delayLineLength * 4);
	memcpy(initialPointer + delayLineLength, input, delayLineLength * 4);
	jint* dataPointer = initialPointer;

	jint N = length / downFactor;
	jint offsetDownfactor = 0;
	jint offsetUpFactor = 0;
	jint offsetSubFilter;
	bool first = true;

	for (jint n = 0; n < N; n++)
	{
		offsetSubFilter = 0;
		for (jint i = 0; i < upFactor; i++)
		{
			if (first && i + offsetDownfactor == delayLineLength)
			{
				dataPointer = input;
				offsetDownfactor = -i;
				first = false;
			}
			jlong sum = 0;
			for (jint j = 0; j < subFilterLength; j++)
			{
				sum += ((jlong)coef[offsetSubFilter + j] * dataPointer[j + i + offsetDownfactor]);
			}
			output[i + offsetUpFactor] = (jint)(sum >> 30);
			offsetSubFilter += subFilterLength;
		}
		offsetDownfactor += downFactor;
		offsetUpFactor += upFactor;
	}

	memcpy(delayLine, input + length - delayLineLength, delayLineLength * 4);

}
