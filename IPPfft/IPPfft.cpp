#include "ipps.h"
#include "memory.h"

void main()
{
	long order = 10;
	long N = 1 << order;
	long i;
	IppsFFTSpec_C_32fc *pFFTSpec = 0;
	long flag = IPP_FFT_DIV_INV_BY_N;
	IppHintAlgorithm hint = ippAlgHintNone;
	IppStatus stat;
	int size;
	unsigned char *buffer;
	Ipp32fc *pSrc = new Ipp32fc[N];
	Ipp32fc *pDst = new Ipp32fc[N];
	

	stat = ippsFFTInitAlloc_C_32fc(&pFFTSpec, order, flag, hint);
	stat = ippsFFTGetBufSize_C_32fc(pFFTSpec, &size);
	buffer = new unsigned char[size];
	
	memset(pSrc, 0, N * 4 * 2);
	pSrc[1].re = 1;

	for (i = 0; i < 10000; i++)
		stat = ippsFFTFwd_CToC_32fc(pSrc, pDst, pFFTSpec, buffer);
	
	stat = ippsFFTFree_C_32fc(pFFTSpec);
	delete []pSrc;
	delete []pDst;
	delete []buffer;

}