using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        Random random = new Random(1);
        double[] data;
        int noDataPoints;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            noDataPoints = 100;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double slope_2 = 0;
            int N = 1000;

            for (int n = 0; n < N; n++)
            {
                double sumX = 0;
                double sumY = 0;
                double sumXX = 0;
                double sumYY = 0;
                double sumXY = 0;
                data = new double[noDataPoints];
                for (int i = 0; i < data.Length; i++)
                {
                    for (int j = 0; j < 12; j++)
                    {
                        data[i] += (random.NextDouble() - 0.5)*10;
                    }
                    sumX += i;
                    sumY += data[i];
                    sumXX += i * i;
                    sumYY += data[i] * data[i];
                    sumXY += i * data[i];
                }

                double CM = data.Length * sumXX - sumX * sumX;
                double CN = data.Length * sumYY - sumY * sumY;
                double CP = data.Length * sumXY - sumX * sumY;

                double slope = CP / CM;
                slope_2 += slope * slope;    
            }

            label1.Text = string.Format("{0:e4}", Math.Sqrt(slope_2 / N)); 

        }
    }
}
