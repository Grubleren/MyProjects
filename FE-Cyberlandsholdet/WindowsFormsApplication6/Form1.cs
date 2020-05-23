using System;
using System.Windows.Forms;
using System.Globalization;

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

            string header = "6861636b696e67";
            string key = "fec0dedfec0dedfec0dedfec0dedfec0dedfec0dedfec0dedfec0ded";
            string code = "d3acbfbdc26e8293efadb7c36e949ca5acb38d63898da8b1b3886899";

            Console.WriteLine();

            for (int i = 0; i < header.Length; i += 2)
            {
                string s = header.Substring(i, 2);
                int head = int.Parse(s, NumberStyles.HexNumber);
                Console.Write((char)head);
            }

            char[] result = new char[code.Length / 2];
            for (int i = 0; i < code.Length; i += 2)
            {
                string s1 = key.Substring(i, 2);
                string s2 = code.Substring(i, 2);
                result[i / 2] = (char)(byte.Parse(s1, NumberStyles.HexNumber) ^ byte.Parse(s2, NumberStyles.HexNumber));
            }

            for (int i = 0; i < result.Length; i++)
                Console.Write(result[i]);

            Console.WriteLine();
        }
    }
}
