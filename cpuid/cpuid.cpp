#include "stdio.h"

unsigned long CpuTest()
{
	unsigned long reg;
	__asm
	{
		mov eax, 1
		cpuid
		mov reg, eax 
	}
	return reg;
}

void main()
{
	unsigned long reg;

	reg = CpuTest();

	printf("%x\n", 	CpuTest());

	if ((reg & 0xf00) == 0xf00)
		printf("Pentium 4\n");

	char c;
	scanf(&c);
}
