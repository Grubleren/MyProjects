#include "solve.h"
#include "string.h"

/*
  Dette er hjernen i prologfortolkeren
*/

int SolveClass::Unify(int g, int h, int Env, bool &Match) {
	int x;
	int y;
	int NewEnv;

	CountUni++;
	if ((g == 0) && (h == 0)) {
		Match = true;
		return Env;
	}
	else
		if ((g == 0) || (h == 0)) {
			Match = false;
			return Env;
		}
		else {
			if (NodeStack[g].Ident == Functor)
				x = g;
			else
				x = LookupEnv(g);
			if (NodeStack[h].Ident == Functor)
				y = h;
			else
				y = LookupEnv(h);
			if ((NodeStack[x].Ident == Variable) &&
				(NodeStack[y].Ident == Variable)) {
				if (x != y) {
					NewEnv = Bind(y, x);
					InsertEnv(y, x);
					NodeStack[NewEnv].Next = Env;
					return Unify(NodeStack[g].Next, NodeStack[h].Next, NewEnv, Match);
				}
				else
					return Unify(NodeStack[g].Next, NodeStack[h].Next, Env, Match);
			}
			else
				if (NodeStack[x].Ident == Variable) {
					NewEnv = Bind(x, y);
					InsertEnv(x, y);
					NodeStack[NewEnv].Next = Env;
					return Unify(NodeStack[g].Next, NodeStack[h].Next, NewEnv, Match);
				}
				else
					if (NodeStack[y].Ident == Variable) {
						NewEnv = Bind(y, x);
						InsertEnv(y, x);
						NodeStack[NewEnv].Next = Env;
						return Unify(NodeStack[g].Next, NodeStack[h].Next, NewEnv, Match);
					}
					else {
						if (NodeStack[x].Name == NodeStack[y].Name) {
							if (NodeStack[g].Tree != 0)
								NewEnv = Unify(NodeStack[g].Tree, NodeStack[y].Tree, Env, Match);
							else
								NewEnv = Unify(NodeStack[x].Tree, NodeStack[y].Tree, Env, Match);
							if (Match)
								return Unify(NodeStack[g].Next, NodeStack[h].Next, NewEnv, Match);
							else {
								RemoveEnv(Env, NewEnv);
								return Env;
							}
						}
						else {
							Match = false;
							return Env;
						}
					}
		}
}

int SolveClass::Solve(int Goal, int Env, int SolveLevel, bool &Solution) {
	int Clause;
	int NewHead;
	int NewGoal;
	int NewEnv;
	bool Match;
	int CutLevel;
	int LineLevel;
	int GoalType;
	int DirtyHarry;
	int MarkNodeStack;

	if (SolveLevel > CountRecur)
		CountRecur = SolveLevel;

	if (Goal) {
		if (NodeStack[Goal].Ident == Functor)
			GoalType = Goal;
		else
			GoalType = LookUp(Goal, Env, 0);

		if (NodeStack[GoalType].Ident == Variable)
			Clause = ProgramStart;
		else
			Clause = SymbolTable.Left[NodeStack[GoalType].Name];
		
		LineLevel = NodeStack[Goal].LineLevel;
		CutLevel = 0;

		if (!strcmp(SymbolTable.Name[NodeStack[GoalType].Name].String, "write"))
			PrintResult(OutputFile, NodeStack[GoalType].Tree, Env);
		if (!strcmp(SymbolTable.Name[NodeStack[GoalType].Name].String, "writelst"))
			PrintResultList(OutputFile, NodeStack[GoalType].Tree, Env);
		if (!strcmp(SymbolTable.Name[NodeStack[GoalType].Name].String, "nl"))
			fprintf(OutputFile, "\n");

		while (Clause && !Solution && (CutLevel == 0)) {
			MarkNodeStack = NodeStackFree;

			NewHead = CopyHead(Clause, SolveLevel, LineLevel);

			DirtyHarry = NodeStack[Goal].Next;
			NodeStack[Goal].Next = 0;
			NewEnv = Unify(Goal, NewHead, Env, Match);
			NodeStack[Goal].Next = DirtyHarry;

			if (Match) {
				NewGoal = CopyGoal(NodeStack[NodeStack[Clause].Tree].Next, SolveLevel, LineLevel);
				CountGoal++;
				CutLevel = Solve(LinkNext(NewGoal, NodeStack[Goal].Next), NewEnv, SolveLevel + 1, Solution);
			}

			Collect(MarkNodeStack);
			RemoveEnv(Env, NewEnv);
			
			if (NodeStack[GoalType].Ident == Variable)
				Clause = NodeStack[Clause].Next;
			else
				Clause = NodeStack[Clause].Flow;
		}

		if (CutLevel == 0)
			if (!strcmp(SymbolTable.Name[NodeStack[Goal].Name].String, "!"))
				return LineLevel;
			else
				return 0;
		else
			if (CutLevel == LineLevel + 1)
				return 0;
			else
				return CutLevel;
	}
	else {
		Solution = true;
		return 0;
	}
}

