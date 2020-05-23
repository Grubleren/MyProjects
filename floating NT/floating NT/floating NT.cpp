// floating NT.cpp : Defines the entry point for the console application.
//

#include "stdafx.h"
#include "math.h"


float MyFloat(float x1, float y1)
{

			unsigned int x = *(unsigned int*)&x1;
			unsigned int y = *(unsigned int*)&y1;
			unsigned int z;

			unsigned int xm = x & ~0xff800000;
			unsigned short xmh = xm >> 16;
			unsigned short xml = (x & ~0xffff0000);

			unsigned int ym = y & ~0xff800000;
			unsigned short ymh = ym >> 16;
			unsigned short yml = (y & ~0xffff0000);

			__int64 p1 = (unsigned int)(xmh * ymh);
			__int64 p2 = (unsigned int)(xmh * yml);
			__int64 p3 = (unsigned int)(xml * ymh);
			__int64 p4 = (unsigned int)(xml * yml);
			__int64 p = (p1 << 32) + (p2 << 16) + (p3 << 16) + p4 + ((__int64)xm << 23) + ((__int64)ym << 23) + ((__int64)1 << 46);
			
			unsigned int ex = (x & 0x7f800000) + (y & 0x7f800000);

			if ((p & 0x800000000000) != 0)
			{
				// mantissa
				z = (unsigned int)(p >> 24);
				// round
				if ((p & 0x800000) != 0)
					z++;
				z &= ~0x800000;
				// Exponent
				z |= ex - 0x3f000000; 
			}
			else
			{
				// mantissa
				z = (unsigned int)(p >> 23);
				// round
				if ((p & 0x400000) != 0)
					z++;
				z &= ~0x800000;
				// Exponent
				z |= ex - 0x3f800000; 
			}

			// Sign
			z |= (x & 0x80000000) ^ (y & 0x80000000);
	
			return *(float*)&z;
	
}

int _tmain(int argc, _TCHAR* argv[])
{
			float x1 = (float)123.456789;
			float y1 = (float)9.876543;
			float z = x1 * y1;

			printf("%25.20f\n", z);
			printf("0x%08x\n", *(int*)&z);

			z = MyFloat(x1, y1);

			printf("%25.20f\n", z);
			printf("0x%08x\n", *(int*)&z);


			return 0;
}
