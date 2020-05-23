// FFT test cppDlg.cpp : implementation file
//

#include "stdafx.h"
#include "FFT test cpp.h"
#include "FFT test cppDlg.h"
#include "C:\Program Files\Intel\IPP\5.1\ixp\include\ipps.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#endif

// CFFTtestcppDlg dialog

CFFTtestcppDlg::CFFTtestcppDlg(CWnd* pParent /*=NULL*/)
: CDialog(CFFTtestcppDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CFFTtestcppDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	DDX_Control(pDX, IDC_BUTTON1, button);
	DDX_Control(pDX, IDC_EDIT1, editBox);
}

BEGIN_MESSAGE_MAP(CFFTtestcppDlg, CDialog)
#if defined(_DEVICE_RESOLUTION_AWARE) && !defined(WIN32_PLATFORM_WFSP)
	ON_WM_SIZE()
#endif
	//}}AFX_MSG_MAP
	ON_BN_CLICKED(IDC_BUTTON1, &CFFTtestcppDlg::OnBnClickedButton1)
END_MESSAGE_MAP()


// CFFTtestcppDlg message handlers

BOOL CFFTtestcppDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon

	// TODO: Add extra initialization here

	return TRUE;  // return TRUE  unless you set the focus to a control
}

#if defined(_DEVICE_RESOLUTION_AWARE) && !defined(WIN32_PLATFORM_WFSP)
void CFFTtestcppDlg::OnSize(UINT /*nType*/, int /*cx*/, int /*cy*/)
{
	if (AfxIsDRAEnabled())
	{
		DRA::RelayoutDialog(
			AfxGetResourceHandle(), 
			this->m_hWnd, 
			DRA::GetDisplayMode() != DRA::Portrait ? 
			MAKEINTRESOURCE(IDD_FFTTESTCPP_DIALOG_WIDE) : 
		MAKEINTRESOURCE(IDD_FFTTESTCPP_DIALOG));
	}
}
#endif

void CFFTtestcppDlg::OnBnClickedButton1()
{
	CString s;
	editBox.GetWindowTextW(s);
	fftLength = _wtoi(s.GetBuffer());
//	convolution(fftLength);
	fft(fftLength);
	button.SetWindowTextW(L"Start");
}

void CFFTtestcppDlg::fft(int M)
{
#define dataType int

	double pi = 3.1415926536;
	int I, I1, J, K, L, L1, L2, N, N1, N2;
	N = (int)pow(2, M);
	dataType d0, d1, m0, m1, m2, m3;
	dataType t0, t1, u0, u1, w0, w1;
	dataType ** Y = new dataType*[2];
	Y[0] = new dataType[N];
	Y[1] = new dataType[N];
	for (int i = 0; i < N; i++)
		Y[0][i] = (dataType)i;

	dataType *y0 = Y[0];
	dataType *y1 = Y[1];
	dataType *y0i;
	dataType *y1i;
	dataType *y0i1;
	dataType *y1i1;
	dataType *y0j;
	dataType *y1j;

	button.SetWindowTextW(L"Running");
	L1 = N;
	for (L = 0; L < M; L++)
	{
		L2 = L1 >> 1;
		u0 = 1;
		u1 = 0;
		w0 = (dataType)cos(pi / L2);
		w1 = -(dataType)sin(pi / L2);
		for (J = 0; J < L2; J++)
		{
			for (I = J; I < N; I = I + L1)
			{
				I1 = I + L2;

				y0i = y0 + I;
				y1i = y1 + I;
				y0i1 = y0 + I1;
				y1i1 = y1 + I1;

				t0 = *y0i + *y0i1;
				t1 = *y1i + *y1i1;

				d0 = *y0i - *y0i1;
				d1 = *y1i - *y1i1;

				m0 = d0 * u0;
				m1 = d1 * u1;
				m2 = d0 * u1;
				m3 = d1 * u0;
				*y0i1 = m0 - m1;
				*y1i1 = m2 + m3;

				*y0i = t0;
				*y1i = t1;
			}

			m0 = u0 * w0;
			m1 = u1 * w1;
			m2 = u0 * w1;
			m3 = u1 * w0;
			u0 = m0 - m1;
			u1 = m2 + m3;
		}
		L1 = L1 >> 1;
	}

	N2 = N >> 1;
	N1 = N - 1;
	J = 0;
	for (I = 0; I < N1; I++)
	{
		if (I < J)
		{
			y0i = y0 + I;
			y1i = y1 + I;
			y0j = y0 + J;
			y1j = y1 + J;
			t0 = *y0j;
			t1 = *y1j;
			*y0j = *y0i;
			*y1j = *y1i;
			*y0i = t0;
			*y1i = t1;
		}
		K = N2;
		while (K <= J)
		{
			J = J - K;
			K = K >> 1;
		}
		J = J + K;
	}
}

