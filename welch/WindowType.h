#if !defined(AFX_WINDOWTYPE_H__90B722F4_5C5E_11D5_9B98_444553540001__INCLUDED_)
#define AFX_WINDOWTYPE_H__90B722F4_5C5E_11D5_9B98_444553540001__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// WindowType.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CWindowType dialog

enum eWindowType {kFlat, kHanning};

class CWindowType : public CDialog
{
// Construction
public:
	CWindowType(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CWindowType)
	enum { IDD = IDD_DIALOG_WINDOW_TYPE };
	int		mLength;
	int		mNoSpectra;
	//}}AFX_DATA
	eWindowType mWindowType;


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWindowType)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CWindowType)
	afx_msg void OnRadioFlat();
	afx_msg void OnRadioHanning();
	virtual BOOL OnInitDialog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WINDOWTYPE_H__90B722F4_5C5E_11D5_9B98_444553540001__INCLUDED_)
