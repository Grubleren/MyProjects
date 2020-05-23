// WelchView.cpp : implementation of the CWelchView class
//

#include "stdafx.h"
#include "Welch.h"

#include "WelchDoc.h"
#include "WelchView.h"
#include "WindowType.h"
#include "math.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CWelchView

IMPLEMENT_DYNCREATE(CWelchView, CView)

BEGIN_MESSAGE_MAP(CWelchView, CView)
	//{{AFX_MSG_MAP(CWelchView)
	ON_COMMAND(ID_VIEW_WINDOW_TYPES, OnViewWindowTypes)
	//}}AFX_MSG_MAP
	// Standard printing commands
	ON_COMMAND(ID_FILE_PRINT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_DIRECT, CView::OnFilePrint)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, CView::OnFilePrintPreview)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CWelchView construction/destruction

CWelchView::CWelchView()
{
	((CWelchApp*)AfxGetApp())->SetWelchView(this);
	
	mWindowBuffer = new double[10000];
	mVarianceBuffer = new double[10000];
	mLength = 1;
}

CWelchView::~CWelchView()
{
}

BOOL CWelchView::PreCreateWindow(CREATESTRUCT& cs)
{
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return CView::PreCreateWindow(cs);
}

/////////////////////////////////////////////////////////////////////////////
// CWelchView drawing

void CWelchView::OnDraw(CDC* pDC)
{
	const xLeft = 10;
	const xWidth = 400;
	const yTop = 10;
	const yHeight = 200;
	int i, d;

	for (i = 0; i <= 10; i++)
	{
		pDC->MoveTo(xLeft, yTop + yHeight / 10 * i);
		pDC->LineTo(xLeft + xWidth, yTop + yHeight / 10 * i);
	}
	for (i = 0; i <= 10; i++)
	{
		pDC->MoveTo(xLeft + xWidth / 10 * i, yTop);
		pDC->LineTo(xLeft + xWidth / 10 * i, yTop + yHeight);

	}

	pDC->MoveTo(xLeft,yTop + (1 - 1 / mVarianceBuffer[mLength] / mNoSpectra) * yHeight);
	for (d = 0; d <= mLength; d++)
	{
		pDC->LineTo(xLeft + (double)d / mLength * xWidth, yTop + (1 - 1 / mVarianceBuffer[mLength - d] / mNoSpectra) * yHeight);

	}
}

/////////////////////////////////////////////////////////////////////////////
// CWelchView printing

BOOL CWelchView::OnPreparePrinting(CPrintInfo* pInfo)
{
	// default preparation
	return DoPreparePrinting(pInfo);
}

void CWelchView::OnBeginPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add extra initialization before printing
}

void CWelchView::OnEndPrinting(CDC* /*pDC*/, CPrintInfo* /*pInfo*/)
{
	// TODO: add cleanup after printing
}

/////////////////////////////////////////////////////////////////////////////
// CWelchView diagnostics

#ifdef _DEBUG
void CWelchView::AssertValid() const
{
	CView::AssertValid();
}

void CWelchView::Dump(CDumpContext& dc) const
{
	CView::Dump(dc);
}

CWelchDoc* CWelchView::GetDocument() // non-debug version is inline
{
	ASSERT(m_pDocument->IsKindOf(RUNTIME_CLASS(CWelchDoc)));
	return (CWelchDoc*)m_pDocument;
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CWelchView message handlers

void CWelchView::OnViewWindowTypes() 
{
	CWindowType dlg;

	dlg.mWindowType = kFlat;
	if (dlg.DoModal() == IDOK)
	{
		mLength = dlg.mLength;
		mNoSpectra = dlg.mNoSpectra;

		switch (dlg.mWindowType) 
		{
		case kFlat:
			CalculateFlat();
			break;
		case kHanning:
			CalculateHanning();
			break;
		}

		CalculateVariance();

		switch (dlg.mWindowType) 
		{
		case kFlat:
			StoreResult("Flat.txt");
			break;
		case kHanning:
			StoreResult("Hanning.txt");
			break;
		}

		Invalidate();
	}
}

void CWelchView::CalculateFlat() 
{
	int i;

	for (i = 0; i < mLength; i++)
		mWindowBuffer[i] = 1;
}

void CWelchView::CalculateHanning() 
{
	int i;
	double pi = 4 * atan(1);

	for (i = 0; i < mLength; i++)
		mWindowBuffer[i] =  1 - cos(2 * pi / mLength * i);
  }


void CWelchView::CalculateVariance()
{
	double w, wd, ro, st, sn, variance;
	int d, k, j, l;

	for (d = 0; d <= mLength; d++)
	{
		variance = 0;
		for (j = 1; j < mNoSpectra; j++)
		{
			st = 0;
			sn = 0;
			for (k = 0; k < mLength; k++)
			{
				w = mWindowBuffer[k];
				l = k + j * d;
				wd = l < mLength ? mWindowBuffer[l] : 0;
				st += w * wd;
				sn += w * w;
			}
			ro = pow(st / sn, 2);
			variance += (double)(mNoSpectra - j) / (double)mNoSpectra * ro;
		}
		mVarianceBuffer[d] = (1 + 2 * variance) / mNoSpectra;
	}
}

void CWelchView::StoreResult(char *fileName)
{
	FILE *fp;

	fp = fopen(fileName, "w");
	for (long i = 0; i <= mLength; i++)
	{
		fprintf(fp, "%4d%10.3f\n", i, 1/mVarianceBuffer[mLength - i] / mNoSpectra);
	}
	fclose(fp);
}