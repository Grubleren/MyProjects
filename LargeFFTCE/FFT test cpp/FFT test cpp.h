// FFT test cpp.h : main header file for the PROJECT_NAME application
//

#pragma once

#ifndef __AFXWIN_H__
	#error "include 'stdafx.h' before including this file for PCH"
#endif

#ifdef STANDARDSHELL_UI_MODEL
#include "resource.h"
#endif

// CFFTtestcppApp:
// See FFT test cpp.cpp for the implementation of this class
//

class CFFTtestcppApp : public CWinApp
{
public:
	CFFTtestcppApp();
	
// Overrides
public:
	virtual BOOL InitInstance();

// Implementation

	DECLARE_MESSAGE_MAP()
};

extern CFFTtestcppApp theApp;
