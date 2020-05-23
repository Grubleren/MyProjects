using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace ConvertBinaryToHex
{
    public partial class Form1 : Form
    {
        private string text = "";
        private string initialDirectory;

        public Form1()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int nBytes = 1;
            byte value8;
            short value16;
            int value32;

            openFileDialog.InitialDirectory = initialDirectory;
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                string path1 = Path.GetDirectoryName(path) + "/" + Path.GetFileNameWithoutExtension(path) + "output.txt";
                  initialDirectory = path;
                FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read);
                StreamWriter file1 = new StreamWriter(path1);
                BinaryReader reader = new BinaryReader(file);
                int count =0;
                try
                {
                    text = "";
                    while (count < file.Length/4)
                    {
                        if (nBytes == 1)
                        {
                            value8 = (byte)(reader.ReadByte());
                            file1.Write("{0:x2}", value8);
                            value8 = (byte)(reader.ReadByte());
                            file1.Write("{0:x2}", value8);
                            value8 = (byte)(reader.ReadByte());
                            file1.Write("{0:22}", value8);
                            value8 = (byte)(reader.ReadByte());
                            file1.WriteLine("{0:x2}", value8);
                            //if (value8 == 224 || value8 == 217)
                            //    text += "\r\n";
                            //text += Convert.ToString(value8, 2).PadLeft(8, '0');
                            ////  text += byt.ToString()+",\r\n";
                            ////text += value8.ToString("x2");
                        }
                        else if (nBytes == 2)
                        {
                            value16 = reader.ReadInt16();
                            text += "0x" + value16.ToString("x4") + ",\r\n";
                        }
                        else
                        {
                            value32 = reader.ReadInt32();
                            text += "0x" + value32.ToString("x8") + ",\r\n";
                        }
                        count++;
                    }
                    file.Close();
                    file.Close();
                }
                catch(Exception e1)
                {
//                    textBox1.Text = text;
                    textBox1.Text = e1.Message;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            text = "";
            textBox1.Text = text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            byte[] b=null;

            openFileDialog.InitialDirectory = initialDirectory;
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string path = openFileDialog.FileName;
                initialDirectory = path;
                StreamReader file = new StreamReader(path);

                try
                {

                    string s = file.ReadToEnd();

                    b = new byte[s.Length / 2];

                    for (int i = 0; i < b.Length; i++)
                    {
                        string hex = s.Substring(2 * i, 2);

                        int num = Int32.Parse(hex, System.Globalization.NumberStyles.HexNumber);

                        b[i] = (byte)num;
                    }
                }
                catch
                {

                }
            }
            string s1 = System.Text.Encoding.UTF8.GetString(b);

            FileStream fileOut = new FileStream("c:/users/jhee/converted2binary.txt", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(fileOut);

            writer.Write(b);
            writer.Close();

        }
    }
}

//for (int i = 0; i < b.Length; i++)
//{
//    if (b[i] < 128)
//    {
//            writer.Write(b[i]);
//    }
//    else if ((b[i]&0xe0)==0xc0 )
//    {
//        byte w1 = (byte)(b[i] & 0x3f);
//        byte w2 = (byte)(b[i + 1] & 0x3f);
//        i++;

//            byte w = (byte)((w1 >> 2)&0x0f);
//            writer.Write(w);
//            w = (byte)((w1 <<6) | w2);
//            writer.Write(w);
//    }
//    else if ((b[i]&0xf0)== 0xe0)
//    {
//        byte w0 = (byte)(b[i]&0x0f);
//        byte w1 = (byte)(b[i+1] &0x3f);
//        byte w2 = (byte)(b[i+2] &0x3f);
//        i += 2;

//            byte w = (byte)((w0 << 4) | ((w1 >> 2) & 0x0f));
//            writer.Write(w);
//            w = (byte)((w1 << 6) | w2);
//            writer.Write(w);

//    }

//}
