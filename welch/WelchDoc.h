// WelchDoc.h : interface of the CWelchDoc class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_WELCHDOC_H__90B722EA_5C5E_11D5_9B98_444553540001__INCLUDED_)
#define AFX_WELCHDOC_H__90B722EA_5C5E_11D5_9B98_444553540001__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CWelchDoc : public CDocument
{
protected: // create from serialization only
	CWelchDoc();
	DECLARE_DYNCREATE(CWelchDoc)

// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWelchDoc)
	public:
	virtual BOOL OnNewDocument();
	virtual void Serialize(CArchive& ar);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CWelchDoc();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CWelchDoc)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WELCHDOC_H__90B722EA_5C5E_11D5_9B98_444553540001__INCLUDED_)
