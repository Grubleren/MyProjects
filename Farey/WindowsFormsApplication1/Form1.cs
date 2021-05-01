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
        double xi, xi1;
        int p, q, t, u;
        string text = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            double xi2;
            double diff1 = Math.Abs(xi1 - xi);
            double diff2;
            string str;

            if (diff1 == 0)
                return;

            do
            {
                int r = p + t;
                int s = q + u;

                if ((double)p / q <= xi && xi < (double)r / s)
                {
                    t = r;
                    u = s;
                }
                else
                {
                    p = r;
                    q = s;
                }

                xi2 = (double)r / s;
                diff2 = Math.Abs(xi2 - xi);
                str = r.ToString() + "/" + s.ToString() + "\r\n";
            }
            while (diff2 > diff1);

            xi1 = xi2;

            text += " "+str;
            textBox2.Text = text;
            textBox2.Select(text.Length, 0);
            textBox2.ScrollToCaret();
            textBox3.Text = Math.Abs(xi - xi2).ToString();

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                xi = double.Parse(textBox1.Text);
                int x = (int)Math.Floor(xi);

                p = x;
                q = 1;
                t = x + 1;
                u = 1;

                double r1 = (double)p / q;
                double r2 = (double)t / u;

                if (Math.Abs(r1 - xi) < Math.Abs(r2 - xi))
                {
                    xi1 = r1;
                    text = p.ToString() + "/" + q.ToString() + "\r\n";
                }
                else
                {
                    xi1 = r2;
                    text = t.ToString() + "/" + u.ToString() + "\r\n";
                }

                textBox2.Text = text;
            }
            catch
            {
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
