using System;

namespace JH.Applications
{
    public partial class Form1
    {
        Complex[][] largeIcon;
        Complex[][] iconSpectrum;
        Complex[][] complexIcon;
        double[][] hanning;
        int upFactor;
        int height;
        int width;
        int M0;
        int N0;
        public int N;
        int M;
        FFT fft;

        public void IconFiltering(int width, int height)
        {
            this.width = width;
            this.height = height;
            M0 = (int)(Math.Log(Math.Max(height, width)) / Math.Log(2) + 1);
            N0 = 1 << M0;
            int Mupfactor = 1;
            upFactor = 1 << Mupfactor;
            M = M0 + Mupfactor;
            N = 1 << M;
            largeIcon = new Complex[N][];
            iconSpectrum = new Complex[N][];
            complexIcon = new Complex[N][];
            for (int i = 0; i < N; i++)
            {
                largeIcon[i] = new Complex[N];
                iconSpectrum[i] = new Complex[N];
                complexIcon[i] = new Complex[N];
            }
        }

        public Complex[][] Filter(double[,] icon)
        {

            Upsampling(icon);
            Fourier(largeIcon);

            return iconSpectrum;
        }

        public void LpFiltering(Complex[][] iconSpectrum)
        {
            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    iconSpectrum[k][ m].re *= hanning[k][m];
                    iconSpectrum[k][ m].im *= hanning[k][m];
                }
        }

        public void Upsampling(double[,] icon)
        {
            int shift = 0;

            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    largeIcon[i][j] = new Complex(0, 0);
                    
                    for (int i = 0; i < width; i++)
                for (int j = 0; j < height; j++)
                {
                    largeIcon[upFactor * (i + shift)][upFactor * (j + shift)].re = icon[i, j];
                    largeIcon[upFactor * (i + shift)][upFactor * (j + shift)].im = 0;
                }
        }

        private int[] GetLineBreaks(int[] whiteLines, out int count)
        {
            int clipLevel = 10;
            count = 0;
            int[] lineBreaks = new int[3000];
            int state = 0;

            for (int j = 0; j < whiteLines.Length; j++)
            {
                switch (state)
                {
                    case 0:
                        if (whiteLines[j] >= clipLevel)
                        {
                            lineBreaks[count] = j;
                            count++;
                            state = 1;
                        }
                        break;
                    case 1:
                        if (whiteLines[j] < clipLevel)
                        {
                            state = 0;
                        }
                        break;
                }
            }
            lineBreaks[count] = whiteLines.Length - 1;
            return lineBreaks;

        }

        private int[] GetWhiteBlocks(BinaryReader reader)
        {
            int[] whiteLines = new int[totalHeight];
            for (int i = 0; i < totalHeight; i++)
            {
                int state = 0;
                for (int j = 0; j < totalWidth; j++)
                {
                    byte b = reader.ReadByte();
                    switch (state)
                    {
                        case 0:
                            if (b != 255)
                            {
                                whiteLines[i]++;
                                state = 1;
                            }
                            break;
                        case 1:
                            if (b == 255)
                                state = 0;
                            break;
                    }
                }
                whiteLines[i]++;

            }
            return whiteLines;
        }

        private void SaveIconSpectrum(Complex[][] iconSpectrum)
        {
            FileStream fs = new FileStream("c:/users/jhee/icon.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(fs);
            for (int i1 = 0; i1 < N; i1++)
                for (int j = 0; j < N; j++)
                {
                    writer.Write(iconSpectrum[i1][j].re);
                    writer.Write(iconSpectrum[i1][j].im);
                }
            writer.Close();
        }

        private int[] GetCharacterBreaks(double[] lineSum, out int count, out bool failure)
        {
            int[] characterBreaks = new int[300];
            double clipLevel = 2;
            int state = 0;
            failure = false;
            count = 0;

            for (int j = 0; j < lineSum.Length; j++)
            {
                switch (state)
                {
                    case 0:
                        if (lineSum[j] >= clipLevel)
                        {
                            characterBreaks[count] = j;
                            count++;
                            state = 1;
                        }
                        break;
                    case 1:
                        if (lineSum[j] < clipLevel)
                        {
                            state = 0;
                        }
                        break;
                }
            }
            if (count > 0)
                characterBreaks[count] = characterBreaks[count - 1] + 10;
            return characterBreaks;

        }

        private byte[,] GetLine(BinaryReader reader, int lineHeight)
        {
            byte[,] line = new byte[lineHeight, totalWidth];

            for (int l = 0; l < lineHeight; l++)
            {
                for (int j = 0; j < totalWidth; j++)
                {
                    byte b = reader.ReadByte();
                    line[l, j] = b;
                }
            }
            return line;
        }

        private double[] GetLineSums(byte[,] line)
        {
            double[] lineSums = new double[line.GetLength(1)];

            for (int j = 0; j < lineSums.Length; j++)
            {
                for (int l = 0; l < line.GetLength(0) - 2; l++)
                {
                    lineSums[j] += 255 - line[l, j];
                }
                lineSums[j] /= line.GetLength(0);
            }

            return lineSums;

        }

        double[,] GetIcon(byte[,] line, int position, int width)
        {
            int height = line.GetLength(0);
            double[,] icon = new double[16, 16];
            for (int i = 0; i < height; i++)
                for (int j = 0; j < width; j++)
                    icon[i, j] = 255 - line[i, position + j];
            return icon;
        }

        int Recognize(Complex[][] icon, out double diff, out bool found, out int x)
        {
            found = false;
            int k = 0;
            int m = 0;
            diff = 0;
            double dif;
            while (k < nextIcon)
            {
                dif = Compare(iconSet[k], icon);
                if (dif > diff)
                {
                    diff = dif;
                    m = k;
                }
                k++;
            }
            found = diff >= 18;
            if (!found)
            {
                CopyIcon(icon);
                x = nextIcon - 1;
            }
            else
                x = m;
            return m;
        }

        double Compare(Complex[][] reference, Complex[][] iconSpectrum)
        {
            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    H[k][m] = iconSpectrum[k][m] / reference[k][m];
                }

            filtering.LpFiltering(H);
            h = filtering.InvFourier(H);

            double max = 0;
            double sum = 0;
            int count = 0;
            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    double le = h[k][m].re * h[k][m].re + h[k][m].im * h[k][m].im;
                    if (le > max)
                    {
                        max = le;
                    }
                    sum += le;
                    count++;
                }

            double diff = Math.Sqrt(max / sum * count);

            return diff;
        }
        void CopyIcon(Complex[][] icon)
        {
            for (int i = 0; i < N; i++)
                for (int j = 0; j < N; j++)
                    iconSet[nextIcon][i][j] = icon[i][j];
            nextIcon++;
        }

        Complex[][][] GenerateIconSet()
        {
            Complex[][][] icons = new Complex[1164][][];
            for (int i = 0; i < 1164; i++)
            {
                icons[i] = new Complex[N][];
                for (int j = 0; j < N; j++)
                    icons[i][j] = new Complex[N];
            }
            return icons;
        }

    }
}
