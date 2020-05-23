// GuessMFCDlg.h : header file
//

#if !defined(AFX_GUESSMFCDLG_H__B0E65103_3214_42B9_8C78_155911A8CDAD__INCLUDED_)
#define AFX_GUESSMFCDLG_H__B0E65103_3214_42B9_8C78_155911A8CDAD__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CGuessMFCDlg dialog

class CGuessMFCDlg : public CDialog
{
// Construction
public:
	CGuessMFCDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	//{{AFX_DATA(CGuessMFCDlg)
	enum { IDD = IDD_GUESSMFC_DIALOG };
	CButton	m_Enter;
	CStatic	m_HelpNumber;
	CStatic	m_Tillykke;
	CStatic	m_Text;
	int		m_Guess;
	int     m_Number;
	bool    m_Snyd;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CGuessMFCDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CGuessMFCDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnChangeGuess();
	afx_msg void OnUpdateGuess();
	afx_msg void OnEnter();
	afx_msg void OnNyttal();
	afx_msg void OnHelp();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_GUESSMFCDLG_H__B0E65103_3214_42B9_8C78_155911A8CDAD__INCLUDED_)
