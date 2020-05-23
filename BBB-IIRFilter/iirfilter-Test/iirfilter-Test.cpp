// iirfilter-Test.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "stdlib.h"
#include "math.h"
#include "jni_jh.h"

jlong mul32_64_64(jint a, _int64 w)
{
	juint wl = (juint)(w & 0xffffffff);
	jint wh = (jint)(w >> 32);

	jint ml = ((_int64)a * wl) >> 32;
	jlong mh = (_int64)a * wh;
	
	return ml + mh;
}

void iir(jint* biQuads, jlong* delayLines, jint length, jint* inputPointer, jint* outputPointer)
{

	jint* dataPointer = inputPointer;

	for (jint j = 0; j < 3; j++){
		jint k = 5 * j;
		jint l = 4 * j;

		jint* bq = biQuads + k;
		jint a1 = *bq;
		jint a2 = *(bq + 1);
		jint b0 = *(bq + 2);
		jint b1 = *(bq + 3);
		jint b2 = *(bq + 4);

		jlong  w_1 = *(delayLines + l);
		jlong w_2 = *(delayLines + l + 1);
		jlong x_1 = *(delayLines + l + 2);
		jlong x_2 = *(delayLines + l + 3);
		jlong w;
		jint sh = 32;
		for (jint i = 0; i < length; i++){
			w = dataPointer[i] - mul32_64_64(a1, w_1) - mul32_64_64(a2, w_2);
			w <<= 2;
			jint z = (jint)(mul32_64_64(b0, w) + mul32_64_64(b1, w_1) + mul32_64_64(b2, w_2));
			outputPointer[i] = z;
			w_2 = w_1;
			w_1 = w;
		}

		*(delayLines + l) = w_1;
		*(delayLines + l + 1) = w_2;
		*(delayLines + l + 2) = x_1;
		*(delayLines + l + 3) = x_2;
		dataPointer = outputPointer;
	}

}
jint _tmain(jint argc, _TCHAR* argv[])
{
	jlong x = -1;
	x &= 0xffffffff00000000;
	x |= ((jlong)1 << 31)&0xffffffff;
	jint a = (jint)(1.9 *(1 << 30));
	jdouble	z = (jdouble)x * (jdouble)a / (jdouble)((jlong)1<<32);
	jlong z1 = (jlong)a * (jint)(x >> 32) + (((jlong)(a)* (juint)(x & 0xffffffff)) >> 32);

	jdouble* biQuadsD = (jdouble*)malloc(3 * 5 * 8);
	jint* biQuads = (jint*)malloc(3 * 5 * 4);
	jlong* delayLines = (jlong*)malloc(3 * 2 * 8 * 2);
	jint length = 9600;
	jint* inputPointer = (jint*)malloc(length * 4);
	jint* outputPointer = (jint*)malloc(length * 4);

	biQuadsD[0] = -0.9973 * 2;
	biQuadsD[1] =  0.99460729;
	biQuadsD[2] = 1;
	biQuadsD[3] = -2;
	biQuadsD[4] = 1;

	biQuadsD[5] = -0.33 * 2;
	biQuadsD[6] = 0.1089;
	biQuadsD[7] = 0.157130322;
	biQuadsD[8] = 0.474533711;
	biQuadsD[9] = -0.182625174;

	biQuadsD[10] = 0;
	biQuadsD[11] = 0;
	biQuadsD[12] = 0.891798115;
	biQuadsD[13] = 0.134875351;
	biQuadsD[14] = -0.02647733;

	
	jint noBits = 30;
	for (jint i = 0; i < 3 * 5; i++){

		biQuads[i] = (jint)(biQuadsD[i] * (1 << noBits));
	}


	for (jint i = 0; i < 12; i++)
		delayLines[i] = 0;

	//delayLines[0] = 137174;
	//delayLines[1] = 137174;

	for (jint j = 0; j < 1000; j++)
	{

		for (jint i = 0; i < length; i++)
			inputPointer[i] = (jlong)1<<10;// (jint)((1 << 10)*sin(2 * 3.1415926536 / 48000 * i * 1000));
		
		iir(biQuads, delayLines, length, inputPointer, outputPointer);
	}

	free(biQuads);
	free(delayLines);
	return 0;
}

