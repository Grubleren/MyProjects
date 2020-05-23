
#include "stdafx.h"
#include "fftasm.h"

__declspec(dllexport) void FFTASM(int M, Complex* Y, Complex* W)
{
	int N;
	int l1;
	int l2;
	int phi;
	int dphi;
	int j;
	int i;

	_asm
	{

			mov ecx, dword ptr [esp + 40]	; cl = M
			mov [N], 1
			shl [N], cl						; N = 1 << M
			mov ch, 0						; ch = l
			mov [l2], 1
			mov [phi], 0
			mov edx, [N]
			shr edx, 1
			mov [dphi], edx
loop1:
			mov edx, [l2]
			shl [l2], 1
			mov [l1], edx
			mov [phi], 0
			mov [j], 0
			mov [i], 0
loop2:
loop3:
			mov eax, [l1]
			mov edx, [i]	; i
			add eax, edx	; i1
			shl eax, 4
			mov ebx, [esp + 44]
			add eax, ebx
			shl edx, 4
			add edx, ebx
			mov ebx, [phi]
			shl ebx, 4
			add ebx, [esp + 48]


				movapd xmm0, [eax]		; Y[i1]
				movapd xmm1, xmm0
				movapd xmm3, xmm0
				shufpd xmm1, xmm1, 0x0
				movupd xmm2, [ebx]		; W[phi]
				mulpd xmm1, xmm2
				shufpd xmm0, xmm0, 0x3
				shufpd xmm2, xmm2, 0x1
				mulpd xmm2, xmm0
				addsubpd xmm1, xmm2
				movapd xmm4, [edx]		; Y[i]
				movapd xmm5, xmm4
				subpd xmm4, xmm1
				movapd [eax], xmm4
				addpd xmm5, xmm1
				movapd [edx], xmm5


			mov edx, [i]
			add edx, [l2]
			mov [i], edx
			cmp edx, [N]
			jl loop3
//done3:
			mov edx, [dphi]
			add [phi], edx

			mov edx, [j]
			inc edx
			mov [j], edx
			mov [i], edx
			cmp edx, [l1]
			jl loop2
//done2:
			shr [dphi], 1
			inc ch
			cmp ch, cl
			jl loop1
//done1:
	}
}
