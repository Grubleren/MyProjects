#include "print.h"
#include "string.h"

/*
  Dette objekt indeholder forskellige udskrivningsroutiner
*/

void Print::ReportError(int ClauseNo,
			          	char *LexParse,
						char *Expect,
						char *Found) {
	
	printf("\n");
	printf("%s in clause number %d\n", LexParse, ClauseNo);
	printf("\n");
	printf("Expected:  >> %s <<\n", Expect);
	printf("Found  >> %s <<\n", Found);
	printf("\n");
}

void Print::RemQuote(char *Out, char *In) {
	unsigned int i;

	for (i = 0; i < strlen(In) - 2; i++)
		Out[i] = In[i + 1];
	Out[i] = 0;
}

void Print::PrintTree(FILE *fp, int l, int Env) {
	int Temp;
	char Temp1[80];

	if (l) {
		Temp = LookUp(l, Env, 0);
		if (SymbolTable.Name[NodeStack[Temp].Name].String[0] == '\'')
			RemQuote(Temp1, SymbolTable.Name[NodeStack[Temp].Name].String);
		else
			strcpy(Temp1, SymbolTable.Name[NodeStack[Temp].Name].String);
		fprintf(fp, "%s", Temp1);
		if ((NodeStack[Temp].Name != NodeStack[l].Name) ||
				(NodeStack[Temp].SolveLevel != NodeStack[l].SolveLevel)) {
			if (NodeStack[Temp].Tree) {
				fprintf(fp, "(");
				PrintTree(fp, NodeStack[Temp].Tree, Env);
			}
		}
		if (NodeStack[l].Tree) {
			fprintf(fp, "(");
			PrintTree(fp, NodeStack[l].Tree, Env);
		}

		if (NodeStack[l].Next) {
			fprintf(fp, ",");
			PrintTree(fp, NodeStack[l].Next, Env);
		}
		else
			fprintf(fp, ")");
	}
}

void Print::PrintList(FILE *fp, int l, int Env) {
	int Temp1;
	int Temp2;
	char Temp3[80];

	if (l) {
		Temp1 = LookUp(l, Env, 0);
		Temp2 = NodeStack[LookUp(NodeStack[NodeStack[Temp1].Tree].Next, Env, 0)].Tree;
		if (Temp2) {
			if (NodeStack[Temp1].Tree) {
				Temp2 = LookUp(NodeStack[Temp1].Tree, Env, 0);
				if (SymbolTable.Name[NodeStack[Temp2].Name].String[0] == '\'')
					RemQuote(Temp3, SymbolTable.Name[NodeStack[Temp2].Name].String);
				else
					strcpy(Temp3, SymbolTable.Name[NodeStack[Temp2].Name].String);
				fprintf(fp, "%s", Temp3);
				fprintf(fp, ".");
				PrintList(fp, NodeStack[NodeStack[Temp1].Tree].Next, Env);
			}
		}
		else {
			Temp2 = LookUp(NodeStack[Temp1].Tree, Env, 0);
			if (SymbolTable.Name[NodeStack[Temp2].Name].String[0] == '\'')
				RemQuote(Temp3, SymbolTable.Name[NodeStack[Temp2].Name].String);
			else
				strcpy(Temp3, SymbolTable.Name[NodeStack[Temp2].Name].String);
				fprintf(fp, "%s", Temp3);
		}
	}
}

void Print::PrintResult(FILE *fp, int l, int Env) {

	PrintTree(fp, l, Env);
	fprintf(fp, "%c ", 8);
}

void Print::PrintResultList(FILE *fp, int l, int Env) {

	PrintList(fp, l, Env);
}

void Print::PrintHelp(FILE *fp, int l, int Env) {
	int Temp;

	Temp = LookUp(l, Env, 0);
	fprintf(fp, "%s", SymbolTable.Name[NodeStack[Temp].Name].String);
	if ((NodeStack[Temp].Name != NodeStack[l].Name) ||
			(NodeStack[Temp].SolveLevel != NodeStack[l].SolveLevel)) {
		if (NodeStack[Temp].Tree) {
			fprintf(fp, "(");
			PrintTree(fp, NodeStack[Temp].Tree, Env);
		}
	}
	if (NodeStack[l].Tree) {
		fprintf(fp, "(");
		PrintTree(fp, NodeStack[l].Tree, Env);
	}
	fprintf(fp, "\n");
}

void Print::PrintOrgTree(FILE *fp, int l) {

	if (l) {
		fprintf(fp, "%s", SymbolTable.Name[NodeStack[l].Name].String);
		if (NodeStack[l].Tree) {
			fprintf(fp, "(");
			PrintOrgTree(fp, NodeStack[l].Tree);
		}

		if (NodeStack[l].Next) {
			fprintf(fp, ",");
			PrintOrgTree(fp, NodeStack[l].Next);
		}
		else
			fprintf(fp, ")");
	}
}

void Print::PrintOrgHelp(FILE *fp, int l) {

	fprintf(fp, "%s", SymbolTable.Name[NodeStack[l].Name].String);
	if (NodeStack[l].Tree) {
		fprintf(fp, "(");
		PrintOrgTree(fp, NodeStack[l].Tree);
	}
	fprintf(fp, "\n");
}

void Print::PrintEnv(FILE *fp, int Env) {

	if (Env) {
		fprintf(fp, "%s  %d\n", SymbolTable.Name[NodeStack[NodeStack[Env].Flow].Name].String, NodeStack[NodeStack[Env].Flow].SolveLevel);
		fprintf(fp, "%s  %d\n", SymbolTable.Name[NodeStack[NodeStack[Env].Tree].Name].String, NodeStack[NodeStack[Env].Tree].SolveLevel);
		PrintEnv(fp, NodeStack[Env].Next);
	}
}
