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

namespace WindowsFormsApplication13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader reader = new StreamReader("c:/users/jhee/res.html");
            string[] s = new string[490];
            int i = 0;
            while (!reader.EndOfStream)
            {
                s[i] = reader.ReadLine();
                i++;
            }
            Array.Sort(s,comparer);

            StreamWriter writer = new StreamWriter("c:/users/jhee/res1.html");
            for (i = 2; i < 490; i++)
                writer.WriteLine(s[i]);
            writer.Close();
        }

        int comparer(string x, string y)
        {
            if (x == null || y == null)
                return 1;
            string[] xs=x.Split(new char[] { ' ' });
            string[] ys = y.Split(new char[] { ' ' });
            int xn = int.Parse(xs[0]);
            int yn = int.Parse(ys[0]);
            if (xn < yn) return -1;
            if (xn > yn) return 1;
            return 0;
        }
    }
}
