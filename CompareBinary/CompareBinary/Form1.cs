using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace CompareBinary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = initialDirectory1;
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                initialDirectory1 = path;
                file1 = new FileStream(path, FileMode.Open, FileAccess.Read);
                reader1 = new BinaryReader(file1);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = initialDirectory2;
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                initialDirectory2 = path;
                file2 = new FileStream(path, FileMode.Open, FileAccess.Read);
                reader2 = new BinaryReader(file2);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int index = 0;
            string text = "";
            while (index < file1.Length && index < file2.Length)
            {
                byte b1 = reader1.ReadByte();
                byte b2 = reader2.ReadByte();

                if (b1 != b2)
                    text += index.ToString("x8") + ": " + "0x" + b1.ToString("x2") + "   " + "0x" + b2.ToString("x2") + "   " + "0x" + (b2-b1).ToString("x2") + "\r\n";
                index++;
            }
            textBox1.Text = text;

            file1.Close();
            file2.Close();
        }

        private string initialDirectory1;
        private string initialDirectory2;
        FileStream file1;
        BinaryReader reader1;
        FileStream file2;
        BinaryReader reader2;

    }
}