void CFFTtestcppDlg::convolution(int M)
{
	long N;
	long X,H;
	long i;

	NMax = (int)pow(2, M);

	N = (int)pow(2, M);

	Global = new NUMBERTYPE[4*NMax + SomeMore];

	X = 0;
	H = N;
	for (i = 0; i < N; i++)
	{
		Global[X + i] = i;		// First part of Global must contain 1. sequence
		Global[H + i] = i; // Second part of Global must contain 2. sequence
	}
	CountAdd = 0;
	CountMul = 0;
	button.SetWindowTextW(L"Running");
	CircConvolution(N, X, H);
}

// Standard circular convolution
void CFFTtestcppDlg::CircConv(long N, NUMBERTYPE *X, NUMBERTYPE *H, NUMBERTYPE *Y)
{
	long i, j;
	for (i = 0; i < N ;i++)
		Y[i] = 0;
	for (i = 0; i < N ;i++)
		for (j = 0; j < N ;j++)
			if (i + j < N)
				Y[i + j] += X[j] * H[i];
			else
				Y[i + j - N] += X[j] * H[i];
}
void CFFTtestcppDlg::WriteResult(long N, NUMBERTYPE *X)
{
	long i;
	for (i = 0; i < N; i++)
	{
		printf("%8d", X[i]);
		if ((i % 10) == 9)
			printf("\n");
	}
	printf("\n");
}
void CFFTtestcppDlg::ModuloPlusMinus(long N, long X)
{
	long i;
	NUMBERTYPE Temp;
	for (i = 0; i < N; i++)
	{
		Temp = Global[X + i];
		Global[X + i] = Temp - Global[X + i + N];
		Global[X + i + N] = Temp + Global[X + i + N];
		CountAdd += 2;
	}
}
void CFFTtestcppDlg::MulAddDiv(long N, long X1, long X2)
{
	long i;
	NUMBERTYPE Temp;
	for (i = 0; i < N; i++)
	{
		Temp = Global[X1 + i];
		Global[X1 + i] = (Temp + Global[X2 + i]) / 2;
		Global[X1 + i + N] = (-Temp + Global[X2 + i]) / 2;
		CountAdd += 2;
	}
}
void CFFTtestcppDlg::PermutePolySub(long N, long K, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	long adr;
	long ex;
	for (i = 0; i < N; i++)
	{
		adr = (i + K + 2 * N * N) % N;
		ex = ((i + K + 2 * N * N) / N) % 2;
		if (ex == 0)
		{
			Global[Z + adr] = Global[X + i] - Y[i];
			CountAdd ++;
		}
		else
		{
			Global[Z + adr] = -Global[X + i] + Y[i];
			CountAdd ++;
		}
	}
}
void CFFTtestcppDlg::PolyAdd(long N, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	for (i = 0; i < N; i++)
	{
		Global[Z + i] = Global[X + i] + Y[i];
		CountAdd ++;
	}
}
void CFFTtestcppDlg::PolySubPermute(long N, long K, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	long adr;
	long ex;
	for (i = 0; i < N; i++)
	{
		adr = (i + K + 2 * N * N) % N;
		ex = ((i + K + 2 * N * N) / N) % 2;
		if (ex == 0)
		{
			Global[Z + adr] = Global[X + adr] - Y[i];
			CountAdd ++;
		}
		else
		{
			Global[Z + adr] = Global[X + adr] + Y[i];
			CountAdd ++;
		}
	}
}
void CFFTtestcppDlg::PolyAddPermute(long N, long K, long X, NUMBERTYPE * Y, long Z)
{
	long i;
	long adr;
	long ex;
	for (i = 0; i < N; i++)
	{
		adr = (i + K + 2 * N * N) % N;
		ex = ((i + K + 2 * N * N) / N) % 2;
		if (ex == 0)
		{
			Global[Z + adr] = Global[X + adr] + Y[i];
			CountAdd ++;
		}
		else
		{
			Global[Z + adr] = Global[X + adr] - Y[i];
			CountAdd ++;
		}
	}
}
void CFFTtestcppDlg::PolyTransNB(long N, long L2, long K, long X)
{
	long i;
	long M;
	long m1;
	long P;
	long p1;
	long Q;
	long q1;
	long adr;
	NUMBERTYPE *Temp = new NUMBERTYPE[PolyTempMax];;
	M = (long)floor(0.5 + log(N) / log(2));
	P = 1;
	Q = N / 2;
	for (m1 = 0; m1 < M; m1++)
	{
		for (p1 = 0; p1 < P; p1++)
			for (q1 = 0; q1 < Q; q1++)
			{
				adr = q1 + 2 * p1 * Q;
				for (i = 0; i < L2; i++)
					Temp[i] = Global[X + L2 * (adr +Q) + i];
				PermutePolySub(L2, P * q1 * K, X + L2 * adr, Temp, X + L2 * (adr + Q));
				PolyAdd(L2, X + L2 * adr, Temp, X + L2 * adr);
			}
			P *= 2;
			Q /= 2;
	}
	delete []Temp;
}
void CFFTtestcppDlg::PolyTransBN(long N, long L2, long K, long X)
{
	long i;
	long M;
	long m1;
	long P;
	long p1;
	long Q;
	long q1;
	long adr;
	NUMBERTYPE *Temp = new NUMBERTYPE[PolyTempMax];;
	M = (long)floor(0.5 + log(N) / log(2));
	P = N / 2;
	Q = 1;
	for (m1 = 0; m1 < M; m1++)
	{
		for (p1 = 0; p1 < P; p1++)
			for (q1 = 0; q1 < Q; q1++)
			{
				adr = q1 + 2 * p1 * Q;
				for (i = 0; i < L2; i++)
					Temp[i] = Global[X + L2 * (adr + Q) + i];
				PolySubPermute(L2, P * q1 * K, X + L2 * adr, Temp, X + L2 * (adr + Q));
				PolyAddPermute(L2, P * q1 * K, X + L2 * adr, Temp, X + L2 * adr);
			}
			P /= 2;
			Q *= 2;
	}
	delete []Temp;
}
void CFFTtestcppDlg::NegaConvolution(long N, long X, long H, long Y)
{
	long i, k;
	long N2, N3, N4;
	long L1, L2;
	NUMBERTYPE Tp0, Tp1, Tp2;
	if (N == 2)
	{
		Tp0 = (Global[X] + Global[X + 1]) * Global[H];
		Tp1 = (Global[H] + Global[H + 1]) * Global[X + 1];
		Tp2 = (Global[H] - Global[H + 1]) * Global[X];
		CountAdd +=3;
		CountMul +=3;
		Global[X] = Tp0 - Tp1;
		Global[X+1] = Tp0 - Tp2;
		CountAdd +=2;
	}
	else
	{
		N2 = 2 * N;
		N3 = 3 * N;
		N4 = 4 * N;
		L2 = (long)floor(0.5 + sqrt(N));
		if (L2 * L2 != N)
			L2 = (long)floor(0.5 + sqrt(N2));
		L1 = N / L2;
		for (k = 0; k < L1; k++)
			for (i = 0; i < L2; i++)
			{
				Global[Y + L2 * k + i] = Global[X + L1 * i + k];
				Global[Y + N2 + L2 * k + i] = Global[H + L1 * i + k];
				Global[Y + N + L2 * k + i] = 0;
				Global[Y + N3 + L2 * k + i] = 0;
			}
			PolyTransNB(2 * L1, L2, L2 / L1, Y);
			PolyTransNB(2 * L1, L2, L2 / L1, Y + N2);
			for (k = 0; k < 2 * L1; k++)
				NegaConvolution(L2, Y + L2 * k, Y + N2 + L2 * k, Y + N4);
			PolyTransBN(2 * L1, L2, -(L2 / L1), Y);
			for (k = 0; k < L1; k++)
			{
				for (i = 1; i < L2; i++)
				{
					Global[X + L1 * i + k] = (Global[Y + L2 * k + i] +
						Global[Y + N + L2 * k + (i - 1)]) / (2 * L1);
					CountAdd++;
				}
				Global[X + k] = (Global[Y + L2 * k] - Global[Y + N + L2 * k + L2 - 1]) / (2 * L1);
				CountAdd++;
			}
	}
}
void CFFTtestcppDlg::CircConvolution(long N, long X, long H)
{
	long M;
	long N2;
	long X1, X2;
	NUMBERTYPE Tp0, Tp1, Tp2;
	N2 = 2 * N;
	M = N / 2;
	do
	{
		ModuloPlusMinus(M, X);
		ModuloPlusMinus(M, H);
		NegaConvolution(M, X, H, N2);
		X += M;
		H += M;
		M /= 2;
	} while (M != 1);
	Tp0 = (Global[X] + Global[X + 1]) * Global[H];
	Tp2 = (Global[H] - Global[H + 1]);
	Tp1 = Tp2 * Global[X + 1];
	Tp2 = Tp2 * Global[X];
	CountAdd +=2;
	CountMul +=3;
	Global[X] = Tp0 - Tp1;
	Global[X+1] = Tp0 - Tp2;
	CountAdd +=2;
	M = 2;
	X1 = X - M;
	X2 = X;
	do
	{
		MulAddDiv(M, X1, X2);
		X2 -= M;
		M *= 2;
		X1 -= M;
	} while (M != N);
}

