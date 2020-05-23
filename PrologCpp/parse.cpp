#include "parse.h"
#include "string.h"

/*
  Dette objekt indeholder parseren til prolog source koden
*/

int Parse::GetVarNumber() {
	Var_Number++;
	return Var_Number;
}

void Parse::InitVarNumber() {
	Var_Number = 0;
}

enum IdType Parse::Ident(char *Token) {
	char s[80];

	strcpy(s, "abcdefghijklmnopqrstuvwxyz0123456789'");
    if (CharInString(s, Token[0]) || ((Token[0] == '!') && (strlen(Token) == 1)))
		return Functor;
	else {
		strcpy(s, "ABCDEFGHIJKLMNOPQRSTUVWXYZ");
		if (CharInString(s, Token[0]) || ((Token[0] == '_') && (strlen(Token) == 1)))
			return Variable;
		else
			return Unknown;
	}
}

enum IdType Parse::Ident1(char *Token) {
	char s[80];

	strcpy(s, "abcdefghijklmnopqrstuvwxyz0123456789'");
    if (CharInString(s, Token[0]) || ((Token[0] == '!') && (strlen(Token) == 1)))
		return Functor;
	else {
		strcpy(s, "ABCDEFGHIJKLMNOPQRSTUVWXYZ_");
		if (CharInString(s, Token[0]))
			return Variable;
		else
			return Unknown;
	}
}

void Parse::InitReadCh() {
	ReadChState = NewChState;
}

void Parse::InitGetToken() {
	GetTokenState =NewTokenState;
}

char Parse::ReadCh() {
	unsigned char ch;
	bool Found1;
	bool Found2;

	switch (ReadChState) {
	case OldChState:
		ch = OldCh;
		break;
	case NewChState:
		Found1 = false;
		Found2 = false;
		while (!feof(InputFile) && !Found1 && !Found2) {
			ch = fgetc(InputFile);
			Found1 = ((ch >= 32) && (ch < 255));
			Found2 = ((ch == 10) && (InputFile == stdin));
		}
		if (feof(InputFile) || Found2)
			ch = EndOfFile;
		break;
	}
	ReadChState = NewChState;
	return ch;
}

void Parse::UnreadCh(char ch) {

	OldCh = ch;
	ReadChState = OldChState;
}

void Parse::GetAlpha(char *RetVal) {
	unsigned char ch;
	char Temp1[80];
	char Temp2[80];

	ch = ReadCh();
	if (CharInString((char *) Alpha, ch)) {
		StrCpyCh(Temp1, ch);
		GetAlpha(Temp2);
		strcat(Temp1, Temp2);
		strcpy(RetVal, Temp1);
	}
	else {
		UnreadCh(ch);
		strcpy(Temp1, "");
		strcpy(RetVal, Temp1);
	}
}

void Parse::GetDelta(char *RetVal) {
	unsigned char ch;
	char Temp[80];

	ch = ReadCh();
	if (CharInString((char *) Delta, ch)) {
		StrCpyCh(Temp, ch);
		strcpy(RetVal, Temp);
	}
	else {
		StrCpyCh(Temp, ch);
		ReportError(ClauseNo, "LEX-ERROR: ", "-", Temp);
		throw ParseError;
	}
}

void Parse::GetEta(char *RetVal) {
	unsigned char ch;
	char Temp1[80];
	char Temp2[80];

	ch = ReadCh();
	if (ch == EndOfFile) {
		StrCpyCh(Temp1, ch);
		ReportError(ClauseNo, "LEX-ERROR: ", "'", Temp1);
		throw ParseError;

	}
	else
		if (ch == '\'') {
			ch = ReadCh();
			if (ch == '\'') {
				StrCpyCh(Temp1, ch);
				GetEta(Temp2);
				strcat(Temp1, Temp2);
				strcpy(RetVal, Temp1);
			}
			else {
				UnreadCh(ch);
				strcpy(RetVal, "'");
			}
		}
		else {
				StrCpyCh(Temp1, ch);
				GetEta(Temp2);
				strcat(Temp1, Temp2);
				strcpy(RetVal, Temp1);
		}
}

