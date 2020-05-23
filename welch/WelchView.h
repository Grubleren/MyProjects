// WelchView.h : interface of the CWelchView class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_WELCHVIEW_H__90B722EC_5C5E_11D5_9B98_444553540001__INCLUDED_)
#define AFX_WELCHVIEW_H__90B722EC_5C5E_11D5_9B98_444553540001__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

class CWelchView : public CView
{
protected: // create from serialization only
	CWelchView();
	DECLARE_DYNCREATE(CWelchView)

// Attributes
public:
	CWelchDoc* GetDocument();

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CWelchView)
	public:
	virtual void OnDraw(CDC* pDC);  // overridden to draw this view
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	protected:
	virtual BOOL OnPreparePrinting(CPrintInfo* pInfo);
	virtual void OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnEndPrinting(CDC* pDC, CPrintInfo* pInfo);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CWelchView();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CWelchView)
	afx_msg void OnViewWindowTypes();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()

	void CalculateFlat();
	void CalculateHanning();
	void CalculateVariance();
	void StoreResult(char* fileName);

	int mLength;
	int mNoSpectra;
	double *mWindowBuffer;
	double *mVarianceBuffer;
};

#ifndef _DEBUG  // debug version in WelchView.cpp
inline CWelchDoc* CWelchView::GetDocument()
   { return (CWelchDoc*)m_pDocument; }
#endif

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_WELCHVIEW_H__90B722EC_5C5E_11D5_9B98_444553540001__INCLUDED_)
