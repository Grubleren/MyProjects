#include "Terminal.h"
#include "stdlib.h"

Terminal::Terminal(int nWl, int nYl)
{
	nY = nYl;
	nW = nWl;

	inputNodes = (Node**)malloc(nW * 4);
	Y = (double*)malloc(nY * 4);
}

void Terminal::Process()
{
	for (int i = 0; i < nY; i++)
	{
		Y[i] = 0;
		for (int j = 0; j < nW / 3; j++)
			Y[i] += inputNodes[j + nW / 3 * i]->output;
		Y[i] /= nW / 3;
	}
}
void Terminal::Update()
{
	for (int i = 0; i < nY; i++)
		for (int j = 0; j < nW / 3; j++)
		{
			inputNodes[j + nW / 3 * i]->derivatives[inputNodes[j + nW / 3 * i]->nDerivatives] = 2 * (Y[i] - (expected == i ? 1 : 0)) / (nW / 3);
			inputNodes[j + nW / 3 * i]->nDerivatives++;
		}
}

void Terminal::SetExpected(int expectedl)
{
	expected = expectedl;
}
