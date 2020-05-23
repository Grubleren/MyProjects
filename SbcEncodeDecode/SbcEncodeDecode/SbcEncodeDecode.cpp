// ConsoleApplication3.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "stdlib.h"
#include "sbc.h"

#define BUF_SIZE 8192
#define STREAM_SIZE 8192

int _tmain(int argc, _TCHAR* argv[])
{
	sbc_t sbc;
	unsigned char buf[BUF_SIZE], stream[STREAM_SIZE];
	int len;
	FILE*fpIn = (FILE*)malloc(sizeof(FILE));
	FILE*fpOut = (FILE*)malloc(sizeof(FILE));

	fopen_s(&fpIn, "C:\\Users\\Jens Hee\\Documents\\MyData\\Sjostakovitj.snd", "rb");
	fseek(fpIn, 0L, SEEK_END);
	int fileLength = ftell(fpIn);
	fseek(fpIn, 0L, SEEK_SET);
	fopen_s(&fpOut, "C:\\Users\\Jens Hee\\Documents\\MyData\\Sjostakovitj.sbc", "wb");

	sbc_init(&sbc, 0L);
	sbc.frequency = SBC_FREQ_48000;
	sbc.subbands = SBC_SB_8;
	sbc.endian = SBC_LE;
	sbc.bitpool = 32;
	sbc.allocation = SBC_AM_SNR;
	sbc.blocks = SBC_BLK_8;
	sbc.mode = SBC_MODE_STEREO;

	int codesize = sbc_get_codesize(&sbc);
	int numberOfBufs = fileLength / codesize;
	int framelength;

	for (int i = 0; i < numberOfBufs; i++)
	{
		fread(buf, 1, codesize, fpIn);
		framelength = sbc_encode(&sbc, buf, codesize, stream, sizeof(stream), &len);
		fwrite(stream, 1, len, fpOut);
	}

	sbc_finish(&sbc);
	fclose(fpIn);
	fclose(fpOut);

	fopen_s(&fpIn, "C:\\Users\\Jens Hee\\Documents\\MyData\\Sjostakovitj.sbc", "rb");
	fseek(fpIn, 0L, SEEK_END);
	fileLength = ftell(fpIn);
	fseek(fpIn, 0L, SEEK_SET);
	fopen_s(&fpOut, "C:\\Users\\Jens Hee\\Documents\\MyData\\Sjostakovitj.raw", "wb");

	sbc_init(&sbc, 0L);
	fread(buf, 1, BUF_SIZE, fpIn);
	framelength = sbc_decode(&sbc, buf, BUF_SIZE, stream, sizeof(stream), &len);
	fwrite(stream, 1, len, fpOut);
	fseek(fpIn, framelength, SEEK_SET);
	numberOfBufs = fileLength / framelength;

	for (int i = 0; i < numberOfBufs - 1; i++)
	{
		fread(buf, 1, framelength, fpIn);
		framelength = sbc_decode(&sbc, buf, framelength, stream, sizeof(stream), &len);
		fwrite(stream, 1, len, fpOut);
	}

	sbc_finish(&sbc);
	fclose(fpIn);
	fclose(fpOut);
	

	return 0;
}

