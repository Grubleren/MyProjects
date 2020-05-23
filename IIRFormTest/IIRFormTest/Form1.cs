using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace IIRFormTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            IntegerVersion();
            //FloatVersion();
        }

        private void IntegerVersion()
        {
            int y = 0;
            int x = 100000;
            int a1 = -(int)((1 - 2.0 / 12000) * Math.Pow(2, 30));
            int a2 = 0;
            int b0 = (int)(1.0/*2.0 / 12000*/ * Math.Pow(2, 30));
            int b1 = 0;
            int b2 = 0;
            int w = 0;
            int w_1 = 0;
            int w_2 = 0;

            for (int i = 0; i < 480000; i++)
            {
                w = x - (int)(((long)a1 * w_1) >> 32) - (int)(((long)a2 * w_2) >> 32);
                w <<= 1;
                y = (int)(((long)b0 * w) >> 32) + (int)(((long)b1 * w_1) >> 32) + (int)(((long)b2 * w_2) >> 32);
                w_2 = w_1;
                w_1 = w;
            }

            y = 0;
            //w = 0;
            //w_1 = 0;
            //w_2 = 0;
            //for (int i = 0; i < 10000; i++)
            //{
            //    w = x + w_1;
            //    w_1 = -(int)(((long)a1 * y) >> 32) + (int)(((long)b1 * x) >> 32) + w_2;
            //    w_2 = -(int)(((long)a2 * y) >> 32) + (int)(((long)b2 * x) >> 32);
            //    w_2 = w_1;
            //    w_1 = y;
            //    y = w;
            //}
        }

        private void FloatVersion()
        {
            double y = 0;
            double x = 100000;
            double a1 = -(1 - 2.0 / 12000);
            double a2 = 0;
            double b0 = 2.0 / 12000;
            double b1 = 0;
            double b2 = 0;
            double w = 0;
            double w_1 = 0;
            double w_2 = 0;

            for (int i = 0; i < 48000; i++)
            {
                w = x - a1 * w_1 - a2 * w_2;
                y = b0 * w + b1 * w_1 + b2 * w_2;
                w_2 = w_1;
                w_1 = w;
            }

            y = 0;
            //w = 0;
            //w_1 = 0;
            //w_2 = 0;
            //for (int i = 0; i < 480000; i++)
            //{
            //    y = b0 * x + w_1;
            //    w_1 = -a1 * w + b1 * x - a2 * w + b2 * x;
            //    w = y;
            //}
        }
    }
}
