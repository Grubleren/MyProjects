// dllmain.cpp : Defines the entry point for the DLL application.
#include "stdafx.h"
#include "ippImport.h"

HMODULE hIpps;
_ippsFFTFree_C_64fc fpippsFFTFree_C_64fc;
_ippsFFTInitAlloc_C_64fc fpippsFFTInitAlloc_C_64fc;
_ippsFFTFwd_CToC_64fc_I fpippsFFTFwd_CToC_64fc_I;
_ippsFFTInv_CToC_64fc_I fpippsFFTInv_CToC_64fc_I;

BOOL APIENTRY DllMain(HMODULE hModule,
	DWORD  ul_reason_for_call,
	LPVOID lpReserved
	)
{
	switch (ul_reason_for_call)
	{
	case DLL_PROCESS_ATTACH:

		hIpps = LoadLibrary(L"ipps-8.0.dll");

		fpippsFFTFree_C_64fc = (_ippsFFTFree_C_64fc)GetProcAddress(hIpps, "ippsFFTFree_C_64fc");
		fpippsFFTInitAlloc_C_64fc = (_ippsFFTInitAlloc_C_64fc)GetProcAddress(hIpps, "ippsFFTInitAlloc_C_64fc");
		fpippsFFTFwd_CToC_64fc_I = (_ippsFFTFwd_CToC_64fc_I)GetProcAddress(hIpps, "ippsFFTFwd_CToC_64fc_I");
		fpippsFFTInv_CToC_64fc_I = (_ippsFFTInv_CToC_64fc_I)GetProcAddress(hIpps, "ippsFFTInv_CToC_64fc_I");
		break;
	case DLL_THREAD_ATTACH:
		break;
	case DLL_THREAD_DETACH:
		break;
	case DLL_PROCESS_DETACH:
		break;
	}

	return TRUE;
}