void Parse::GetToken(char *RetVal) {
	unsigned char ch;
	char Token[80];
	char Temp[80];

	switch (GetTokenState) {
	case OldTokenState:
		strcpy(Token, OldToken);
		break;
	case NewTokenState:
		do{
			ch = ReadCh();
		} while (ch == ' ');
		if (CharInString((char *) Alpha, ch)) {
			StrCpyCh(Token, ch);
			GetAlpha(Temp);
			strcat(Token, Temp);
		}
		else
			if (CharInString((char *) Beta, ch))
				StrCpyCh(Token, ch);
			else
				if (CharInString((char *) Gamma, ch)) {
					StrCpyCh(Token, ch);
					GetDelta(Temp);
					strcat(Token, Temp);
				}
				else
					if (CharInString((char *) Eta, ch)) {
					StrCpyCh(Token, ch);
					GetEta(Temp);
					strcat(Token, Temp);
					}
						else {
							StrCpyCh(Temp, ch);
							ReportError(ClauseNo, "LEX-ERROR: ", "Legal char", Temp);
							throw ParseError;
						}
		break;
	}
	GetTokenState = NewTokenState;
	strcpy(RetVal, Token);
}

void Parse::UngetToken(char *Token) {
	strcpy(OldToken, Token);
	GetTokenState = OldTokenState;
}

int Parse::GetList() {
	char Token[80];
	int Temp;
	int Temp1;
	int Temp2;

	Temp1 = GetParameter();
	GetToken(Token);
	if (CharInString(Token, Stroke))
		Temp2 = GetParameter();
	else
		if (CharInString(Token, Comma))
			Temp2 = GetList();
		else {
			UngetToken(Token);
			Temp2 = Deliver();
			NodeStack[Temp2].Ident = Functor;
			NodeStack[Temp2].Name = InsertSymbolTable("nil");
			NodeStack[Temp2].SolveLevel = 0;
			NodeStack[Temp2].LineLevel = 1;
			NodeStack[Temp2].Next = 0;
			NodeStack[Temp2].Tree = 0;
		}
	Temp = Deliver();
	NodeStack[Temp].Ident = Functor;
	NodeStack[Temp].Name = InsertSymbolTable("cat");
	NodeStack[Temp].SolveLevel = 0;
	NodeStack[Temp].LineLevel = 1;
	NodeStack[Temp].Next = 0;
	NodeStack[Temp].Tree = Temp1;
	NodeStack[Temp1].Next = Temp2;
	return Temp;
}

int Parse::GetParameter() {
	char Token[80];
	int Temp;
	int RetVal;

	GetToken(Token);
	if (!CharInString(Token, LBracket)) {
		UngetToken(Token);
		RetVal = GetTerm();
	}
	else {
		GetToken(Token);
		if (CharInString(Token, RBracket)) {
			Temp = Deliver();
			NodeStack[Temp].Ident = Functor;
			NodeStack[Temp].Name = InsertSymbolTable("nil");
			NodeStack[Temp].SolveLevel = 0;
			NodeStack[Temp].LineLevel = 1;
			NodeStack[Temp].Next = 0;
			NodeStack[Temp].Tree = 0;
			RetVal = Temp;
		}
		else {
			UngetToken(Token);
			RetVal = GetList();
			GetToken(Token);
			if (!CharInString(Token, RBracket)) {
				ReportError(ClauseNo, "PARSE-ERROR: ", "]", Token);
				throw ParseError;
			}

		}
	}
	return RetVal;
}

int Parse::GetMoreParameters() {
	char Token[80];
	int Temp;

	Temp = GetParameter();
	GetToken(Token);
	if (!CharInString(Token, Comma)) {
		if (Ident(Token) == Functor) {
			ReportError(ClauseNo, "PARSE-ERROR: ", ", or )", Token);
			throw ParseError;
			return Temp;
		}
		else {
			UngetToken(Token);
			return Temp;
		}
	}
	else {
		NodeStack[Temp].Next = GetMoreParameters();
		return Temp;
	}
}

int Parse::GetTerm() {
	char Token[80];
	int Temp;
	
	GetToken(Token);
	if (Ident(Token) == Unknown) {
		ReportError(ClauseNo, "PARSE-ERROR: ", "variable or functor", Token);
		throw ParseError;
	}
	else {
		Temp = Deliver();
		if (!strcmp(Token, "_"))
			sprintf(Token, "_%d", GetVarNumber());
		NodeStack[Temp].Ident = Ident1(Token);
		NodeStack[Temp].Name = InsertSymbolTable(Token);
		NodeStack[Temp].SolveLevel = 0;
		NodeStack[Temp].LineLevel = 1;
		NodeStack[Temp].Next = 0;
		NodeStack[Temp].Tree = 0;
	}
	if (Ident1(Token) == Variable)
		return Temp;
	else {
		GetToken(Token);
		if (!CharInString(Token, LParenthesis)) {
			UngetToken(Token);
			return Temp;
		}
		else {
			NodeStack[Temp].Tree = GetMoreParameters();
			GetToken(Token);
			if (!CharInString(Token, RParenthesis)) {
				ReportError(ClauseNo, "PARSE-ERROR: ", ")", Token);
				throw ParseError;
				return Temp;
			}
			else
				return Temp;
		}
	}
}

