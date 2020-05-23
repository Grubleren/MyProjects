using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemoveWhiteLines
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream inputStream = new FileStream("c:/users/jhee/FE/hackeropgave_width288_height14400.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(inputStream);
            FileStream outputStream = new FileStream("c:/users/jhee/FE/hackeropgave_width288_height14400_nowhite.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(outputStream);
            int width = 288;
            long size = inputStream.Length / width;
            byte[] line = new byte[width];
            int length = 5;
            int[] delayLine = new int[length];
            int[] lineSum = new int[size];
            int oldest = 0;
            int newest = length-1;

            for (int i = 0; i < size; i++)
            {
                int sum = 0;
                for (int j = 0; j < width; j++)
                {
                    line[j] = reader.ReadByte();
                    sum += 255 - line[j];
                }
                if (i > 0)
                    lineSum[i] = lineSum[i - 1] - delayLine[oldest] + sum;
                oldest++; oldest = oldest > length - 1 ? oldest - length : oldest;
                newest = oldest - 1; newest = newest < 0 ? newest + length : newest;
                delayLine[newest] = sum;
                if (sum != 0)
                {
                    for (int j = 0; j < width; j++)
                    {
                        writer.Write(line[j]);
                    }
                }
            }
            reader.Close();
            writer.Close();
        }
    }
}
