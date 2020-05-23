#include "iirfilter.h"
#include <stdlib.h>

DLLEXPORT jint* DLLCALL BiQuads(jint length, jint* biQuads){

	jint size = length * 4;
	jint* state = (jint*)malloc(size);

	for (jint i = 0; i < length; i++){
		state[i] = biQuads[i];
	}

	return state;
}

DLLEXPORT void DLLCALL Filter(jint length, jint* input, jint* output, jint* state){

	jint* data = input;

	jint noBiQuads = state[0];
	jint* biQuads = state + 1;
	jint* delayLines = biQuads + 5 * noBiQuads;

	jint w_1 = 0;
	jint w_2 = 0;

	for (jint j = 0; j < noBiQuads; j++){
		jint k = 5 * j;
		jint l = 2 * j;

		jint* bq = biQuads + k;
		jint a1 = *bq;
		jint a2 = *(bq + 1);
		jint b0 = *(bq + 2);
		jint b1 = *(bq + 3);
		jint b2 = *(bq + 4);

		jint w_1 = *(delayLines + l);
		jint w_2 = *(delayLines + l + 1);

		int w;
		for (int i = 0; i < length; i++){
			w = data[i] - (((jlong)a1 * w_1) >> 32) - (((jlong)a2 * w_2) >> 32);
			w <<= 2;
			output[i] = (((jlong)b0 * w) >> 32) + (((jlong)b1 * w_1) >> 32) + (((jlong)b2 * w_2) >> 32);

			w_2 = w_1;
			w_1 = w;
		}

		*(delayLines + l) = w_1;
		*(delayLines + l + 1) = w_2;
		data = output;
	}
}
