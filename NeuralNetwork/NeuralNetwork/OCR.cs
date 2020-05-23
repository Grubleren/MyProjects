using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int iconMaxHeight = 16;
        int iconMaxWidth = 13;
        int totalWidth = 288;
        int totalHeight;
        byte[,] line;
        FileStream base64ImgStream;
        double[,] icon;
        AutoResetEvent wait = new AutoResetEvent(false);
        AutoResetEvent waitData = new AutoResetEvent(false);
        AutoResetEvent waitBitmap = new AutoResetEvent(false);
        bool running;

        int chrImgSize;
        double[][] chrImg;
        string chrImgPath;
        int nIcons;
        int activeIcon;

        string savedIcons = "h+ABgKI4fkmpn-CHzyEcDPOw/MJQG8i69ovsYlL3eXruaURFqS0bWNdj51V2t7TZx";

        void RunOCR()
        {
            size = 18;
            chrImgSize = 16;
            nSources = size * size;
            nLayer = 3;
            nRow = 32;
            nResults = 2;
            nIcons = 65;
            activeIcon = 1;
            chrImgPath = "../../../Icons.dat";
            base64ImgStream = new FileStream("c:/users/jhee/FE/hackeropgave_width288_height14400.raw", FileMode.Open, FileAccess.Read);

            ReadTrainingChrImg();

            AllocateNN();
            InitNN();

            {
                LearnNN(100, LearnVectorOCR);

                TestOCR();
            }
        }

        void ReadTrainingChrImg()
        {
            FileStream stream = new FileStream(chrImgPath, FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            chrImg = new double[nIcons][];

            for (int i = 0; i < nIcons; i++)
            {
                chrImg[i] = new double[chrImgSize * chrImgSize];
            }
            for (int i = 0; i < nIcons; i++)
            {
                int index = i;// Ascii2Base64order(savedIcons[i]);
                for (int j = 0; j < chrImg[i].Length; j++)
                    chrImg[index][j] = reader.ReadDouble()>5 ?256:0;
            }
            reader.Close();
        }

        int Ascii2Base64order(char c)
        {
            int index=(int)c;
            if (index >= 65 && index < 65 + 26) // A..Z
                index -= 65;
            else if (index >= 97 && index < 97 + 26) // a..z
                index -= 97-26;
            else if (index >= 48 && index < 58) // 0..9
                index += 4;
            else if (index == 43) // +
                index = 62;
            else if (index == 45) // -
                index = 63;
            else // /
                index = 64;
            return index;
        }

        char Base642Ascii(int index)
        {
            char c = ' ';
            if (index < 26) // A..Z
                c = (char)(index + 65);
            else if (index < 52) // a..z
                c = (char)(index - 26 + 97);
            else if (index >= 52 && index < 62) // 0..9
                c = (char)(index - 4);
            else if (index == 62) // +
                c = (char)43;
            else if (index == 63) // -
                c = (char)45;
            else // /
                c = (char)47;

            return c;

        }

        private void TestOCR()
        {
            FileStream outStream = new FileStream("C:/users/jhee/ocroutput.txt", FileMode.Create, FileAccess.Write);
            BinaryReader reader = new BinaryReader(base64ImgStream);
            totalHeight = (int)(base64ImgStream.Length / totalWidth);
            running = true;
            Thread thread = new Thread(new ThreadStart(GenerateTestData));
            thread.Start();
            bitmap = new Bitmap(16,16);

            for (int k = 0; k < 10000; k++)
            {
                waitData.WaitOne();

                for (int i = 0; i < 16; i++)
                    for (int j = 0; j < 16; j++)
                    {
                        sources[size * i + j].output = icon[i, j] / 256;
                        bitmap.SetPixel(j,i, Color.FromArgb((int)icon[i,j],(int)icon[i,j],(int)icon[i,j]));
                    }
                //Invalidate();
                //waitBitmap.WaitOne();
                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();

                int found = 0;
                double max = double.MinValue;
                for (int i = 0; i < terminal.nW; i++)
                {
                    if (terminal.Y[i] > max)
                    {
                        max = terminal.Y[i];
                        found = i;
                    }
                }
                char result = ' ';
                if (found == 0)
                    result = savedIcons[activeIcon];

//                Console.Write("{0} {1,8:0.000}", result, max);

//                Console.WriteLine();
                outStream.WriteByte((byte)result);
                wait.Set();
            }
            running = false;
            wait.Set();
            reader.BaseStream.Position = 0;
            Console.WriteLine();
            outStream.Close();
        }

        private void GenerateTestData()
        {
            BinaryReader reader = new BinaryReader(base64ImgStream);
            totalHeight = (int)(base64ImgStream.Length / totalWidth);

            int[] lineBreaks;
            int nLines;
            int nCharacters;
            int[] characterBreaks;
            int linePosition;

            lineBreaks = GetLineBreaks(reader, out nLines);
            for (int nLine = 0; nLine < nLines&&running; nLine++)
            {
                linePosition = lineBreaks[nLine];
                int lineHeight = 16;

                base64ImgStream.Seek(linePosition * totalWidth, SeekOrigin.Begin);
                line = GetLine(reader, lineHeight);
                double[] lineSums = GetLineSums(line);

                characterBreaks = GetCharacterBreaks(lineSums, out nCharacters);

                int charPosition;
                int charWidth;
                int count = 0;

                while (count < nCharacters && running)
                {
                    charPosition = characterBreaks[count];
                    charWidth = characterBreaks[count + 1] - charPosition;
                    if (charWidth > iconMaxWidth)
                    {
                        charWidth = iconMaxWidth;
                    }
                    icon = GetIcon(line, charPosition, charWidth); // inverting
                    CleanIcon(icon);
                    waitData.Set();
                    wait.WaitOne();
                    count++;
                }
            }
          
        }

        int GenerateOCR()
        {
            int N =  (int)(2 * random.RandomDouble());
            N = N == 0? activeIcon:(int)(nIcons * random.RandomDouble());
            int Px = (int)((size - chrImgSize) * random.RandomDouble());
            int Py = (int)((size - chrImgSize) * random.RandomDouble());
            pixels = new double[size, size];

            CopyChrImg(N, Px, Py);

            return N;
        }

        void CopyChrImg(int N, int x, int y)
        {
            for (int i = 0; i < chrImgSize; i++)
                for (int j = 0; j < chrImgSize; j++)
                    pixels[y + j,x + i] = (chrImg[N][chrImgSize * i + j]);
        }


        private void LearnVectorOCR(bool testMode)
        {
            int N = GenerateOCR();

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    sources[size * i + j].output = pixels[i, j]/256;
                }


            terminal.SetExpected(N!=activeIcon?1:0);
        }


        private void button1_Click(object sender, EventArgs e)
        {
            waitBitmap.Set();
        }

    }
}
