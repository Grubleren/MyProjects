// FFT test cpp.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "FFT test cpp.h"
#include "FFT test cppDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif


// CFFTtestcppApp

BEGIN_MESSAGE_MAP(CFFTtestcppApp, CWinApp)
END_MESSAGE_MAP()


// CFFTtestcppApp construction
CFFTtestcppApp::CFFTtestcppApp()
	: CWinApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}


// The one and only CFFTtestcppApp object
CFFTtestcppApp theApp;

// CFFTtestcppApp initialization

BOOL CFFTtestcppApp::InitInstance()
{

	// Standard initialization
	// If you are not using these features and wish to reduce the size
	// of your final executable, you should remove from the following
	// the specific initialization routines you do not need
	// Change the registry key under which our settings are stored
	// TODO: You should modify this string to be something appropriate
	// such as the name of your company or organization
	SetRegistryKey(_T("Local AppWizard-Generated Applications"));

	CFFTtestcppDlg dlg;
	m_pMainWnd = &dlg;
	INT_PTR nResponse = dlg.DoModal();
	if (nResponse == IDOK)
	{
		// TODO: Place code here to handle when the dialog is
		//  dismissed with OK
	}

	// Since the dialog has been closed, return FALSE so that we exit the
	//  application, rather than start the application's message pump.
	return FALSE;
}
