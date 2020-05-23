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
using System.Threading;

namespace OnlyZeroes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(go));
            thread.Start();
        }

        void go()
        {
            FileStream stream;
            BinaryReader reader;
            byte[] b;

            int countAll = 0;
            int countNonZero = 0;
            int countBinary = 0;
            bool flag = false;
            IEnumerable<string> files = Directory.EnumerateFiles("g:\\file_files", "*", SearchOption.AllDirectories);
            string[] paths = files.ToArray<string>();
            for (int i = 0; i < paths.Length; i++)
            {
                countAll++;
                DateTime t = File.GetLastAccessTime(paths[i]);

                StreamReader streamr = new StreamReader(paths[i]);
                if (streamr.BaseStream.Length > 1000000)
                    continue;
                //stream = new FileStream(paths[i], FileMode.Open, FileAccess.Read);
                //reader = new BinaryReader(stream);
                //string ext = Path.GetFileName(paths[i]);
                //if (ext.StartsWith("dick"))
                //    continue;
                //b = reader.ReadBytes((int)stream.Length);
                //for (int j = 0; j < b.Length; j++)
                //{
                //    if (b[j] <= 0 )
                
                while (!streamr.EndOfStream)
                {
                    string s = streamr.ReadLine();
                    if (s.Contains("FILE*"))
                    {
                        flag = true;
                        countBinary++;
                        break;
                    }
                }
            
                //}
                //b = null;
                //stream.Close();
                //reader.Dispose();
                //stream.Dispose();
                //reader = null;
                //stream = null;
                streamr.Close();
                if (flag)
                {
                    //Console.WriteLine(paths[i]);
                    Console.WriteLine("{0}     {1}", countAll, countBinary);
                    string newPath = "g:/FILEstar_files" + paths[i].Substring(2);
                    string newDir = Path.GetDirectoryName(newPath);
                    if (!Directory.Exists(newDir))
                        Directory.CreateDirectory(newDir);
                    File.Move(paths[i], newPath);
                    flag = false;
                }
                else
                {
                    flag = false;

                }
            }
        }
    }
}
