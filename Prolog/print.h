#include "global.h"

class Print : public Global {
public:
	FILE *OutputFile;

	void ReportError(int ClauseNo,
									 char *LexParse,
									 char *Expect,
									 char *Found);
	void PrintTree(FILE *fp, int l, int Env);
	void PrintList(FILE *fp, int l, int Env);
	void RemQuote(char *Out, char *In);
	void PrintResult(FILE *fp, int l, int Env);
	void PrintResultList(FILE *fp, int l, int Env);
	void PrintHelp(FILE *fp, int l, int Env);
	void PrintOrgTree(FILE *fp, int l);
	void PrintOrgHelp(FILE *fp, int l);
	void PrintEnv(FILE *fp, int Env);
};
