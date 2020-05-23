// StempelurDoc.cpp : implementation of the CStempelurDoc class
//
#include "stdio.h"
#include "time.h"

#include "stdafx.h"
#include "Stempelur.h"

#include "StempelurDoc.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CStempelurDoc

IMPLEMENT_DYNCREATE(CStempelurDoc, CDocument)

BEGIN_MESSAGE_MAP(CStempelurDoc, CDocument)
	//{{AFX_MSG_MAP(CStempelurDoc)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CStempelurDoc construction/destruction

CStempelurDoc::CStempelurDoc() {
	FILE *fp;
	char word[255];
	char ch;
	int yb, ye, mb, me, db, de, hb, he, mib, mie, sb, se;
	int lastdb;

	sumtime = 0;
	sumday = 0;
	lastdb = 0;
	fp = fopen("c:/Stempelur.txt", "a+");
	ch = fgetc(fp);
	if (!feof(fp)) {
		rewind(fp);
		while (!feof(fp)) {
			fscanf(fp, "%s%s", word, word);
			fscanf(fp, "%d%d%d%d%d%d\n", &yb, &mb, &db, &hb, &mib, &sb);
			fscanf(fp, "%s%s", word, word);
			fscanf(fp, "%d%d%d%d%d%d\n", &ye, &me, &de, &he, &mie, &se);
			CTime tb(yb, mb, db, hb, mib, sb);
			CTime te(ye, me, de, he, mie, se);
			sumtime = sumtime + te.GetTime() - tb.GetTime();
			if (db != lastdb) {
				sumday++;
			}
			lastdb = db;
		}
	}

	if (!sumday) sumday =1;
	CTime ltime = CTime::GetCurrentTime();
	fprintf(fp, "Start time");
	fprintf(fp,"%5d%3d%3d%3d%3d%3d\n", ltime.GetYear(), ltime.GetMonth(), ltime.GetDay(), ltime.GetHour(), ltime.GetMinute(), ltime.GetSecond());
	fclose(fp);
}

CStempelurDoc::~CStempelurDoc() {
	FILE *fp;

	CTime ltime = CTime::GetCurrentTime();
	fp = fopen("c:/Stempelur.txt", "a");
	fprintf(fp, "Stop time ");
	fprintf(fp,"%5d%3d%3d%3d%3d%3d\n", ltime.GetYear(), ltime.GetMonth(), ltime.GetDay(), ltime.GetHour(), ltime.GetMinute(), ltime.GetSecond());
	fclose(fp);
}

BOOL CStempelurDoc::OnNewDocument()
{
	if (!CDocument::OnNewDocument())
		return FALSE;

	// TODO: add reinitialization code here
	// (SDI documents will reuse this document)

	return TRUE;
}



/////////////////////////////////////////////////////////////////////////////
// CStempelurDoc serialization

void CStempelurDoc::Serialize(CArchive& ar)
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
// CStempelurDoc diagnostics

#ifdef _DEBUG
void CStempelurDoc::AssertValid() const
{
	CDocument::AssertValid();
}

void CStempelurDoc::Dump(CDumpContext& dc) const
{
	CDocument::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CStempelurDoc commands