int CFFTtestcppDlg::fftipp(int M)
{
	IppStatus status;
	IppsFFTSpec_C_32sc *pFFTSpec;
	Ipp8u * buffer;
	int bufferSize = 0;

	int N = (int)pow(2, M);

	status = ippsFFTInitAlloc_C_32sc (&pFFTSpec, M, IPP_FFT_DIV_INV_BY_N, ippAlgHintNone);

	status = ippsFFTGetBufSize_C_32sc (pFFTSpec, &bufferSize);
	buffer = new Ipp8u[bufferSize];

	Ipp32sc * temp; 
	Ipp32sc * source = new Ipp32sc[N]; 
	Ipp32sc * destination = new Ipp32sc[N];

	for (int i = 0; i < N; i++)
	{
		source[i].re = i;
		source[i].im = i;
	}

	button.SetWindowTextW(L"Running");

	for (int i = 0; i < 10000; i++)
	{
		status = ippsFFTFwd_CToC_32sc_Sfs (source, destination, pFFTSpec, 1, buffer);
		temp = source;
		source = destination;
		destination = temp;
	}

	int retVal = destination[0].re;

	status = ippsFFTFree_C_32sc (pFFTSpec);
	delete [] buffer;
	delete [] source;
	delete [] destination;

	return retVal;
}

