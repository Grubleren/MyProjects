#ifndef _IPPIMPORT_
#define _IPPIMPORT_

#include "stdafx.h"
#include "ipps.h"

typedef IppStatus (WINAPI *_ippsFFTFree_C_64fc)      (IppsFFTSpec_C_64fc* pFFTSpec);
typedef IppStatus(WINAPI *_ippsFFTInitAlloc_C_64fc) (IppsFFTSpec_C_64fc** pFFTSpec, int order, int flag, IppHintAlgorithm hint);
typedef IppStatus(WINAPI *_ippsFFTFwd_CToC_64fc_I)  (Ipp64fc* pSrcDst, const IppsFFTSpec_C_64fc* pFFTSpec, Ipp8u* pBuffer);
typedef IppStatus(WINAPI *_ippsFFTInv_CToC_64fc_I)  (Ipp64fc* pSrcDst, const IppsFFTSpec_C_64fc* pFFTSpec, Ipp8u* pBuffer);

#endif  // _IPPIMPORT_
