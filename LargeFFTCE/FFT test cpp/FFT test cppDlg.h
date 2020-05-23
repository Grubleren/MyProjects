// FFT test cppDlg.h : header file
//

#pragma once
#include "afxwin.h"
#define NUMBERTYPE float

// CFFTtestcppDlg dialog
class CFFTtestcppDlg : public CDialog
{
// Construction
public:
	CFFTtestcppDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	enum { IDD = IDD_FFTTESTCPP_DIALOG };


	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	virtual BOOL OnInitDialog();
#if defined(_DEVICE_RESOLUTION_AWARE) && !defined(WIN32_PLATFORM_WFSP)
	afx_msg void OnSize(UINT /*nType*/, int /*cx*/, int /*cy*/);
#endif
	DECLARE_MESSAGE_MAP()
public:
	afx_msg void OnBnClickedButton1();
	int fftLength;
	void fft(int M);
	int fftipp(int M);
	void fftippLarge(int M);
	void convolution(int M);
	void CircConv(long N, NUMBERTYPE *X, NUMBERTYPE *H, NUMBERTYPE *Y);
	void WriteResult(long N, NUMBERTYPE *X);
	void ModuloPlusMinus(long N, long X);
	void MulAddDiv(long N, long X1, long X2);
	void PermutePolySub(long N, long K, long X, NUMBERTYPE * Y, long Z);
	void PolyAdd(long N, long X, NUMBERTYPE * Y, long Z);
	void PolySubPermute(long N, long K, long X, NUMBERTYPE * Y, long Z);
	void PolyAddPermute(long N, long K, long X, NUMBERTYPE * Y, long Z);
	void PolyTransNB(long N, long L2, long K, long X);
	void PolyTransBN(long N, long L2, long K, long X);
	void NegaConvolution(long N, long X, long H, long Y);
	void CircConvolution(long N, long X, long H);
	CButton button;
	CEdit editBox;
	int NMax;
	static const int SomeMore = 3000;
	static const int PolyTempMax = 256;
	long CountAdd;
	long CountMul;
	NUMBERTYPE * Global;
};
