using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace cleanupPLFE
{
    public partial class Form1 : Form
    {
        StreamReader reader;
        StreamWriter writer;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            reader = new StreamReader("c:/users/jhee/fe/programlisting.txt");
            writer = new StreamWriter("c:/users/jhee/fe/programlistingedit.txt");

            string pc;
            string tst;
            string s;

            Readjn(out pc, out tst, out s, true);
            writer.WriteLine(s);
            Searchjn(pc, true);
        }

        void Readjn(out string pc, out string tst, out string s, bool flag)
        {
            string[] split;

            s = reader.ReadLine();
            split = s.Split(new char[] { ' ' });
            if (split.Length < 3)
                split = new string[3];
            
            while (split[2] != "CM")
            {
                if (flag) writer.WriteLine(s);
                s = reader.ReadLine();
                split = s.Split(new char[] { ' ' });
                if (split.Length < 3)
                    split = new string[3];
            } 
            writer.Flush();
            pc = split[0];
            tst = split[split.Length - 1];
        }

        void Searchjn(string pc, bool flag)
        {
            string pc1;
            string tst;
            string s;

            Readjn(out pc1, out tst, out s, flag);

            if (pc != pc1)
            {
                if (flag) writer.WriteLine(s);
                Searchjn(pc1, flag);
            }
            else
            {
                if (tst == "00000000")
                {
                    writer.WriteLine(s);
                    Readjn(out pc1, out tst, out s, true);
                    writer.WriteLine(s);
                    Searchjn(pc1, true);

                    return;
                }
                else
                {
                    Searchjn(pc, false);
                }
            }
        }
    }
}
