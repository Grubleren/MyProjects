#ifndef _Terminal_
#define _Terminal_

#include "Node.h"


class Terminal
	{
	public:
		double* Y;
		int nY;
		Node** inputNodes;
		int nW;
	private:
		int expected;
	public:
		Terminal(int nW, int nY);
		void Process();
		void Update();
		void SetExpected(int expected);
};


#endif