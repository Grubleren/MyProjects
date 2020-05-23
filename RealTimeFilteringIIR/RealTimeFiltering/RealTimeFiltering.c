#include <windows.h>
#include <math.h>
#include "resource.h"
#include "stdio.h"
#include "Filtering.h"
#include "FileOpen.h"

BOOL CALLBACK DlgProc (HWND, UINT, WPARAM, LPARAM) ;

int WINAPI WinMain (HINSTANCE hInstance, HINSTANCE hPrevInstance, PSTR szCmdLine, int iCmdShow)
{
	DialogBoxParamW(hInstance, TEXT ("IIRfiltering"), NULL, (DLGPROC)DlgProc, (LPARAM)hInstance);
	return 0 ;
}

BOOL CALLBACK DlgProc(HWND hwnd, UINT message, WPARAM wParam, LPARAM lParam)
{
	static BOOL         isRecording;
	static HWAVEIN      hWaveIn;
	static HWAVEOUT     hWaveOut;
	static PBYTE        pBufferIn1, pBufferIn2, pBufferOut1, pBufferOut2;
	static PWAVEHDR     pWaveHdrIn1, pWaveHdrIn2, pWaveHdrOut1, pWaveHdrOut2, pWaveHdrTmp;
	static WAVEFORMATEX waveform;

	HICON hIcon;
	static HICON hIconIn;
	static HICON hIconOut;

	int bufferLength = 1000;


	switch (message)
	{
	case WM_INITDIALOG:		// Load and set the dialog icon

		hIcon = LoadIcon((HINSTANCE)lParam, MAKEINTRESOURCE(IDI_ICON));
		SendMessage(hwnd, WM_SETICON, 0, (LPARAM)hIcon);
		hIconIn = LoadIcon((HINSTANCE)lParam, MAKEINTRESOURCE(IDI_OVERLOAD));
		hIconOut = LoadIcon((HINSTANCE)lParam, MAKEINTRESOURCE(IDI_OVERLOAD));

		// Allocate memory for wave headers

		pWaveHdrIn1 = malloc(sizeof (WAVEHDR));
		pWaveHdrIn2 = malloc(sizeof (WAVEHDR));
		pWaveHdrOut1 = malloc(sizeof (WAVEHDR));
		pWaveHdrOut2 = malloc(sizeof (WAVEHDR));

		// Allocate memory for the buffers

		pBufferIn1 = malloc(bufferLength * 2);
		pBufferIn2 = malloc(bufferLength * 2);
		pBufferOut1 = malloc(bufferLength * 2);
		pBufferOut2 = malloc(bufferLength * 2);

		short* inputBuffer;
		short* outputBuffer;

		// Open waveform audio for input

		waveform.wFormatTag = WAVE_FORMAT_PCM;
		waveform.nChannels = 1;
		waveform.nSamplesPerSec = 48000;
		waveform.nAvgBytesPerSec = 96000;
		waveform.nBlockAlign = 2;
		waveform.wBitsPerSample = 16;
		waveform.cbSize = 0;

		waveInOpen(&hWaveIn, WAVE_MAPPER, &waveform, (DWORD_PTR)hwnd, 0, CALLBACK_WINDOW);

		// Set up headers and prepare them

		pWaveHdrIn1->lpData = pBufferIn1;
		pWaveHdrIn1->dwBufferLength = bufferLength * 2;
		pWaveHdrIn1->dwBytesRecorded = 0;
		pWaveHdrIn1->dwUser = 0;
		pWaveHdrIn1->dwFlags = 0;
		pWaveHdrIn1->dwLoops = 1;
		pWaveHdrIn1->lpNext = NULL;
		pWaveHdrIn1->reserved = 0;

		pWaveHdrIn2->lpData = pBufferIn2;
		pWaveHdrIn2->dwBufferLength = bufferLength * 2;
		pWaveHdrIn2->dwBytesRecorded = 0;
		pWaveHdrIn2->dwUser = 0;
		pWaveHdrIn2->dwFlags = 0;
		pWaveHdrIn2->dwLoops = 1;
		pWaveHdrIn2->lpNext = NULL;
		pWaveHdrIn2->reserved = 0;

	int result =	waveInPrepareHeader(hWaveIn, pWaveHdrIn1, sizeof (WAVEHDR));
		waveInPrepareHeader(hWaveIn, pWaveHdrIn2, sizeof (WAVEHDR));

		// Open waveform audio for output

		waveform.wFormatTag = WAVE_FORMAT_PCM;
		waveform.nChannels = 1;
		waveform.nSamplesPerSec = 48000;
		waveform.nAvgBytesPerSec = 96000;
		waveform.nBlockAlign = 2;
		waveform.wBitsPerSample = 16;
		waveform.cbSize = 0;

		waveOutOpen(&hWaveOut, WAVE_MAPPER, &waveform, (DWORD_PTR)hwnd, 0, CALLBACK_WINDOW);

		return TRUE;

	case WM_COMMAND:
		switch (LOWORD(wParam))
		{
		case IDC_RECORD_END:	// "End" push button pressed

			isRecording = FALSE;

			waveInReset(hWaveIn);
			waveOutReset(hWaveOut);

			SendMessage(hwnd, WM_SYSCOMMAND, SC_CLOSE, 0L);

			return TRUE;
		}
		break;
		case MM_WIM_OPEN:		// Wave input opened

			// Enable buttons and load overload icons into buttons

			EnableWindow(GetDlgItem(hwnd, IDC_RECORD_END), TRUE);
			SetFocus(GetDlgItem(hwnd, IDC_RECORD_END));

			// Add the input buffers

			waveInAddBuffer(hWaveIn, pWaveHdrIn1, sizeof (WAVEHDR));
			waveInAddBuffer(hWaveIn, pWaveHdrIn2, sizeof (WAVEHDR));

			// Begin sampling

			isRecording = TRUE;
			waveInStart(hWaveIn);

			return TRUE;

		case MM_WOM_OPEN:		// Wave output opened

			// Set up headers and prepare them

			pWaveHdrOut1->lpData = pBufferOut1;
			pWaveHdrOut1->dwBufferLength = bufferLength * 2;
			pWaveHdrOut1->dwBytesRecorded = 0;
			pWaveHdrOut1->dwUser = 0;
			pWaveHdrOut1->dwFlags = WHDR_BEGINLOOP | WHDR_ENDLOOP;
			pWaveHdrOut1->dwLoops = 1;
			pWaveHdrOut1->lpNext = NULL;
			pWaveHdrOut1->reserved = 0;

			pWaveHdrOut2->lpData = pBufferOut2;
			pWaveHdrOut2->dwBufferLength = bufferLength * 2;
			pWaveHdrOut2->dwBytesRecorded = 0;
			pWaveHdrOut2->dwUser = 0;
			pWaveHdrOut2->dwFlags = WHDR_BEGINLOOP | WHDR_ENDLOOP;
			pWaveHdrOut2->dwLoops = 1;
			pWaveHdrOut2->lpNext = NULL;
			pWaveHdrOut2->reserved = 0;

			pWaveHdrTmp = pWaveHdrOut1;

			// Prepare output

			waveOutPrepareHeader(hWaveOut, pWaveHdrOut1, sizeof (WAVEHDR));
			waveOutPrepareHeader(hWaveOut, pWaveHdrOut2, sizeof (WAVEHDR));

			return TRUE;

		case MM_WIM_DATA:		// Wave input data available

			ShowWindow(GetDlgItem(hwnd, IDC_OVERLOAD_IN), FALSE);
			ShowWindow(GetDlgItem(hwnd, IDC_OVERLOAD_OUT), FALSE);

			// Get the input and output buffers

			inputBuffer = (short*)((PWAVEHDR)lParam)->lpData;
			outputBuffer = (short*)pWaveHdrTmp->lpData;


			// Filter the data

//			Filtering(inputBuffer, outputBuffer, bufferLength);

			waveInAddBuffer(hWaveIn, (PWAVEHDR)lParam, sizeof (WAVEHDR));

//			waveOutWrite(hWaveOut, pWaveHdrTmp, sizeof (WAVEHDR));

			pWaveHdrTmp = pWaveHdrTmp == pWaveHdrOut1 ? pWaveHdrOut2 : pWaveHdrOut1;

			return TRUE;

		case MM_WIM_CLOSE:		// Wave input closed

			// Free the buffer memory

			free(pBufferIn1);
			free(pBufferIn2);
			free(pBufferOut1);
			free(pBufferOut2);

			// Close dialog

			SendMessage(hwnd, WM_SYSCOMMAND, SC_CLOSE, 0L);

			return TRUE;

		case WM_SYSCOMMAND:
			switch (LOWORD(wParam))
			{
			case SC_CLOSE:		// Application closed

				// Reset input and output

				waveInReset(hWaveIn);
				waveOutReset(hWaveOut);

				// Free the headers

				free(pWaveHdrIn1);
				free(pWaveHdrIn2);
				free(pWaveHdrOut1);
				free(pWaveHdrOut2);

				EndDialog(hwnd, 0);
				return TRUE;
			}
			break;
		}
		return FALSE;
	}
	
