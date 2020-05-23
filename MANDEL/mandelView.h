// mandelView.h : interface of the CMandelView class
//
/////////////////////////////////////////////////////////////////////////////

#if !defined(AFX_MANDELVIEW_H__89D10016_D017_11D4_803A_00105AF00CD5__INCLUDED_)
#define AFX_MANDELVIEW_H__89D10016_D017_11D4_803A_00105AF00CD5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


class CMandelView : public CView
{
protected: // create from serialization only
	CMandelView();
	DECLARE_DYNCREATE(CMandelView)

// Attributes
public:
	CMandelDoc* GetDocument();

// Operations
protected:
	void CalcMandel();
	bool Converging(cmplx x);
	RGBQUAD *Buffer;
	double zoom;
	double cx, cy;
	bool mMandelView;
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMandelView)
	public:
	virtual void OnDraw(CDC* pDC);  // overridden to draw this view
	virtual BOOL PreCreateWindow(CREATESTRUCT& cs);
	virtual void OnInitialUpdate();
	protected:
	virtual BOOL OnPreparePrinting(CPrintInfo* pInfo);
	virtual void OnBeginPrinting(CDC* pDC, CPrintInfo* pInfo);
	virtual void OnEndPrinting(CDC* pDC, CPrintInfo* pInfo);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CMandelView();
#ifdef _DEBUG
	virtual void AssertValid() const;
	virtual void Dump(CDumpContext& dc) const;
#endif

protected:

// Generated message map functions
protected:
	//{{AFX_MSG(CMandelView)
	afx_msg void OnStart();
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnRButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnInfo();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

#ifndef _DEBUG  // debug version in mandelView.cpp
inline CMandelDoc* CMandelView::GetDocument()
   { return (CMandelDoc*)m_pDocument; }
#endif

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MANDELVIEW_H__89D10016_D017_11D4_803A_00105AF00CD5__INCLUDED_)
