#include "print.h"

enum ChState {OldChState, NewChState};
enum TokenState {OldTokenState, NewTokenState};

const char EndOfFile = '\a';
const char Stop = '.';
const char Hyphen = '-';
const char Comma = ',';
const char LParenthesis = '(';
const char RParenthesis = ')';
const char Stroke = '|';
const char LBracket = '[';
const char RBracket = ']';

const char Alpha[80] = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_!$@";
const char Beta[80] = "(),.[]|\a";
const char Gamma[80] = ":";
const char Delta[80] = "-";
const char Eta[80] = "'";

class Parse : public Print {
	char OldCh;
	enum ChState ReadChState;
	char OldToken[80];
	enum TokenState GetTokenState;
	FILE *InputFile;
	int ClauseNo;
	int Var_Number;

	enum IdType Ident(char *Token);
	enum IdType Ident1(char *Token);
	int GetVarNumber();
	void InitVarNumber();
	void InitReadCh();
	void InitGetToken();
	char ReadCh();
	void UnreadCh(char ch);
	void GetAlpha(char *RetVal);
	void GetDelta(char *RetVal);
	void GetEta(char *RetVal);
	void GetToken(char *RetVal);
	void UngetToken(char *Token);
	int GetList();
	int GetParameter();
	int GetMoreParameters();
	int GetTerm();
	int GetMoreTerms();
	int MakeClause();
	int GetClause();
public:
	int MakeProgram(char *FileName);
	int MakeGoal();
};