using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BK.Platform.Data;

namespace ISO9614_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i0 = 0; i0 < 1; i0++)
            {
                label1.Text = "";

                int length = 2401;
                int noFrequencies = 27;
                double[][] data = new double[length][];
                for (int i = 0; i < length; i++)
                {
                    data[i] = new double[noFrequencies];
                }

                int M = 10;
                int Q = 2;
                double[] spectrumDose = new double[noFrequencies];
                double[] spectrumDoseSum = new double[noFrequencies];
                double[] spectrumDoseSquareSum = new double[noFrequencies];
                double[] FS = new double[noFrequencies];

                label1.Text = "Start";

                int count = 0;

                while (Q <= 240)
                {
                    for (int j = 0; j < 27; j++)
                    {
                        data[count][j] = DB100.FromdB100((short)(9000 + 2000 * 0.5));
                    }

                    if (count == Q * M)
                    {
                        for (int m = 0; m < M; m++)
                        {
                            for (int q = 0; q < Q; q++)
                            {
                                for (int j = 0; j < noFrequencies; j++)
                                    spectrumDose[j] += data[q + Q * m][j];
                            }

                            for (int j = 0; j < noFrequencies; j++)
                            {
                                double avg = spectrumDose[j] / Q;
                                spectrumDoseSum[j] += avg;
                                spectrumDoseSquareSum[j] += avg * avg;
                                spectrumDose[j] = 0;
                            }
                        }

                        for (int j = 0; j < noFrequencies; j++)
                        {
                            double my = spectrumDoseSum[j] / M;
                            FS[j] = 1.0 / my * Math.Sqrt(1.0 / (M - 1) * (spectrumDoseSquareSum[j] - M * my * my));
                            spectrumDoseSum[j] = 0;
                            spectrumDoseSquareSum[j] = 0;
                        }
                        Q++;
                    }
                    count++;
                }
                label1.Text = "End";
            }
        }
    }
}