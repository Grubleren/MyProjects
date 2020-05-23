
#include "stdafx.h"
#include "math.h"

#include "Scaling.h"


SCALING_API bool CopyAndScaleWaveTo16Bit(char * bufferIn, char * bufferOut, int bufferOutLength, short bytesPerSample, short scaleFactor)
{
	if (bytesPerSample == 2)
	{
		short ditherScale = (short)floor(2.5 * scaleFactor + 0.5);

		short* bufIn = (short*)bufferIn;
		short* bufOut = (short*)bufferOut;
		int temp;

		for (int i = 0; i < bufferOutLength; i++)
		{
			temp = bufIn[i] * scaleFactor;
			int dither = (int)((short)RandomShort());
			dither *= ditherScale;
			dither >>= 16;
			temp += dither;
			if (temp > 0x00007fff) 
				bufOut[i] = 0x7fff;
			else if (temp < (int)0xffff8000)
				bufOut[i] = (short)0x8000;
			else
				bufOut[i] = (short)temp;
		}
		return true;
	}
	else if (bytesPerSample == 3)
	{
		short* bufOut = (short*)bufferOut;
		__int64 temp;
		char * tempBuf = new char[4];

		int indexIn = 0;
		for (int i = 0; i < bufferOutLength; i++)
		{
			tempBuf[0] = 0;
			tempBuf[1] = bufferIn[indexIn];
			tempBuf[2] = bufferIn[indexIn + 1];
			tempBuf[3] = bufferIn[indexIn + 2];

			temp = (__int64)*(int*)tempBuf * scaleFactor;
			if (temp > 0x000000007fffffff) 
				bufOut[i] = 0x7fff;
			else if (temp < (__int64)0xffffffff80000000)
				bufOut[i] = (short)0x8000;
			else
				bufOut[i] = *((short*)&temp + 1);
			indexIn += bytesPerSample;
		}

		delete tempBuf;

		return true;
	}
	else if (bytesPerSample == 4)
	{
		int* bufIn = (int*)bufferIn;
		short* bufOut = (short*)bufferOut;
		__int64 temp;

		for (int i = 0; i < bufferOutLength; i++)
		{
			temp = (__int64)bufIn[i] * scaleFactor;
			if (temp > 0x000000007fffffff) 
				bufOut[i] = 0x7fff;
			else if (temp < (__int64)0xffffffff80000000)
				bufOut[i] = (short)0x8000;
			else
				bufOut[i] = *((short*)&temp + 1);
		}
		return true;
	}
	else
		return false;
}

SCALING_API bool CopyWaveTo16Bit(char * bufferIn, char * bufferOut, int bufferOutLength, short bytesPerSample)
{
	int indexIn;
	int indexOut;

	if (bytesPerSample == 2)
	{
		indexIn = 0;
		indexOut = 0;
		for (int i = 0; i < bufferOutLength; i++)
		{
			*(short*)&bufferOut[indexOut] = *(short*)&bufferIn[indexIn];
			indexIn += bytesPerSample;
			indexOut += 2;
		}
		return true;
	}
	else if (bytesPerSample == 3)
	{
		indexIn = 1;
		indexOut = 0;
		for (int i = 0; i < bufferOutLength; i++)
		{
			*(short*)&bufferOut[indexOut] = *(short*)&bufferIn[indexIn];
			indexIn += bytesPerSample;
			indexOut += 2;
		}
		return true;
	}
	else if (bytesPerSample == 4)
	{
		indexIn = 2;
		indexOut = 0;
		for (int i = 0; i < bufferOutLength; i++)
		{
			*(short*)&bufferOut[indexOut] = *(short*)&bufferIn[indexIn];
			indexIn += bytesPerSample;
			indexOut += 2;
		}
		return true;
	}
	else
		return false;
}

SCALING_API bool Scaling(char * buffer, int bufferLength, short bytesPerSample, short scaleFactor)
{
	int index = 0;
	int length = bufferLength / bytesPerSample;

	if (bytesPerSample == 2)
	{
		for (int i = 0; i < length; i++)
		{
			short* temp = (short*)&buffer[index];
			*temp = *temp * scaleFactor;
			index += bytesPerSample;
		}
		return true;
	}
	else if (bytesPerSample == 3)
	{
		return false;
	}
	else if (bytesPerSample == 4)
	{
		for (int i = 0; i < length; i++)
		{
			int* temp = (int*)&buffer[index];
			*temp = *temp * scaleFactor;
			index += bytesPerSample;
		}
		return true;
	}
	else
		return false;
}


SCALING_API __int64 FindMax(char * bufferIn, int noOfSamples, short bytesPerSample )
{
	__int64 max = -1;

	if (bytesPerSample == 2)
	{
		short ditherScale = (short)floor(3.0);
		short* bufIn = (short*)bufferIn;
		int temp;

		for (int i = 0; i < noOfSamples; i++)
		{
			temp =  bufIn[i] ;
			//int dither = (int)((short)RandomShort());
			//dither *= ditherScale;
			//dither >>= 16;
			//temp += dither;
			__int64 temp64 = (__int64)temp;
			max = temp64 > max ? temp64 : max;
		}
		return max;
	}
	else if (bytesPerSample == 3)
	{
		__int64 temp;
		char * tempBuf = new char[4];

		int indexIn = 0;
		for (int i = 0; i < noOfSamples; i++)
		{
			tempBuf[0] = 0;
			tempBuf[1] = bufferIn[indexIn];
			tempBuf[2] = bufferIn[indexIn + 1];
			tempBuf[3] = bufferIn[indexIn + 2];

			temp = (__int64)*(int*)tempBuf;
			max = temp > max ? temp : max;
			indexIn += bytesPerSample;
		}


		return max;
	}
	else if (bytesPerSample == 4)
	{
		int* bufIn = (int*)bufferIn;
		__int64 temp;

		for (int i = 0; i < noOfSamples; i++)
		{
			temp = (__int64)bufIn[i];
			max = temp > max ? temp : max;

		}
		return max;
	}
	else
		return max;
}


inline short RandomShort()
{
	static unsigned short rand;

	rand = mulConst * rand + addConst;
	return rand;
}