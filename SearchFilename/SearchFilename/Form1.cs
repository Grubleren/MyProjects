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

namespace SearchFilename
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(StartSearch));
            thread.Start();
        }

        private void StartSearch()
        {
            Search(@"C:\users\Jens hee", "jens hee");
            Console.WriteLine("Finito");
        }

        private void Search(string path, string pattern)
        {
            string[] files = Directory.GetFiles(path);
            foreach (string file in files)
            {
                if (file.Contains(pattern))
                {
                    Console.WriteLine(file);
                }
            }
            string[] directories = Directory.GetDirectories(path);
            foreach (string directory in directories)
            {
                try
                {
                    Search(directory, pattern);
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}
