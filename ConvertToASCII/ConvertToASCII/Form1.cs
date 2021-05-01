using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace ConvertToASCII
{
    public partial class Form1 : Form
    {
        private string initialDirectory;
        private int noBytes = 2;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            short value16;
            int value32;
            string s;

            label1.Text = "Running";

            openFileDialog.InitialDirectory = initialDirectory;
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                initialDirectory = path;
                FileStream fileIn = new FileStream(path, FileMode.Open, FileAccess.Read);
                BinaryReader reader = new BinaryReader(fileIn);
                FileStream fileOut = new FileStream(path + ".txt", FileMode.Create, FileAccess.Write);
                BinaryWriter writer = new BinaryWriter(fileOut);
                try
                {
                    while (true)
                    {
                        switch (noBytes)
                        {
                            case 1:
                                value16 = reader.ReadInt16();
                                writer.Write((byte)value16);
                                break;
                            case 2:
                                value16 = reader.ReadInt16();
                                s = value16.ToString() + "\r\n";
                                writer.Write(s.ToCharArray());
                                break;
                            case 4:
                                value32 = reader.ReadInt32();
                                s = value32.ToString() + "\r\n";
                                writer.Write(s.ToCharArray());
                                break;
                        }
                    }
                }
                catch
                {
                }
                finally
                {
                    reader.Close();
                    writer.Close();
                    label1.Text = "Stopped";
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            noBytes = int.Parse(listBox1.Text);
        }


    }
}