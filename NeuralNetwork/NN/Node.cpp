#include "Node.h"
#include "stdlib.h"


Node::Node()
{
}

Node::Node(int layerl, int rowl, int nWl)
{
	layer = layerl;
	row = rowl;
	nW = nWl;

	inputNodes = (Node**)malloc(nW * 4);
	derivatives = new double[100];
	W = new double[nW];
	deltaW = new double[nW];
	for (int i = 0; i < nW; i++)
	{
		deltaW[i] = 0;
	}
	deltaB = 0;
	nDerivatives = 0;
}

void Node::Process()
{
	V = 0;
	for (int i = 0; i < nW; i++)
		V += inputNodes[i]->output * W[i];
	V -= B;
	output = Sig(V);

}

void Node::Update()
{
	double sumDerivatives = 0;
	for (int i = 0; i < nDerivatives; i++)
		sumDerivatives += derivatives[i];

	double dev = dSig(V) * sumDerivatives;

	for (int i = 0; i < nW; i++)
	{
		deltaW[i] += inputNodes[i]->output * dev;
	}

	if (inputNodes[0]->derivatives != nullptr)
	{
		for (int i = 0; i < nW; i++)
		{
			inputNodes[i]->derivatives[inputNodes[i]->nDerivatives++] = W[i] * dev;
		}
	}

	deltaB += dev;

	nDerivatives = 0;
}

double Node::Sig(double x)
{
	return (x > x0) ? 1 : ((x > -x0) ? dx0 * (x + x0) : 0);
}
double Node::dSig(double x)
{
	return (x > x0) ? 0 : ((x > -x0) ? dx0 : 0);
}
