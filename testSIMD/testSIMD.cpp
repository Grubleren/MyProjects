#include "stdio.h"
/*void xxx(float *x, float *y, float *z)
{
	float *a = x, *b = y, *c = z;

	__asm
	{
		mov eax, a       ; mov eax, x      duer ikke da den flytter x[0] ind i eax
		mov ebx, b
		mov ecx, c
		movaps xmm0, XMMWORD PTR [eax]
		divps xmm0, XMMWORD PTR [ebx]
		movaps XMMWORD PTR [ecx], xmm0
	}

	for (short i = 0; i < 4; i++)
		printf("%f\n", z[i]);
}
*/
void main()
{
	float x[4] = {1,2,3,4}, y[4] = {5,6,7,8}, z[4];
	float *a = x, *b = y, *c = z;
	//xxx(x, y, z);

	__asm
	{
		mov eax, a       ; mov eax, x      duer ikke da den flytter x[0] ind i eax
		mov ebx, b
		mov ecx, c
		movaps xmm0, XMMWORD PTR [eax]
		divps xmm0, XMMWORD PTR [ebx]
		movaps XMMWORD PTR [ecx], xmm0
	}

	for (short i = 0; i < 4; i++)
		printf("%f\n", z[i]);
}
