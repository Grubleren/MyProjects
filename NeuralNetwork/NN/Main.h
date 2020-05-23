#ifndef _Main_
#define _Main_
#include "Node.h"
#include "Source.h"
#include "Terminal.h"
#include "Random.h"

class Main
{
private:
	Random* random;

	Source** sources;
	Node*** nodes;
	Terminal* terminal;

	int nSources = 3;
	int nLayer = 2;
	int nRow = 15;
	int nResults = 3;
public:
	Main();
	void Start();
private:
	void Test();
	void Learn();
	void LearnVector();
	void Initialize();
};

#endif