using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConvertASCIItoBinary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader reader = new StreamReader("c:/users/jhee/fe/textImage.txt");
            FileStream stream = new FileStream("c:/users/jhee/fe/image.dat", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            while (!reader.EndOfStream)
            {
                string s = reader.ReadLine();
                char c = (char)int.Parse(s);
                writer.Write((byte)c);
            }
            reader.Close();
            writer.Close();

            patch();
        }

        void patch()
        {
            FileStream streamIn = new FileStream("c:/users/jhee/fe/binexp1", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);
            FileStream streamOut = new FileStream("c:/users/jhee/fe/img.dat", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);

            int count = 0;
            while (count < streamIn.Length)
            {
                byte b3 = reader.ReadByte();
                byte b2 = reader.ReadByte();
                byte b1 = reader.ReadByte();
                byte b0 = reader.ReadByte();
                short op = (short)(((b3<<8)|b2)>>11);
                
                if (op == 23)
                {
                    if ((b0&0xf)==7)
                        b0 = (byte)((b0 & 0xf0) | 0x03);
                    else
                    b0 = (byte)((b0 & 0xf0) | 0x07);
                }
                writer.Write(b3);
                writer.Write(b2);
                writer.Write(b1);
                writer.Write(b0);
                count+=4;
            }
            reader.Close();
            writer.Close();
        }
    }
}
