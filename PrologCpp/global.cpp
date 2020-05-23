#include "global.h"
#include "string.h"

/*
   Dette objekt indeholder definition af all globale konstanter,
   typer og variable, samt forskellige hjælpefunktioner og procedurer
   der bruges i modulet parse og solve.
*/

int Global::InsertSymbolTable(char *Name) {
	bool Found;
	int i;
	int RetVal;

	if (SymbolTable.Free >= SymbolTableSize) {
		throw SymTabError;
		return 0;
	}

	Found = false;
	i = 0;
	while (!Found && (i < SymbolTable.Free - 1)) {
		i++;
		if (!strcmp(Name, SymbolTable.Name[i].String))
			Found = true;
	}
	
	if (Found)
		return i;
	else {
		strcpy(SymbolTable.Name[SymbolTable.Free].String, Name);
		SymbolTable.Left[SymbolTable.Free] = 0;
		RetVal = SymbolTable.Free;
		SymbolTable.Free++;
		return RetVal;
	}
}

int Global::Deliver() {
	int RetVal;

	if (NodeStackFree >= NodeStackSize) {
		throw StackError;
		return 0;
	}

	RetVal = NodeStackFree;
	NodeStackFree++;
	return RetVal;
}

void Global::Collect(int NewFree) {
	
	NodeStackFree = NewFree;
}

int Global::LookUp(int x, int Env, int Last) {
	int i;
	int Temp;
	bool Found1;
	bool Found2;

	i = 0;
	if (Env == Last)
		return x;
	else
	{
		Temp = Env;
		do {
			i++;
			Found1 = (NodeStack[x].Name ==
					  NodeStack[NodeStack[Temp].Flow].Name) &&
                     (NodeStack[x].SolveLevel ==
					  NodeStack[NodeStack[Temp].Flow].SolveLevel);
			Found2 = (NodeStack[x].Name ==
					  NodeStack[NodeStack[Temp].Tree].Name) &&
                     (NodeStack[x].SolveLevel ==
					  NodeStack[NodeStack[Temp].Tree].SolveLevel);
			if (!Found1)
				Temp = NodeStack[Temp].Next;
		} while((Temp != Last) && !Found1 && !Found2);

		if (!Found1)
			return x;
		else {
			if (NodeStack[NodeStack[Temp].Tree].Ident == Functor)
				return NodeStack[Temp].Tree;
			else
				return LookUp(NodeStack[Temp].Tree, Env, Temp);
		}
	}
}

int Global::Bind(int x, int y) {
	int l;

	l = Deliver();
	NodeStack[l].Name = 0;
	NodeStack[l].Flow = x;
	NodeStack[l].Tree = y;
	NodeStack[l].Next = 0;
	return l;
}

int Global::LastNext(int l) {
	while (NodeStack[l].Next)
		l = NodeStack[l].Next;
	return l;
}

int Global::LinkNext(int l1, int l2) {
	int l3;

	if (l1 == 0)
		return l2;
	else {
		l3 = LastNext(l1);
		NodeStack[l3].Next = l2;
		return l1;
	}
}

int Global::Head(int l, int SolveLevel, int LineLevel) {
	int l1;

	if (l == 0)
		return 0;
	else {
		l1 = Deliver();
		NodeStack[l1] = NodeStack[l];
		NodeStack[l1].SolveLevel = SolveLevel;
		NodeStack[l1].LineLevel = LineLevel + 1;
		NodeStack[l1].Next = 0;
		NodeStack[l1].Tree = 0;
		return l1;
	}
}

int Global::ConsTree(int l1, int l2, int l3) {
	NodeStack[l1].Next = l2;
	NodeStack[l1].Tree = l3;
	return l1;
}

int Global::CopyGoal(int l, int SolveLevel, int LineLevel) {

	if (l == 0 )
		return 0;
	else
		return ConsTree(Head(l, SolveLevel, LineLevel),
										CopyGoal(NodeStack[l].Next, SolveLevel, LineLevel),
										CopyGoal(NodeStack[l].Tree, SolveLevel, LineLevel));
}

