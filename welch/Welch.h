// Welch.h : main header file for the WELCH application
//

#if !defined(AFX_WELCH_H__90B722E4_5C5E_11D5_9B98_444553540001__INCLUDED_)
#define AFX_WELCH_H__90B722E4_5C5E_11D5_9B98_444553540001__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CWelchApp:
// See Welch.cpp for the implementation of this class
//

class CWelchView;

class CWelchApp : public CWinApp
{
public:
	CWelchApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWelchApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation
	//{{AFX_MSG(CWelchApp)
	afx_msg void OnAppAbout();
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
public:
	void SetWelchView(CWelchView *view);
protected:
	CWelchView *mWelchView;

};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WELCH_H__90B722E4_5C5E_11D5_9B98_444553540001__INCLUDED_)
