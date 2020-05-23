#ifndef _Node_
#define _Node_

class Node
{
public:
	int layer;
	int row;
	double* W;
	double* deltaW;
	int nW;
	Node** inputNodes;
	double output;
	double* derivatives;
	int nDerivatives;
	double B;
	double deltaB;
private:
	double V;
public:
	Node();
	Node(int layer, int row, int nW);
	void Process();
	void Update();

	double Sig(double x);
	double dSig(double x);
private:
	const double x0 = 2.5;
	double dx0 = 1 / (2 * x0);
};


#endif