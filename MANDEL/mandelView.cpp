// mandelView.cpp : implementation of the CMandelView class
//

#include "stdafx.h"
#include "mandel.h"
#include "math.h"

#include "mandelDoc.h"
#include "mandelView.h"
#include "info.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMandelView

IMPLEMENT_DYNCREATE(CMandelView, CView)

BEGIN_MESSAGE_MAP(CMandelView, CView)
	//{{AFX_MSG_MAP(CMandelView)
	ON_COMMAND(ID_START, OnStart)
	ON_WM_LBUTTONDOWN()
	ON_WM_RBUTTONDOWN()
	ON_COMMAND(ID_INFO, OnInfo)
	//}}AFX_MSG_MAP
	// Standard printing commands
	ON_COMMAND(ID_FILE_PRINT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, CView::OnFilePrintPreview)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMandelView construction/destruction

CMandelView::CMandelView()
{
	Buffer = new RGBQUAD[kViewWidth * kViewHeight];
	mMandelView = false;
}

CMandelView::~CMandelView()
{
}

BOOL CMandelView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CMandelView drawing

void CMandelView::OnDraw(CDC* pDC)
{
	CMandelDoc* pDoc = GetDocument();
	ASSERT_VALID(pDoc);

	BITMAPINFO	bmi;

	bmi.bmiHeader.biSize = sizeof(BITMAPINFOHEADER);
	bmi.bmiHeader.biWidth = kViewWidth;
	bmi.bmiHeader.biHeight = -kViewHeight;
	bmi.bmiHeader.biPlanes = 1;
	bmi.bmiHeader.biBitCount = 32;
	bmi.bmiHeader.biCompression = BI_RGB;
	bmi.bmiHeader.biSizeImage = 0;
	bmi.bmiHeader.biXPelsPerMeter = 0;
	bmi.bmiHeader.biYPelsPerMeter = 0;
	bmi.bmiHeader.biClrUsed = 0;
	bmi.bmiHeader.biClrImportant = 0;

	SetStretchBltMode(pDC->m_hDC, STRETCH_HALFTONE);
	if (mMandelView)
		StretchDIBits(pDC->m_hDC, 0, 0, kViewWidth, kViewHeight, 0, 0, kViewWidth, kViewHeight, Buffer, &bmi, DIB_RGB_COLORS, SRCCOPY);
}

/////////////////////////////////////////////////////////////////////////////
// CMandelView printing

BOOL CMandelView::OnPreparePrinting(CPrintInfo* pInfo)
{
	// default preparation
	return DoPreparePrinting(pInfo);
}

void CMandelView::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add extra initialization before printing
}

void CMandelView::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add cleanup after printing
}

/////////////////////////////////////////////////////////////////////////////
// CMandelView diagnostics

#ifdef _DEBUG
void CMandelView::AssertValid() const
{
	CView::AssertValid();
}

void CMandelView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

CMandelDoc* CMandelView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CMandelDoc)));
	return (CMandelDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CMandelView message handlers

void CMandelView::OnInitialUpdate() 
{
	CView::OnInitialUpdate();
	
	CRect FrmRect, ViewRect;
	int newWidth, newHeight;

	GetParent()->GetWindowRect(FrmRect);
	GetWindowRect(ViewRect);
	newWidth = kViewWidth - ViewRect.Width() + FrmRect.Width() + 4;
	newHeight = kViewHeight - ViewRect.Height() + FrmRect.Height() + 46;
	GetParent()->MoveWindow(200, 50, newWidth, newHeight, true);
	mMandelView = true;
	zoom = 1;
	cx = 0;
	cy = 0;
	CalcMandel();
	Invalidate();	
	
}

void CMandelView::OnStart() 
{
	mMandelView = true;
	zoom = 1;
	cx = 0;
	cy = 0;
	CalcMandel();
	Invalidate();	
}

void CMandelView::CalcMandel() {
	const int kMax = 100;
	cmplx c, xn, xn_1;
	int i, j, k;
	int r, g, b;
	double a1, b1;

	for (i = 0; i < kViewHeight; i++)
		for (j = 0; j < kViewWidth; j++) {
			c.re = 4 * (double)j / (double)kViewWidth / (double)zoom - 2 / (double)zoom + cx;
			c.im = -4 * (double)i / (double)kViewHeight / (double)zoom + 2 / (double)zoom + cy;
			k = 0;
			xn_1.re = 0;
			xn_1.im = 0;
			a1 = 0;
			b1 = 0;
			while (k < kMax && a1 + b1 < 4) {
				a1 = xn_1.re * xn_1.re;
				b1 = xn_1.im * xn_1.im;
				xn.re = a1 - b1 + c.re;
				xn.im =  2 * xn_1.re * xn_1.im + c.im;
				xn_1.re = xn.re;
				xn_1.im = xn.im;
				k++;
			}
			if (k == kMax) {
				r = 0;
				g = 0;
				b = 0;
			}
			else {
				r = 255 - 4 * k;
				g = (int)((255 - 4 * k) * 0.5);
				b = 0;
			}
			Buffer[i * kViewWidth + j].rgbReserved = 0;
			Buffer[i * kViewWidth + j].rgbRed = r;
			Buffer[i * kViewWidth + j].rgbGreen = g;
			Buffer[i * kViewWidth + j].rgbBlue = b;
		}
}

bool CMandelView::Converging(cmplx x) {

	return x.re * x.re + x.im * x.im < 4;
}

void CMandelView::OnLButtonDown(UINT nFlags, CPoint point) 
{
	cx += (4 * point.x / (double)kViewWidth - 2) / (double)zoom; 
	cy += (2 - 4 * point.y / (double)kViewWidth) / (double)zoom; 
	zoom *= 2;
	CalcMandel();
	Invalidate();
	
	CView::OnLButtonDown(nFlags, point);
}

void CMandelView::OnRButtonDown(UINT nFlags, CPoint point) 
{
	if (zoom >= 2)
		zoom /= 2;
	CalcMandel();
	Invalidate();
	
	CView::OnRButtonDown(nFlags, point);
}

void CMandelView::OnInfo() 
{
	CInfo info;
	CString s;
	s.Format("%1.7f", cx);
	info.m_CenterX = s;
	s.Format("%1.7f", cy);
	info.m_CenterY = s;
	s.Format("%g", zoom);
	info.m_ZoomFactor = s;

	info.DoModal();
}
