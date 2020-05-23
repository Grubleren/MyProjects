using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            double v;
            double w;
            double x;
            double w_1 = 0;
            double w_2 = 0;
            double r = 0.9;
            double phi = 1;// Math.PI / 2;
            int count = 0;
            double max = 0;
            while (count < 10000)
            {
                v = 2*r*Math.Cos(phi) * w_1 - r*r* w_2;
                if (v >= 0)
                    x = 1;
                else
                    x = -1;
                w = x + v;
                w_2 = w_1;
                w_1 = w;
                count++;
                if (Math.Abs(w) > max)
                    max = Math.Abs(w);
                label1.Text = max.ToString();
                Console.WriteLine("{0}       {1}", x, w);
            }
        }
    }
}