int Global::CopyHead(int Clause, int SolveLevel, int LineLevel) {
	int NewHead;
	int StartAddr;
	int NewStartAddr;
	int MoveIncr;
	int NextAddr;
	int CopyLen;
	int i;
	int i1;

	NewHead = NodeStackFree;

	StartAddr = NodeStack[Clause].Tree;
	NewStartAddr = NodeStackFree;
	MoveIncr = NewStartAddr - StartAddr;
	NextAddr = NodeStack[NodeStack[Clause].Tree].Next;
	if (NextAddr == 0)
		NextAddr = Clause;

	CopyLen = NextAddr - StartAddr;
	NodeStackFree += CopyLen;
	if (NodeStackFree >= NodeStackSize) {
		throw StackError;
		return 0;
	}
		for (i = StartAddr; i < NextAddr; i++) {
		i1 = i + MoveIncr;
		NodeStack[i1] = NodeStack[i];
		NodeStack[i1].SolveLevel = SolveLevel;
		NodeStack[i1].LineLevel = LineLevel + 1;
		if (NodeStack[i1].Next)
			NodeStack[i1].Next += MoveIncr;
		if (NodeStack[i1].Tree)
			NodeStack[i1].Tree += MoveIncr;
	}

	NodeStack[NewHead].Next = 0;
	return NewHead;
}

int Global::InList(int Name, int List) {
	
	if (List == 0)
		return false;
	else
		if (Name == NodeStack[NodeStack[NodeStack[List].Tree].Tree].Name)
			return List;
	else
		return InList(Name, NodeStack[List].Next);
}

void Global::AddList(int l, int &List) {
	int Temp;

	Temp = Deliver();
	NodeStack[Temp].Tree = l;
	NodeStack[Temp].Next = List;
	List = Temp;
}

void Global::LeftAssign(int l) {
	int List;
	int Mark;
	int Found;

	Mark = NodeStackFree;
	List = 0;
	while (l) {
		Found = InList(NodeStack[NodeStack[l].Tree].Name, List);
		if (Found) {
			NodeStack[NodeStack[Found].Tree].Flow = l;
			NodeStack[Found].Tree =l;
		}
		else {
			SymbolTable.Left[NodeStack[NodeStack[l].Tree].Name] = l;
			AddList(l, List);
		}
		NodeStack[l].Flow = 0;
		l = NodeStack[l].Next;
	}
	Collect(Mark);
}

bool Global::CharInString(char *s, char ch) {
	unsigned int i;
	bool Found;

	i = 0;
	Found =false;
	while (!Found && (i < strlen(s))) {
		Found = (s[i] == ch);
		i++;
	}
	return Found;
}

void Global::StrCpyCh(char *s, char ch) {
	s[0] = ch;
	s[1] = 0;
}

void Global::InsertEnv(int x, int y) {
	unsigned int Index;

	Index = 123456789 * NodeStack[x].Name + NodeStack[x].SolveLevel;
	Index = (Index) % EnvSize;
	if (EnvTable[Index].Free >= EnvListSize) {
		throw EnvError;
	}
	EnvTable[Index].List[EnvTable[Index].Free].Flow = x;
	EnvTable[Index].List[EnvTable[Index].Free].Tree = y;
	EnvTable[Index].Free++;
}

void Global::RemoveEnv(int Env, int NewEnv) {
	int i;
	int j;
	unsigned int Index;

	while (!(Env == NewEnv)) {
		Index = 123456789 * NodeStack[NodeStack[NewEnv].Flow].Name + NodeStack[NodeStack[NewEnv].Flow].SolveLevel;
		Index = (Index) % EnvSize;
		i = 0;
		while ((NodeStack[NodeStack[NewEnv].Flow].Name != 
						NodeStack[EnvTable[Index].List[i].Flow].Name) ||
					 (NodeStack[NodeStack[NewEnv].Flow].SolveLevel != 
						NodeStack[EnvTable[Index].List[i].Flow].SolveLevel) )
			i++;
		for (j = i; j < EnvTable[Index].Free; j++)
			EnvTable[Index].List[j] = EnvTable[Index].List[j+1];

		EnvTable[Index].Free--;
		NewEnv = NodeStack[NewEnv].Next;
	}
}

int Global::LookupEnv(int g) {
	int i;
	unsigned int Index;
	bool Found;

	Index = 123456789 * NodeStack[g].Name + NodeStack[g].SolveLevel;
	Index = (Index) % EnvSize;
	if (EnvTable[Index].Free == 0)
		return g;
	else {
		i = 0;
		do {
			Found = ((NodeStack[EnvTable[Index].List[i].Flow].Name == 
					  NodeStack[g].Name) && 
					 (NodeStack[EnvTable[Index].List[i].Flow].SolveLevel ==
					  NodeStack[g].SolveLevel));
			i++;
		} while (!Found && (i != EnvTable[Index].Free));

		if (Found)
			return LookupEnv(EnvTable[Index].List[i-1].Tree);
		else
			return g;
	};
}
