#include "stdio.h"

void CpuTest(unsigned long *reg)
{
	unsigned long reg1;
	__asm
	{
		mov eax, 1
		cpuid
		mov reg1, eax 
	}
	*reg = reg1;
}

void main()
{
	unsigned long reg;
	CpuTest(&reg);
	printf("%x\n", reg);
}
