// testmul.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "stdio.h"


int _tmain(int argc, _TCHAR* argv[])
{
	const int len = 88200;

	FILE* fp;
	short* bufIn = new short[len];
	short* bufOut = new short[len];

	fp = fopen("C:/wavIn.snd","rb");
	fread(bufIn, 2, len, fp);
	fclose(fp);

	int temp;

	for (int i = 0; i < len; i++)
	{
		temp = bufIn[i] * 2;
		if (temp > 0x00007fff) 
			bufOut[i] = 0x00007fff;
		else if (temp < 0xffff8000)
			bufOut[i] = 0xffff8000;
		else
		bufOut[i] = (short)temp;
	}

	fp = fopen("C:/wavOut.snd","wb");
	fwrite(bufOut, 2, len, fp);
	fclose(fp);

	return 0;
}

