// StempelurView.cpp : implementation of the CStempelurView class
//

#include "stdafx.h"
#include "Stempelur.h"

#include "StempelurDoc.h"
#include "StempelurView.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CStempelurView

IMPLEMENT_DYNCREATE(CStempelurView, CView)

BEGIN_MESSAGE_MAP(CStempelurView, CView)
	//{{AFX_MSG_MAP(CStempelurView)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
	// Standard printing commands
	ON_COMMAND(ID_FILE_PRINT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, CView::OnFilePrintPreview)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CStempelurView construction/destruction

CStempelurView::CStempelurView()
{
	// TODO: add construction code here

}

CStempelurView::~CStempelurView()
{
}

BOOL CStempelurView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CStempelurView drawing

void CStempelurView::OnDraw(CDC* pDC)
{
	CString Dummy;
	double timer;
	CStempelurDoc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);

	timer = (double)pDoc->sumtime / (double)pDoc->sumday / 3600;
	Dummy.Format("Timer per dag:");
	pDC->TextOut(10, 20, Dummy);
	Dummy.Format(" %5.1f",timer);
	pDC->TextOut(110, 20, Dummy);
	Dummy.Format("Timer i alt:");
	pDC->TextOut(10, 40, Dummy);
	Dummy.Format("%5.1f",timer * pDoc->sumday);
	pDC->TextOut(110, 40, Dummy);
	Dummy.Format("Dage i alt:");
	pDC->TextOut(10, 60, Dummy);
	Dummy.Format("%5.1f", (double)pDoc->sumday);
	pDC->TextOut(110, 60, Dummy);
}

/////////////////////////////////////////////////////////////////////////////
// CStempelurView printing

BOOL CStempelurView::OnPreparePrinting(CPrintInfo* pInfo)
{
	// default preparation
	return DoPreparePrinting(pInfo);
}

void CStempelurView::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add extra initialization before printing
}

void CStempelurView::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add cleanup after printing
}

/////////////////////////////////////////////////////////////////////////////
// CStempelurView diagnostics

#ifdef _DEBUG
void CStempelurView::AssertValid() const
{
	CView::AssertValid();
}

void CStempelurView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

CStempelurDoc* CStempelurView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CStempelurDoc)));
	return (CStempelurDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CStempelurView message handlers
