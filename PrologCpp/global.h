#include "stdio.h"

const int NodeStackSize = 20000;
const int SymbolTableSize = 500;
const int EnvListSize = 40;
const int EnvSize = 100;
const int StackError =27;
const int SymTabError = 28;
const int EnvError = 29;
const int ParseError = 30;

struct String80 {
	char String[80];
};

struct SymbolTableType {
	int Free;
	struct String80 Name[SymbolTableSize];
	int Left[SymbolTableSize];
};

enum  IdType {Variable,	Functor, String, Unknown};

struct Node {
	enum IdType Ident;
	int Name;
	int SolveLevel;
	int LineLevel;
	int Flow;
	int Next;
	int Tree;
};

struct EnvNodeType {
	int Flow;
	int Tree;
};

struct EnvTableType {
	int Free;
	struct EnvNodeType List[EnvListSize];
};

class Global {
	int Head(int l, int SolveLevel, int LineLevel);
	int LastNext(int l);
	int ConsTree(int l1, int l2, int l3);
	int InList(int Name, int List);
	void AddList(int l, int &List);
public:
	struct Node *NodeStack;
	int NodeStackFree;
	struct SymbolTableType SymbolTable;
	struct EnvTableType EnvTable[EnvSize];

	int InsertSymbolTable(char *Name);
	int Deliver();
	void Collect(int NewFree);
	int LookUp(int x, int Env, int last);
	int Bind(int x, int y);
	int LinkNext(int l1, int l2);
	int CopyGoal(int l, int SolveLevel, int LineLevel);
	int CopyHead(int Clause, int SolveLevel, int LineLevel);
	void LeftAssign(int l);
	bool CharInString(char *s, char ch);
	void StrCpyCh(char *s, char ch);
	int LookupEnv(int g);
	void InsertEnv(int x, int y);
	void RemoveEnv(int Env, int NewEnv);
	Global() {
		NodeStack = new Node [NodeStackSize];
	};
};


