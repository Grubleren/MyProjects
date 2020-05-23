#include "math.h"
#include "stdio.h"
#include "string.h"
#include "multishaken.h"
#include "fft.h"

void ReadImage(int ImageNo, UINT16 *Buffer) {
	char FileName[255];
	FILE *fp;

	sprintf(FileName, "Raw%d.raw", ImageNo);
	fp = fopen(FileName, "rb");
	fread(Buffer, 2, kImageWidth * kImageHeight, fp);
	fclose(fp);
}

void GetLine(int Line, dir Direction, int LineLength, UINT16 *Buf, complex *ImageLine) {
	int i, Start, Increment;
	UINT16	*InBuf;

	switch(Direction) {
	case h:
		Start = Line * kImageWidth + 1;
		Increment = 2;
	break;
	case v:
		Start = Line + 1;
		Increment = 2 * kImageWidth;
	break;
	}
	InBuf = Buf + Start;
	for (i = 0; i < LineLength; i++) {
		ImageLine[i].real = *InBuf;
		InBuf += Increment;
	}
}

void CalcCrosAuto(dir Direction, int Step, int NoLines, int LineLength, UINT16 *InputBuf, UINT16 *OutputBuf, complex *CrossSpectrum, complex *AutoSpectrum) {
	int i, j;
	complex Cross, Temp, *InputLine, *OutputLine, *InputSpectrum, *OutputSpectrum;
	
	InputLine = new complex [LineLength];
	OutputLine = new complex [LineLength];
	InputSpectrum = new complex [LineLength];
	OutputSpectrum = new complex [LineLength];

	for (i = 0; i < LineLength; i++) {
		InputLine[i].imag = 0;
		OutputLine[i].imag = 0;
		CrossSpectrum[i].real = 0;
		CrossSpectrum[i].imag = 0;
		AutoSpectrum[i].real = 0;
		AutoSpectrum[i].imag = 0;
	}
	for (j = 0; j < NoLines; j++) {
		printf("%d\n", j);
		GetLine(j * Step, Direction, LineLength, InputBuf, InputLine);
		GetLine(j * Step, Direction, LineLength, OutputBuf, OutputLine);
		fft(InputLine, InputSpectrum, LineLength);
		fft(OutputLine, OutputSpectrum, LineLength);
		for (i = 0; i < LineLength; i++) {
			Temp.real = InputSpectrum[i].real;
			Temp.imag = -InputSpectrum[i].imag;
			Cross = Temp * OutputSpectrum[i];
			CrossSpectrum[i] = CrossSpectrum[i] + Cross;
			Cross = Temp * InputSpectrum[i];
			AutoSpectrum[i] = AutoSpectrum[i] + Cross;
		}
	}


}

void CalcFrequencyResponse(int LineLength, complex *CrossSpectrum, complex *AutoSpectrum, complex *FrequencyResponse) {
	int i;

	for (i = 0; i < LineLength; i++) {
		FrequencyResponse[i].real = CrossSpectrum[i].real / AutoSpectrum[i].real;
		FrequencyResponse[i].imag = CrossSpectrum[i].imag / AutoSpectrum[i].real;
	}
}

void CalcAmplitudePhase(int LineLength, complex *FrequencyResponse, complex *AmplitudePhase) {
	int i;
	double Angle;
	
	for (i = 0; i < LineLength; i++) {
		Angle = atan(FrequencyResponse[i].imag / FrequencyResponse[i].real);
		if (FrequencyResponse[i].real < 0) {
			if (FrequencyResponse[i].imag < 0)
				Angle -= pi;
			else
				Angle += pi;
			
		}
	AmplitudePhase[i].real = sqrt(pow(FrequencyResponse[i].real, 2) + pow(FrequencyResponse[i].imag, 2));
	AmplitudePhase[i].imag = Angle;
	}
}

void main() {
	const int kImageNo = 1;
	const dir kDirection = h;
	const int kStep = 20;
	const int kNoLines = 100;
	const int kLineLength = 1024;
	unsigned short	*InputBuf, *OutputBuf;
	complex			*CrossSpectrum;
	complex			*AutoSpectrum;
	complex			*FrequencyResponse;
	complex			*AmplitudePhase;
	FILE			*fp;
	int				i;

	InputBuf = new UINT16 [kImageWidth * kImageHeight];
	OutputBuf = new UINT16 [kImageWidth * kImageHeight];
	CrossSpectrum = new complex [kLineLength];
	AutoSpectrum = new complex [kLineLength];
	FrequencyResponse = new complex [kLineLength];
	AmplitudePhase = new complex [kLineLength];
	ReadImage(0, InputBuf);
	ReadImage(kImageNo, OutputBuf);
	CalcCrosAuto(kDirection, kStep, kNoLines, kLineLength, InputBuf, OutputBuf, CrossSpectrum, AutoSpectrum);
	CalcFrequencyResponse(kLineLength, CrossSpectrum, AutoSpectrum, FrequencyResponse);
	CalcAmplitudePhase(kLineLength, FrequencyResponse, AmplitudePhase);
	fp = fopen("AmplitudePhase.txt", "w");
	for (i = 0; i < kLineLength / 2; i++)
		fprintf(fp, "%d\t%d\n", (int)(100 * AmplitudePhase[i].real), (int)(180 * AmplitudePhase[i].imag / pi));
	fclose(fp);
}