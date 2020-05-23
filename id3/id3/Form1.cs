using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

using Id3Lib;

namespace id3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ID3v1 tag = new ID3v1();
            FileStream streamIn = new FileStream(@"C:\Arlen.mp3", FileMode.Open, FileAccess.Read);
            FrameModel fm;

            tag.Deserialize(streamIn);
            fm = tag.FrameModel;
            TagHandler h = new TagHandler(fm);
            streamIn.Close();

            FileStream streamOut = new FileStream(@"C:\Arlen.mp3", FileMode.Open, FileAccess.ReadWrite);
            tag.FrameModel = fm;
            tag.Serialize(streamOut);
            streamOut.Close();


        }
    }
}
