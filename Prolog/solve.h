#include "parse.h"

class SolveClass : public Parse {
public:
	int ProgramStart;
	bool Solution;
	int CountUni;
	int CountGoal;
	int CountRecur;

	int Unify(int g, int h, int Env, bool &Match);
	int Solve(int Goal, int Env, int SolveLevel, bool &Solution);
	SolveClass() {

		NodeStackFree = 1; 
		SymbolTable.Free = 1;
	};
};
