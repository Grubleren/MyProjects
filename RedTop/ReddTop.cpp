#include "stdio.h"
void main()
{
	struct rgb
	{
		unsigned char r;
		unsigned char g;
		unsigned char b;
	};

	int outIndex;
	int inIndex;
	const int inWidth = 3120;
	const int inHeight = 2060;
	const int outWidth = 3000;
	const int outHeight = 2000;

	FILE *fp;
	unsigned short *buffer = new unsigned short[inWidth * inHeight];
	rgb *rgbImage = new rgb[outWidth * outHeight];

	fp = fopen("redtop.raw", "rb");
	fread(buffer, 1, inWidth * inHeight * 2, fp);
	fclose(fp);

	buffer += 30 + inWidth * 20;
	for (int i = 0 ; i < outHeight; i++)
	{
		for (int j = 0; j < outWidth; j++)
		{
			outIndex = outWidth * i + j;
			inIndex = inWidth * i + j;
			if (((i % 2) == 0) && ((j % 2) == 0))
			{
			rgbImage[outIndex].r = (unsigned char)(buffer[inIndex] & 0xff) ;
			rgbImage[outIndex].g = (unsigned char)(buffer[inIndex + 1] & 0xff) ;
			rgbImage[outIndex].b = (unsigned char)(buffer[inIndex + 1 + inWidth] & 0xff) ;
			}
			if (((i % 2) == 0) && ((j % 2) == 1))
			{
			rgbImage[outIndex].r = (unsigned char)(buffer[inIndex - 1] & 0xff) ;
			rgbImage[outIndex].g = (unsigned char)(buffer[inIndex] & 0xff) ;
			rgbImage[outIndex].b = (unsigned char)(buffer[inIndex + inWidth] & 0xff) ;
			}
			if (((i % 2) == 1) && ((j % 2) == 0))
			{
			rgbImage[outIndex].r = (unsigned char)(buffer[inIndex + inWidth] & 0xff) ;
			rgbImage[outIndex].g = (unsigned char)(buffer[inIndex] & 0xff) ;
			rgbImage[outIndex].b = (unsigned char)(buffer[inIndex - 1] & 0xff) ;
			}
			if (((i % 2) == 1) && ((j % 2) == 1))
			{
			rgbImage[outIndex].r = (unsigned char)(buffer[inIndex + 1 + inWidth] & 0xff) ;
			rgbImage[outIndex].g = (unsigned char)(buffer[inIndex + 1] & 0xff) ;
			rgbImage[outIndex].b = (unsigned char)(buffer[inIndex] & 0xff) ;
			}
		}
	}

	fp = fopen("redtoprgb.raw", "wb");
	fwrite(rgbImage, 1, outWidth * outHeight * 3, fp);
	fclose(fp);


}