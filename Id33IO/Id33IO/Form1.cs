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

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream stream = new FileStream(@"Y:\Musik\Bach\Arier\Disk 01/01. Track 1.mp3", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            Id32IO id3 = new Id32IO();
            id3.ReadId3Info(reader);
        }
    }
}
