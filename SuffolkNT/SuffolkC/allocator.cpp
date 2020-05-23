#include "allocator.h"
#include <stdlib.h>

DLLEXPORT jint* DLLCALL Allocate(jint length){

	int size = 4 * length;

	jint* dataPointer = (jint*)malloc(size);
	return dataPointer;
}

DLLEXPORT void DLLCALL Free(int size, jint* data){

	free(data);
}

DLLEXPORT void DLLCALL DeRefInt(int length, jint* dataIn, jint* dataOut){

	for (int i = 0; i < length; i++){
		dataOut[i] = dataIn[i];
	}
}

DLLEXPORT void DLLCALL DeRefLong(int length, jlong* dataIn, jlong* dataOut){

	for (int i = 0; i < length; i++){
		dataOut[i] = dataIn[i];
	}
}

DLLEXPORT void DLLCALL Copy(int length, jint* dataIn, jint* dataOut){

	for (int i = 0; i < length; i++){
		dataOut[i] = dataIn[i];
	}
}

DLLEXPORT void DLLCALL CopyBytes(int length, jbyte* dataIn, jbyte* dataOut){

	for (int i = 0; i < length; i++){
		dataOut[i] = dataIn[i];
	}
}

