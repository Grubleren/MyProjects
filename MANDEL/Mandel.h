// mandel.h : main header file for the MANDEL application
//

#if !defined(AFX_MANDEL_H__89D1000E_D017_11D4_803A_00105AF00CD5__INCLUDED_)
#define AFX_MANDEL_H__89D1000E_D017_11D4_803A_00105AF00CD5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CMandelApp:
// See mandel.cpp for the implementation of this class
//
const int kViewWidth = 400;
const int kViewHeight = 400;

struct cmplx {
	double re;
	double im;
};

class CMandelApp : public CWinApp
{
public:
	CMandelApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMandelApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CMandelApp)
	afx_msg void OnAppAbout();
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MANDEL_H__89D1000E_D017_11D4_803A_00105AF00CD5__INCLUDED_)
