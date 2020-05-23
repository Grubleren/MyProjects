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
        OpenFileDialog fileDialog;
        string file1;
        string file2;
        string file3;
        string file = "c:/users/jhee/append.dat";

        public Form1()
        {
            InitializeComponent();
            fileDialog = new OpenFileDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = fileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                file1 = fileDialog.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = fileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                file2 = fileDialog.FileName;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            file1 = "Y:/Greyzone10.pvr/data0001.ts";
            file2 = "Y:/Greyzone10.pvr/data0002.ts";
            file3 = "Y:/Greyzone10.pvr/data0003.ts";
            file = "Y:/Greyzone10/gz10.mpg";
            FileStream stream1 = new FileStream(file1, FileMode.Open, FileAccess.Read);
            BinaryReader reader1 = new BinaryReader(stream1);
            FileStream stream2 = new FileStream(file2, FileMode.Open, FileAccess.Read);
            BinaryReader reader2 = new BinaryReader(stream2);
            FileStream stream3 = new FileStream(file3, FileMode.Open, FileAccess.Read);
            BinaryReader reader3 = new BinaryReader(stream3);
            FileStream stream = new FileStream(file, FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            int N = 10000;
            byte[] data = new byte[N];

            while (stream1.Position < stream1.Length - N)
            {
                stream1.Read(data, 0, N);
                writer.Write(data);
            }

            stream1.Read(data, 0, (int)(stream1.Length - stream1.Position));
            writer.Write(data, 0, (int)(stream1.Length - stream1.Position));

            while (stream2.Position < stream2.Length - N)
            {
                stream2.Read(data, 0, N);
                writer.Write(data);
            }

            stream2.Read(data, 0, (int)(stream2.Length - stream2.Position));
            writer.Write(data, 0, (int)(stream2.Length - stream2.Position));

            while (stream3.Position < stream3.Length - N)
            {
                stream3.Read(data, 0, N);
                writer.Write(data);
            }

            stream3.Read(data, 0, (int)(stream3.Length - stream3.Position));
            writer.Write(data, 0, (int)(stream3.Length - stream3.Position));

            stream1.Close();
            stream2.Close();
            stream.Close();
            Close();
        }
    }
}
