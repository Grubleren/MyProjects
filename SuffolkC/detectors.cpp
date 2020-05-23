#include "detectors.h"
#include "stdlib.h"

DLLEXPORT void DLLCALL Square(jint noSquare, jint length, jint* input, jint* output){

	jint interval = length / noSquare;

	for (int i = 0; i < noSquare; i++){
		jlong dose = 0;
		for (int j = 0; j < interval; j++){
			dose += input[j + i * interval] * input[j + i * interval];
		}
		output[i] = (jint)(dose / interval);
	}
}

DLLEXPORT jint DLLCALL Peak(int length, jint* input, jint max){

	for (int i = 0; i < length; i++){
		int value = abs(input[i]);
		if (value > max)
			max = value;
	}

	return max;
}

DLLEXPORT jint DLLCALL Leq(int length, jint* input){

	jlong dose = 0;
	for (int i = 0; i < length; i++){
		dose += input[i];
	}

	return (jint)(dose / length);
}

DLLEXPORT void DLLCALL Rms(jint noOutputs, jint length, jint* input, jint* rmsOutput, jint* state, int* output){


	jint noBiQuads = state[0];
	jint* biQuads = state + 1;
	jint* delayLines = biQuads + 5 * noBiQuads;

	jint* bq = biQuads;
	jint a1 = *bq;
	jint a2 = *(bq + 1);
	jint b0 = *(bq + 2);
	jint b1 = *(bq + 3);
	jint b2 = *(bq + 4);
	jint w_1 = *(delayLines);

	for (int i = 0; i < length; i++){
		rmsOutput[i] = ((jlong)-a1 * w_1 + (jlong)b0 * input[i]) >> 30;
		w_1 = rmsOutput[i];
	}

	*(delayLines) = w_1;

	int interval = length / noOutputs;

	for (int i = 0; i < noOutputs; i++){
		output[i] = rmsOutput[(i + 1) * interval - 1];
	}
}
