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
        byte[] trainLabel = new byte[60000];
        byte[][] trainPixels = new byte[60000][];
        byte[] testLabel = new byte[10000];
        byte[][] testPixels = new byte[10000][];
        int nTest;
        bool waiting=true;
        int pIndex;
        void RunMNIST()
        {
            nSources = 28*28;
            nLayer = 2;
            nRow = 32;
            nResults = 10;
            nTest = 0;

            bitmap = new Bitmap(28, 28);
            LoadData();
            AllocateNN();
            InitNN();
                LearnNN(600, LearnVectorMNIST);
                TestMNIST();

        }

        private void TestMNIST()
        {

            int nError = 0;
            int nOk = 0;
            int nPass = 0;
            int nFail = 0;
            double limit = 0.7;
            bool print = false;
            int k = 0;

            for (k = 0; k < testLabel.Length; k++)
            {
                //if (testLabel[k] != 5)
                //    continue;
                for (int j = 0; j < nSources; j++)
                    sources[j].output = testPixels[k][j]/255.0;

                for (int i = 0; i < nLayer; i++)
                    for (int j = 0; j < nodes[i].Length; j++)
                    {
                        nodes[i][j].Process();
                    }
                terminal.Process();

                double max = int.MinValue;
                int maxIndex=0;
                for(int i=0; i< 10;i++)
                    if(terminal.Y[i] >max)
                    {
                        max = terminal.Y[i];
                        maxIndex = i;
                    }

                int found = maxIndex;
                if (max >=limit)
                    nPass++;
                if (max <limit)
                    nFail++;
                if (testLabel[k] == found&& max >=limit)
                    nOk++;
                if (testLabel[k] != found)
                    nError++;

                if (print)
                {
                    for (int i = 0; i < terminal.nW; i++)
                        Console.Write("{0,8:0.000}", terminal.Y[i]);

                    Console.Write("{0,8}{1,6}{2,6}{8,8}{3,6:0.00}{4,6:##}{5,6:##}{6,6:##}{7,6:##.0}", testLabel[k] == found, testLabel[k], found, max, 100.0 * nPass / k, 100.0 * nFail / k, 100.0 * nError / k, 100.0 * nOk / nPass, max > limit);

                    Console.WriteLine();
                }
                pIndex = k;
                //Invalidate();
                //while (waiting)
                //    Thread.Sleep(10);
                //waiting = true;
            }

            Console.Write("{0,6:0.00}{1,6:##}{2,6:##}{3,6:##.0}", 100.0 * nPass / k, 100.0 * nFail / k, 100.0 * nError / k, 100.0 * nOk / nPass);

            Console.WriteLine();
        }

        private void LearnVectorMNIST(bool testMode)
        {
            for (int j = 0; j < nSources; j++)
                sources[j].output = trainPixels[nTest][j]/255.0;


            terminal.SetExpected(trainLabel[nTest]);

            nTest++;
            if (nTest >= 60000)
                nTest = 0;
        }

        void LoadData()
        {
            for (int i = 0; i < 60000; i++)
                trainPixels[i] = new byte[28 * 28];
            for (int i = 0; i < 10000; i++)
                testPixels[i] = new byte[28 * 28];
            FileStream trainStreamLabels = new FileStream("../../../train-labels.idx1", FileMode.Open, FileAccess.Read);
            BinaryReader readertrainLabels = new BinaryReader(trainStreamLabels);
            FileStream trainStreamPixels = new FileStream("../../../train-images.idx3", FileMode.Open, FileAccess.Read);
            BinaryReader readertrainPixels = new BinaryReader(trainStreamPixels);
            FileStream testStreamLabels = new FileStream("../../../t10k-labels.idx1", FileMode.Open, FileAccess.Read);
            BinaryReader readertestLabels = new BinaryReader(testStreamLabels);
            FileStream testStreamPixels = new FileStream("../../../t10k-images.idx3", FileMode.Open, FileAccess.Read);
            BinaryReader readertestPixels = new BinaryReader(testStreamPixels);

            readertrainLabels.ReadInt32();
            readertrainLabels.ReadInt32();
            for (int i = 0; i < trainLabel.Length; i++)
                trainLabel[i] = readertrainLabels.ReadByte();

            readertrainPixels.ReadInt32();
            readertrainPixels.ReadInt32();
            readertrainPixels.ReadInt32();
            readertrainPixels.ReadInt32();
            for (int i = 0; i < trainPixels.Length; i++)
                for (int j = 0; j < trainPixels[0].Length; j++)
                    trainPixels[i][j] = readertrainPixels.ReadByte();

            readertestLabels.ReadInt32();
            readertestLabels.ReadInt32();
            for (int i = 0; i < testLabel.Length; i++)
                testLabel[i] = readertestLabels.ReadByte();

            readertestPixels.ReadInt32();
            readertestPixels.ReadInt32();
            readertestPixels.ReadInt32();
            readertestPixels.ReadInt32();
            for (int i = 0; i < testPixels.Length; i++)
                for (int j = 0; j < testPixels[0].Length; j++)
                    testPixels[i][j] = readertestPixels.ReadByte();

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            if (bitmap == null|| sources==null)
                return;
            for (int i = 0; i < 28; i++)
                for (int j = 0; j < 28; j++)
                {
                    int c =(int)testPixels[pIndex][28 * i + j];
                    bitmap.SetPixel(j, i, Color.FromArgb(255,c,c,c));
                }
            graphics.DrawImage(bitmap, 200, 200);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            waiting = false;
        }

    }
}
