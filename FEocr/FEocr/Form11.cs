using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;


namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int iconMaxHeight = 16;
        int iconMaxWidth = 13;
        int N;
        int totalWidth = 288;
        int totalHeight;
        Complex[][][] iconSet;
        int nextIcon = 0;
        Complex[][] h;
        Complex[][] H;
        AutoResetEvent wait = new AutoResetEvent(false);
        char[] characters = new char[64];
        int nGo;
        byte[,] line;
        FileStream fileStream;
        FFT2D fft2D;
        Hanning2D hanning2D;
        Complex[][] iconSpectrum;
        double[][] hanning;
        int upFactor;
        int M0;
        int M;
        bool skip;


        public Form1()
        {
            InitializeComponent();

            hanning2D = new Hanning2D();
            fft2D = new FFT2D();
            M0 = 4; // iconMaxHeight
            int Mupfactor = 2;
            upFactor = 1 << Mupfactor;
            M = M0 + Mupfactor+1;
            N = 1 << M;
            iconSpectrum = new Complex[N][];
            H = new Complex[N][];
            h = new Complex[N][];

            for (int i = 0; i < N; i++)
            {
                iconSpectrum[i] = new Complex[N];
                H[i] = new Complex[N];
                h[i] = new Complex[N];
            }
            hanning2D.Init(N, 16);
            hanning = hanning2D.hanning;
            fft2D.Init(M);
        }

        protected void onPaint(object sender, PaintEventArgs e)
        {
            switch (nGo)
            {
                case 1:
                    onPaint1(sender, e);
                    break;
                case 2:
                    onPaint2(sender, e);
                    break;
            }
        }

        protected void onPaint1(object sender, PaintEventArgs e)
        {
            if (line == null)
                return;

            int upFactor = 3;
            Graphics graphics = e.Graphics;
            Bitmap bitmap = new Bitmap(upFactor * line.GetLength(1), upFactor * line.GetLength(0));
            for (int i = 0; i < upFactor * line.GetLength(1); i++)
                for (int j = 0; j < upFactor * line.GetLength(0); j++)
                {
                    byte b = line[j / upFactor, i / upFactor];
                    bitmap.SetPixel(i, j, Color.FromArgb(b, b, b));
                }
            graphics.DrawImage(bitmap, 0, 0);

        }

        protected void onPaint2(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Bitmap bitmap = new Bitmap(N, N);

            Complex[][] temp = new Complex[N][];
            for (int i = 0; i < N; i++)
                temp[i] = new Complex[N];

            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                    temp[k][m] = iconSpectrum[k][m];

            LpFiltering(temp);
            Complex[][] sp = new Complex[N][];
            for (int i = 0; i < N; i++)
                sp[i] = new Complex[N];

            fft2D.FftInverse(temp, sp);
            //sp = h;

            double max = 0;
            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    double le = Math.Sqrt(Math.Pow(sp[k][m].re, 2) + Math.Pow(sp[k][m].im, 2));
                    if (le > max)
                        max = le;
                }

            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    int k1 = k + N / 2;
                    if (k1 >= N)
                        k1 -= N;
                    int m1 = m + N / 2;
                    if (m1 >= N)
                        m1 -= N;
                    double le = Math.Sqrt(Math.Pow(sp[k1][m1].re, 2) + Math.Pow(sp[k1][m1].im, 2));
                    byte b = (byte)(255 - le / max * 255);
                    bitmap.SetPixel(m, k, Color.FromArgb(b, b, b));
                }
            graphics.DrawImage(bitmap, 0, 0);

        }

        void Go1()
        {
            if (fileStream != null)
                return;
            fileStream = new FileStream("c:/users/jhee/FE/hackeropgave_width288_height14400.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fileStream);
            StreamWriter resultStream = new StreamWriter("c:/users/jhee/FE/ImageFormat.txt");
            totalHeight = (int)(fileStream.Length / totalWidth);

            iconSet = GenerateIconSet();

            int[] lineBreaks;
            int nLines;
            int nCharacters;
            int[] characterBreaks;
            int linePosition;

            lineBreaks = GetLineBreaks(reader, out nLines);

            for (int nLine = 0; nLine < nLines; nLine++)
            {
                linePosition = lineBreaks[nLine];
                int lineHeight = 16;

                fileStream.Seek(linePosition * totalWidth, SeekOrigin.Begin);
                line = GetLine(reader, lineHeight);
                double[] lineSums = GetLineSums(line);

                characterBreaks = GetCharacterBreaks(lineSums, out nCharacters);

                double diff = 0;
                int count = 0;
                bool found = false;
                int charPosition;
                int charWidth;
                while (count < nCharacters)
                {
                    charPosition = characterBreaks[count];
                    charWidth = characterBreaks[count + 1] - charPosition;
                    if (charWidth > iconMaxWidth)
                    {
                        charWidth = iconMaxWidth;
                    }
                    double[,] icon = GetIcon(line, charPosition, charWidth); // inverting
                    CleanIcon(icon);
                    Complex[][] largeIcon = Upsampling(icon);
                    fft2D.FftForward(largeIcon, iconSpectrum);
                    //////SaveIconSpectrum();
                    int index = 0;
                    int bestGuess = 0;
                    bestGuess = Recognize(iconSpectrum, out diff, out found, out index);
                    Compare(iconSet[bestGuess], iconSpectrum);
                    if (nLine % 10 == 0 && count == 0) Console.WriteLine("{0,4}    {1,4}    {2,4}    {3,4}    {4,5:f2}    {5,4}    {6,5}", nLine, count, index, bestGuess, diff, charPosition, found);
                    resultStream.WriteLine("{0,4}    {1,4}    {2,4}    {3,4}    {4,5:f2}    {5,4}    {6,5}", nLine, count, index, bestGuess, diff, charPosition, found);

                    //nGo = 2;
                    //label3.Invoke(new Action(() => label3.Text = nLine.ToString()));
                    //pictureBox1.Invalidate();
                    //wait.WaitOne();

                    count++;
                }
            }

            reader.Close();
            resultStream.Close();
        }

        void Go2()
        {
            if (fileStream != null)
                return;
            fileStream = new FileStream("c:/users/jhee/FE/hackeropgave_width288_height14400.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fileStream);
            StreamWriter resultStream = new StreamWriter("c:/users/jhee/FE/ImageFormat.txt");
            totalHeight = (int)(fileStream.Length / totalWidth);

            iconSet = GenerateIconSet();

            int[] lineBreaks;
            int nLines;
            int nCharacters;
            int[] characterBreaks;
            int linePosition;

            lineBreaks = GetLineBreaks(reader, out nLines);

            for (int nLine = 0; nLine < nLines; nLine++)
            {
                linePosition = lineBreaks[nLine];
                int lineHeight = 16;

                fileStream.Seek(linePosition * totalWidth, SeekOrigin.Begin);
                line = GetLine(reader, lineHeight);
                double[] lineSums = GetLineSums(line);

                characterBreaks = GetCharacterBreaks(lineSums, out nCharacters);

                double diff = 0;
                int count = 0;
                bool found = false;
                int charPosition;
                int charWidth;
                while (count < nCharacters)
                {
                    charPosition = characterBreaks[count];
                    charWidth = characterBreaks[count + 1] - charPosition;
                    if (charWidth > iconMaxWidth)
                    {
                        charWidth = iconMaxWidth;
                    }
                    double[,] icon = GetIcon(line, charPosition, charWidth); // inverting
                    CleanIcon(icon);
                    Complex[][] largeIcon = Upsampling(icon);
                    fft2D.FftForward(largeIcon, iconSpectrum);
                    //////SaveIconSpectrum();
                    int index = 0;
                    int bestGuess = 0;
                    bestGuess = Recognize(iconSpectrum, out diff, out found, out index);
                    Compare(iconSet[bestGuess], iconSpectrum);
                    //if (nLine % 10 == 0 && count == 0) 
                    Console.WriteLine("{0,4}    {1,4}    {2,4}    {3,4}    {4,5:f2}    {5,4}    {6,5}", nLine, count, index, bestGuess, diff, charPosition, found);
                    resultStream.WriteLine("{0,4}    {1,4}    {2,4}    {3,4}    {4,5:f2}    {5,4}    {6,5}", nLine, count, index, bestGuess, diff, charPosition, found);

                    //if (!found)
                    //{
                    //    nGo = 2;
                    //    label3.Invoke(new Action(() => label3.Text = nLine.ToString()));
                    //    pictureBox1.Invalidate();
                    //    wait.WaitOne();
                    //    Console.WriteLine("{0,4}    {1,4}",index, textBox1.Text);
                    //    textBox1.Invoke(new Action(() => textBox1.Text = ""));
                    //}

                    count++;
                }
            }
        }
        void Go3()
        {
            if (fileStream != null)
                return;
            fileStream = new FileStream("c:/users/jhee/FE/hackeropgave_width288_height14400.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fileStream);
            StreamReader finalCorr = new StreamReader("c:/users/jhee/FE/EleventhKorrektur.txt");
            StreamWriter finalCorrCorr = new StreamWriter(" ");
            totalHeight = (int)(fileStream.Length / totalWidth);

            iconSet = GenerateIconSet();

            int[] lineBreaks;
            int nLines;
            int linePosition;

            lineBreaks = GetLineBreaks(reader, out nLines);
            int index = 0;
            for (int nLine = 0; nLine < nLines; nLine++)
            {
                linePosition = lineBreaks[nLine];
                int lineHeight = 16;

                fileStream.Seek(linePosition * totalWidth, SeekOrigin.Begin);
                line = GetLine(reader, lineHeight);

                if (Allwhite(line))
                    continue;

                nGo = 1;
                label3.Invoke(new Action(() => label3.Text = nLine.ToString()));
                pictureBox1.Invalidate();
                if (!skip)
                {
                    string lineCor = finalCorr.ReadLine();
                    index += lineCor.Length;
                    textBox1.Invoke(new Action(() => { textBox1.Text = lineCor; label4.Text = index.ToString(); }));
                   // if (!(lineCor.Contains("A"))) goto next;
                }
                skip = false;
                wait.WaitOne();
            next:
                if (!skip)
                    finalCorrCorr.WriteLine(textBox1.Text);
                finalCorrCorr.Flush();

            }

            reader.Close();
            finalCorr.Close();
            finalCorrCorr.Close();
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            char[] base64 = new char[64];
            for (int i = 0; i < 26; i++)
                base64[i] = (char)(i + 65);
            for (int i = 0; i < 26; i++)
                base64[i + 26] = (char)(i + 65 + 32);
            for (int i = 0; i < 10; i++)
                base64[i + 52] = (char)(i + 48);
            base64[62] = '+';
            base64[63] = '/';

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go3));
            thread.Start();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go2));
            thread.Start();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            wait.Set();
        }

        protected void keyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13 && textBox1.Text !="")
                wait.Set();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            skip = true;
            wait.Set();
        }

    }
}