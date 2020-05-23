
#include "stdafx.h"
#include "fftasm8.h"

__declspec(dllexport) void FFTASM8(Complex* Y, Complex* W)
{
	_asm
	{
		mov eax, [Y]
		mov ebx, [W]
		movaps   xmm4,       [eax] 
		movaps   xmm1,       [eax+40h] 
		movaps   xmm3,       xmm4 
		movaps   xmm5,       [eax+10h] 
		movaps   xmm7,       [eax+20h] 
		movaps   xmm2,       [eax+60h] 
		movaps   xmm0,       [eax+50h] 
		addpd    xmm3,       xmm1 
		subpd    xmm4,       xmm1 
		movaps   xmm1,       xmm5 
		addpd    xmm1,       xmm0 
		subpd    xmm5,       xmm0 
		movaps   xmm0,       xmm2 
		subpd    xmm2,       xmm7 
		addpd    xmm0,       xmm7 
		mulpd    xmm5,       [ebx]  ;mul (sqrt(2)/2, sqrt(2)/2) 
		movaps   [eax+10h],  xmm2 
		movaps   xmm6,       [eax+70h] 
		movaps   xmm2,       [eax+30h] 
		movaps   xmm7,       xmm6 
		subpd    xmm6,       xmm2 
		addpd    xmm7,       xmm2 
		mulpd    xmm6,       [ebx]  ;mul (sqrt(2)/2, sqrt(2)/2) 
		movaps   xmm2,       xmm3 
		addpd    xmm2,       xmm0 
		subpd    xmm3,       xmm0 
		movaps   xmm0,       xmm7 
		subpd    xmm7,       xmm1 
		addpd    xmm0,       xmm1 
		movaps   xmm1,       xmm6 
		addpd    xmm1,       xmm5 
		subpd    xmm6,       xmm5 
		shufpd   xmm7,       xmm7,1 
		movaps   xmm5,       xmm2 
		addpd    xmm5,       xmm0 
		subpd    xmm2,       xmm0 
		movaps   xmm0,       xmm3 
		addpd    xmm3,       xmm7 
		subpd    xmm0,       xmm7 
		movaps   [eax+60h],  xmm3 
		movaps   [eax],      xmm5 
		movaps   xmm5,       xmm4 
		movaps   xmm3,       [eax+10h] 
		addpd    xmm5,       xmm1 
		subpd    xmm4,       xmm1 
		movaps   xmm1,       xmm3 
		addpd    xmm1,       xmm6 
		subpd    xmm6,       xmm3 
		movaps   [eax+20h],  xmm0 
		movaps   xmm0,       xmm5 
		movaps   [eax+40h],  xmm2 
		movaps   xmm2,       xmm4 
		shufpd   xmm1,       xmm1,1 
		shufpd   xmm6,       xmm6,1 
		subpd    xmm0,       xmm1 
		addpd    xmm5,       xmm1 
		subpd    xmm2,       xmm6 
		addpd    xmm4,       xmm6 
		movaps   [eax+10h],  xmm0 
		movaps   [eax+30h],  xmm2 
		movaps   [eax+50h],  xmm4 
		movaps   [eax+70h],  xmm5 
	}
}
