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
                while (!r.EndOfStream)
                {
                    s0 = r.ReadLine();
                    if (s0.Contains("KøbSælg"))
                    {
                        string s1 = "";
                        while (s1.Length < 2)
                        {
                            s1 = r.ReadLine();
                        }
                        int p = s1.IndexOf('%');
                        while (p != -1 && s1[p] != ' ')
                            p--;
                        s1 = p == -1 ? s1 : s1.Substring(0, p + 1);
                        string sd = r.ReadLine();
                        while (!sd.Contains("Stk"))
                        {
                            sd = r.ReadLine();
                        }
                        string[] s2 = sd.Split(new[] { ' ' });
                        sd = r.ReadLine();
                        while (!sd.Contains("DKK"))
                        {
                            sd = r.ReadLine();
                        }
                        string[] s3 = sd.Split(new[] { ' ' });
                        writer.WriteLine("{0}\t{1}\t{2}", s1, s2[0], s3[0]);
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