void CFFTtestcppDlg::fftippLarge(int M)
{
	double pi = 4 * atan(1);
	IppStatus status;
	IppsFFTSpec_C_32sc* pFFTSpec1;
	IppsFFTSpec_C_32sc* pFFTSpec2;
	Ipp8u * buffer1;
	Ipp8u * buffer2;
	int bufferSize = 0;
	_int64 temp1;
	_int64 temp2;
	int offset1;
	int offset2;
	int index;

	int M2 = 9;
	int M1 = M - M2;
	int N = (int)pow(2, M);
	int N1 = (int)pow(2, M1);
	int N2 = (int)pow(2, M2);

	status = ippsFFTInitAlloc_C_32sc(&pFFTSpec1, M1, IPP_FFT_DIV_INV_BY_N, ippAlgHintAccurate);
	status = ippsFFTInitAlloc_C_32sc(&pFFTSpec2, M2, IPP_FFT_DIV_INV_BY_N, ippAlgHintAccurate);

	status = ippsFFTGetBufSize_C_32sc(pFFTSpec1, &bufferSize);
	buffer1 = new Ipp8u[bufferSize];
	status = ippsFFTGetBufSize_C_32sc(pFFTSpec2, &bufferSize);
	buffer2 = new Ipp8u[bufferSize];

	Ipp32sc * data1 = new Ipp32sc[N];
	Ipp32sc * data2 = new Ipp32sc[N];
	Ipp32sc * temp;
	// Assume N2 > N1 
	Ipp32sc * source = new Ipp32sc[N2];

	Ipp64sc * twiddle = new Ipp64sc[N];

	// Generate twiddle factors
	double scale = pow(2,31) - 1;
	double alpha = 2 * cos (2 * pi / N);
	double yn;
	double yn1 = cos (2 * pi / N); 
	double yn2 = cos (4 * pi / N); 

	for (int i = 0; i < N; i++)
	{
		yn = alpha * yn1 - yn2;
		yn2 = yn1;
		yn1 = yn;
		twiddle[i].re = (Ipp64s)(floor(scale * yn + 0.5));
	}
	for (int i = 0; i < N; i++)
	{
		int index =  i + N / 4;
		if (index >= N)
			index -= N;
		twiddle[i].im = twiddle[index].re;
	}

	// Generate test data
	double f = 10;
	alpha = 2 * cos (2 * pi / N * f);
	yn1 = cos (2 * pi / N * f); 
	yn2 = cos (4 * pi / N * f); 

	for (int i = 0; i < N; i++)
	{
		yn = alpha * yn1 - yn2;
		yn2 = yn1;
		yn1 = yn;
		data1[i].re = (Ipp32s)floor(500 * yn + 0.5);
		data1[i].im = 0;
	}

	// Start of Large FFT
	button.SetWindowTextW(L"1. step");

	// First stage
	temp = data2;
	for (int m1 = 0; m1 < N1; m1++)
	{
		index = m1;
		for (int m2 = 0; m2 < N2; m2++)
		{
			source[m2] = data1[index];
			index += N1;
		}
		status = ippsFFTFwd_CToC_32sc_Sfs(source, temp, pFFTSpec2, 1, buffer2);
		temp += N2;
	}

	button.SetWindowTextW(L"Twiddle factor step");

	// Twiddle factor multiplication
	offset1 = 0;
	for (int m1 = 0; m1 < N1; m1++)
	{
		offset2 = 0;
		for (int k2 = 0; k2 < N2; k2++)
		{
			temp1 = data2[offset1].re * twiddle[offset2].re;
			temp1 -= data2[offset1].im * twiddle[offset2].im;
			temp2 = data2[offset1].re * twiddle[offset2].im;
			temp2 += data2[offset1].im * twiddle[offset2].re;
			data2[offset1].re = (Ipp32s)(temp1 >> 31);
			data2[offset1].im = (Ipp32s)(temp2 >> 31);
			offset1++;
			offset2 += m1;
		}
	}

	button.SetWindowTextW(L"2. step");

	//Second stage
	temp = data1;
	for (int m2 = 0; m2 < N2; m2++)
	{
		index = m2;
		for (int m1 = 0; m1 < N1; m1++)
		{
			source[m1] = data2[index];
			index += N2;
		}
		status = ippsFFTFwd_CToC_32sc_Sfs(source, temp, pFFTSpec1, 1, buffer1);
		temp += N1;
	}

	//double sum = 0;
	//double tempp;
	//double peak = 0;
	//for (int i = 0; i < N; i++)
	//{
	//	if (i != 5120 && i != 519679)
	//	{
	//		tempp = pow(data1[i].re, 2) + pow(data1[i].im, 2);
	//		sum += tempp;
	//		if (tempp > peak)
	//			peak = tempp;
	//	}
	//}

	//sum = pow(sum / (N-2), 0.5);
	//double sn = data1[512 * (int)f].re / sum;
	//peak = pow(peak, 0.5);

	status = ippsFFTFree_C_32sc(pFFTSpec1);
	status = ippsFFTFree_C_32sc(pFFTSpec2);
	delete [] data1;
	delete [] data2;
	delete [] source;
	delete [] buffer1;
	delete [] buffer2;
	delete [] twiddle;
}