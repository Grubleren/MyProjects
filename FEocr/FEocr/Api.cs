using System;
using System.IO;

namespace JH.Applications
{
    public partial class Form1
    {
        public void LpFiltering(Complex[][] iconSpectrum)
        {
            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    iconSpectrum[k][m].re *= hanning[k][m];
                    iconSpectrum[k][m].im *= hanning[k][m];
                }
        }

        public Complex[][] Upsampling(double[,] icon)
        {
            int shift = 0;
            Complex[][] largeIcon = new Complex[N][];

            for (int i = 0; i < N; i++)
                largeIcon[i] = new Complex[N];

            for (int i = 0; i < icon.GetLength(0); i++)
                for (int j = 0; j < icon.GetLength(1); j++)
                {
                    largeIcon[upFactor * (i + shift)][upFactor * (j + shift)].re = icon[i, j];
                    largeIcon[upFactor * (i + shift)][upFactor * (j + shift)].im = 0;
                }
            return largeIcon;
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

        private int[] GetCharacterBreaks(double[] lineSum, out int count)
        {
            int[] characterBreaks = new int[300];
            double clipLevel = 2;
            int state = 0;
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
                for (int l = 2; l < line.GetLength(0) - 3; l++)
                {
                    lineSums[j] += 255 - line[l, j];
                }
                lineSums[j] /= line.GetLength(0);
            }

            return lineSums;

        }

        void CleanIcon(double[,] icon)
        {
            int width = icon.GetLength(1);
            int height = iconMaxHeight;
            double[] lineSum = new double[height];

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                    lineSum[i] += icon[i, j];
            }

            int refLine = 0;
            int state = 0;
            for (int i = 0; i < 5; i++)
            {
                switch (state)
                {
                    case 0:
                        if (lineSum[i] != 0)
                        {
                            refLine = i;
                            state = 1;
                        }
                        break;
                    case 1:
                        if (lineSum[i] == 0)
                        {
                            for (int k = refLine; k < i; k++)
                                for (int m = 0; m < width; m++)
                                    icon[k, m] = 0;
                            state = 2;
                        }
                        break;
                    case 2:
                        break;
                }
            }
            state = 0;
            for (int i = 12; i < height; i++)
            {
                switch (state)
                {
                    case 0:
                        if (lineSum[i] == 0)
                        {
                            for (int k = i+1; k < height; k++)
                                for (int m = 0; m < width; m++)
                                    icon[k, m] = 0;
                            state = 1;
                        }
                        break;
                    case 1:
                        break;
                }
            }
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
            while (k < nextIcon && diff < 19)
            {
                dif = Compare(iconSet[k], icon);
                if (dif > diff)
                {
                    diff = dif;
                    m = k;
                }
                k++;
            }
            found = diff >= 19;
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

            LpFiltering(H);
            fft2D.FftInverse(H, h);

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

        int[] GetLineBreaks(BinaryReader reader, out int nLines)
        {
            int[] lineSum = new int[totalHeight];

            int[] lineBreaks = new int[2000];

            for (int i = 0; i < totalHeight; i++)
            {
                int sum = 0;
                for (int j = 0; j < totalWidth; j++)
                {
                    byte b = reader.ReadByte();
                    sum += 255 - b;// > 100 ? 1 : 0;
                }
                lineSum[i] = sum;
            }

            int startSample = 9;
            int k = startSample;
            nLines = 0;

            while (k < lineSum.Length - 15)
            {
                int min = int.MaxValue;
                int minindex = 0;
                for (int j = k - 5; j < k + 6; j++)
                {
                    int mx = Math.Max(lineSum[j], lineSum[j + 15]);
                    if (mx < min)
                    {
                        min = mx;
                        minindex = j;
                    }
                }
                lineBreaks[nLines] = minindex + 1;
                k = lineBreaks[nLines] + 14;
                nLines++;
            }
            return lineBreaks;
        }

        bool Allwhite(byte[,] line)
        {
            for (int i = 0; i < line.GetLength(0); i++)
                for (int j = 0; j < line.GetLength(1); j++)
                    if (line[i, j] != 255)
                        return false;

                    return true;
        }
    }
}
