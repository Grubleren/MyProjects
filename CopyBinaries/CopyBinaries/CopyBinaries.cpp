// CopyBinaries.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"


int _tmain(int argc, _TCHAR* argv[])
{
	FILE* f1 = fopen("C:/users/jhee/desktop/tk.wav", "rb");
	FILE* f2 = fopen("C:/users/jhee/tk.snd", "wb");
	fseek(f1, 0L, SEEK_END);
	long long length = ftell(f1);
	fseek(f1, 0L, SEEK_SET);
	const int p = 100000;
	char buffer[p];
	int skip = 45;
	int n = (length-skip) / p;
	int r = (length - skip) - n * p;
	fread(buffer, 1, skip, f1);
	for (int i = 0; i < n; i++)
	{
		fread(buffer, 1, p, f1);
		fwrite(buffer, 1, p, f2);
	}
	fread(buffer, 1, r, f1);
	fwrite(buffer, 1, r, f2);



	fclose(f1);
	fclose(f2);
	return 0;
}

