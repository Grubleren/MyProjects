// StempelurDoc.h : interface of the CStempelurDoc class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_STEMPELURDOC_H__9E3CEEEB_E7C6_11D2_AEAE_D40506C10000__INCLUDED_)
#define AFX_STEMPELURDOC_H__9E3CEEEB_E7C6_11D2_AEAE_D40506C10000__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CStempelurDoc : public CDocument
{
protected: // create from serialization only
	CStempelurDoc();
	DECLARE_DYNCREATE(CStempelurDoc)

// Attributes
public:

// Operations
public:
	int sumtime, sumday;

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CStempelurDoc)
	public:
	virtual BOOL OnNewDocument();
	virtual void Serialize(CArchive& ar);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CStempelurDoc();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CStempelurDoc)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_STEMPELURDOC_H__9E3CEEEB_E7C6_11D2_AEAE_D40506C10000__INCLUDED_)
