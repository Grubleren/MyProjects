// statistics-Test.cpp : Defines the entry point for the console application.
//
#include "jni_jh.h"
#include "statistics.h"
#include "math.h"

jint _cdecl main(jint argc, char* argv[])
{
	const jint lower = 1000;
	const jint upper = 14000;
	const jint classWidth = 100;
	const jint nClasses = (upper - lower) / classWidth;

	const jint length = 1000;
	const jint distLen = nClasses + 3;

	jlong inputPointer[length];
	jint distributionPointer[distLen];
	jint lnValuesPointer[3];
	jfloat lnPercentagesPointer[4];

	lnPercentagesPointer[0] = 0.01f;
	lnPercentagesPointer[1] = 0.5f;
	lnPercentagesPointer[2] = 0.99f;


	for (jint i = 0; i < length; i++)
		inputPointer[i] = (jlong)pow(10, (jdouble)(0.1 *i) / 10);

	for (jint i = 0; i < nClasses + 3; i++)
		distributionPointer[i] = 0;

	UpdateDistribution(inputPointer, length, distributionPointer, lower, upper, classWidth, nClasses);

	CalculateLnValues(distributionPointer, lnValuesPointer, lnPercentagesPointer, lower, upper, classWidth, nClasses);

	return 0;
}

