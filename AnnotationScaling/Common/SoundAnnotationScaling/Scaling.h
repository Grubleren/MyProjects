
#define SCALING_API __declspec(dllexport)

extern "C"
{
	SCALING_API bool CopyAndScaleWaveTo16Bit(char * bufferIn, char * bufferOut, int bufferOutLength, short bytesPerSample, short scaleFactor);
	SCALING_API bool CopyWaveTo16Bit(char * bufferIn, char * bufferOut, int bufferOutLength, short bytesPerSample);
	SCALING_API bool Scaling(char * buffer, int bufferLength, short bytesPerSample, short scaleFactor);
	SCALING_API __int64 FindMax(char * bufferIn, int noOfSamples , short bytesPerSample);
}

inline short RandomShort();
const unsigned short mulConst = 12407;
const unsigned short addConst = 523;