using System;
using System.IO;
using System.Windows.Forms;

namespace Portefølge
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MemoryStream s = new MemoryStream();
            BinaryWriter w = new BinaryWriter(s);
            StreamReader r = new StreamReader(s);
            StreamWriter writer = new StreamWriter(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Potefølge.txt");
            string s0 = Clipboard.GetText();
            w.Write(s0.ToCharArray());
            s.Seek(0, SeekOrigin.Begin);
            try
            {
                bool foundStart = false;
                while (!r.EndOfStream && !foundStart)
                {
                    s0 = r.ReadLine();
                    foundStart = s0.StartsWith("3M Co");
                }
                
                string company = "3M Co";
                string amount="";
                string value = "";
                while (!r.EndOfStream)
                {
                    s0 = r.ReadLine();
                    if (s0.EndsWith("Stk."))
                        amount = s0.Substring(0, s0.Length-4);
                    if (s0.EndsWith("DKK"))
                    {
                        value = s0.Substring(0, s0.Length-3);
                        writer.WriteLine("{0}\t{1}\t{2}", company, amount, value);
                        s0=r.ReadLine();
                        company = s0;
                    }
                }

            }
            catch { }
            finally
            {
                writer.Close();
                Close();
            }
        }
    }
}
