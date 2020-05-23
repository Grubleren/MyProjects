// WindowType.cpp : implementation file
//

#include "stdafx.h"
#include "Welch.h"
#include "WindowType.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CWindowType dialog


CWindowType::CWindowType(CWnd* pParent /*=NULL*/)
	: CDialog(CWindowType::IDD, pParent)
{
	//{{AFX_DATA_INIT(CWindowType)
	mLength = 0;
	mNoSpectra = 0;
	//}}AFX_DATA_INIT

}


void CWindowType::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CWindowType)
	DDX_Text(pDX, IDC_EDIT_LENGTH, mLength);
	DDX_Text(pDX, IDC_EDIT_NO_SPECTRA, mNoSpectra);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CWindowType, CDialog)
	//{{AFX_MSG_MAP(CWindowType)
	ON_BN_CLICKED(IDC_RADIO_FLAT, OnRadioFlat)
	ON_BN_CLICKED(IDC_RADIO_HANNING, OnRadioHanning)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CWindowType message handlers

void CWindowType::OnRadioFlat() 
{
	mWindowType = kFlat;
}

void CWindowType::OnRadioHanning() 
{
	mWindowType = kHanning;
}

BOOL CWindowType::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	CButton *radioFlat = (CButton*)GetDlgItem(IDC_RADIO_FLAT);
	radioFlat->SetCheck(true);
	CEdit *noSpectra = (CEdit*)GetDlgItem(IDC_EDIT_NO_SPECTRA);
	noSpectra->SetWindowText("100");
	CEdit *length = (CEdit*)GetDlgItem(IDC_EDIT_LENGTH);
	length->SetWindowText("100");
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}
