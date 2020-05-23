// WelchDoc.cpp : implementation of the CWelchDoc class
//

#include "stdafx.h"
#include "Welch.h"

#include "WelchDoc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CWelchDoc

IMPLEMENT_DYNCREATE(CWelchDoc, CDocument)

BEGIN_MESSAGE_MAP(CWelchDoc, CDocument)
	//{{AFX_MSG_MAP(CWelchDoc)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CWelchDoc construction/destruction

CWelchDoc::CWelchDoc()
{
	// TODO: add one-time construction code here

}

CWelchDoc::~CWelchDoc()
{
}

BOOL CWelchDoc::OnNewDocument()
{
	if (!CDocument::OnNewDocument())
		return FALSE;

	// TODO: add reinitialization code here
	// (SDI documents will reuse this document)

	return TRUE;
}



/////////////////////////////////////////////////////////////////////////////
// CWelchDoc serialization

void CWelchDoc::Serialize(CArchive& ar)
{
	if (ar.IsStoring())
	{
		// TODO: add storing code here
	}
	else
	{
		// TODO: add loading code here
	}
}

/////////////////////////////////////////////////////////////////////////////
// CWelchDoc diagnostics

#ifdef _DEBUG
void CWelchDoc::AssertValid() const
{
	CDocument::AssertValid();
}

void CWelchDoc::Dump(CDumpContext& dc) const
{
	CDocument::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CWelchDoc commands