int Parse::GetMoreTerms() {
	char Token[80];
	int Temp;

	Temp = GetTerm();
	GetToken(Token);
	if (!CharInString(Token, Comma)) {
		UngetToken(Token);
		return Temp;
	}
	else {
		NodeStack[Temp].Next = GetMoreTerms();
		return Temp;
	}
}

int Parse::GetClause() {
	char Token[80];
	int Temp;

	try {
	InitReadCh();
	InitGetToken();
	GetToken(Token);
	if(CharInString(Token, EndOfFile))
		return 0;
	else {
		UngetToken(Token);
		Temp = GetTerm();
		GetToken(Token);
		if (!(CharInString(Token, Stop)) && 
			!(CharInString(Token, Hyphen))) {
			ReportError(ClauseNo, "PARSE-ERROR: ", ". or :- ", Token);
			throw ParseError;
		}
		if (CharInString(Token, Stop))
			return Temp;
		else {
			NodeStack[Temp].Next = GetMoreTerms();
			GetToken(Token);
			if (!(CharInString(Token, Stop))) {
				ReportError(ClauseNo, "PARSE-ERROR: ", ", or .", Token);
				throw ParseError;
				return Temp;
			}
			else
				return Temp;
		}
	}
	}
	catch (int Error) {
		if (Error == ParseError) {
			fflush(InputFile);
			return 0;
		}
	}
}

int Parse::MakeClause() {
	int l1;
	int l2;
	char Temp[80];
	char Temp1[80];

	l2 = GetClause();
	if (l2) {
		l1 = Deliver();
		NodeStack[l1].Ident = Functor;
		sprintf(Temp, "%d", ClauseNo);
		strcpy(Temp1, "Clause");
		strcat(Temp1, Temp);
		NodeStack[l1].Name = InsertSymbolTable(Temp1);
		NodeStack[l1].SolveLevel = 0;
		NodeStack[l1].LineLevel = 1;
		NodeStack[l1].Next = 0;
		NodeStack[l1].Tree = l2;
		return l1;
	}
	else
		return 0;
}

int Parse::MakeProgram(char *FileName) {
	int l1;
	int l2;
	int RetVal;

	InputFile = fopen(FileName, "r");
	ClauseNo = 1;
	InitVarNumber();
	l2 = MakeClause();
	if (l2) {
		RetVal = l2;
		l1 = l2;
		do {
			ClauseNo++;
			InitVarNumber();
			l2 = MakeClause();
			NodeStack[l1].Next =l2;
			l1 = l2;
		} while (l2);
	}
	else
		RetVal = 0;
	fclose(InputFile);
	return RetVal;
}

int Parse::MakeGoal() {
	char Token[80];
	int Temp;

	InputFile = stdin;
	fflush(InputFile);
	ClauseNo = 1;
	InitVarNumber();
	try {
	InitReadCh();
	InitGetToken();
	GetToken(Token);
	if(CharInString(Token, EndOfFile))
		return 0;
	else {
		UngetToken(Token);
		Temp = GetTerm();
		GetToken(Token);
		if (!(CharInString(Token, Stop)) && 
			!(CharInString(Token, Comma))) {
			ReportError(ClauseNo, "PARSE-ERROR: ", ", or .", Token);
			throw ParseError;
		}
		if (CharInString(Token, Stop))
			return Temp;
		else {
			NodeStack[Temp].Next = GetMoreTerms();
			GetToken(Token);
			if (!(CharInString(Token, Stop))) {
				ReportError(ClauseNo, "PARSE-ERROR: ", ", or .", Token);
				throw ParseError;
				return Temp;
			}
			else
				return Temp;
		}
	}
	}
	catch (int Error) {
		if (Error == ParseError) {
			fflush(InputFile);
			return 0;
		}
	}
}
