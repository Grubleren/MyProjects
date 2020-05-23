using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InsertConstants
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            StreamReader stream = new StreamReader("c:/users/jhee/FE/fe2.txt");
            StreamWriter streamOut = new StreamWriter("c:/users/jhee/FE/constanalysis.txt");

            while(!stream.EndOfStream)
            {
                string s = stream.ReadLine();
                string opcode = s.Substring(7, 4);
                if (opcode == "SW  ")
                {
                    streamOut.Write(s.Substring(0, 14));
                    streamOut.Write(s.Substring(66,9));
                    streamOut.Write("] = ");
                    streamOut.Write(s.Substring(39, 3));
                    streamOut.Write(" = ");
                    streamOut.WriteLine(s.Substring(55, 9));
                }
                else if (opcode == "SB  ")
                {
                    streamOut.Write(s.Substring(0, 14));
                    streamOut.Write(s.Substring(66, 9));
                    streamOut.Write("] = ");
                    streamOut.Write(s.Substring(35, 3));
                    streamOut.Write(" = ");
                    streamOut.WriteLine(s.Substring(55, 9));
                }
                else if (opcode == "MI  " || opcode == "ADI " || opcode == "CM  " || opcode == "CMP " || opcode == "CJMP" || opcode == "MSK ")
                {
                    streamOut.WriteLine(s.Substring(0, 64));
                }
                else
                {
                    streamOut.Write(s.Substring(0, 20));
                    streamOut.WriteLine(s.Substring(55, 9));
                }

            }
            stream.Close();
            streamOut.Close();
        }

    }
}
