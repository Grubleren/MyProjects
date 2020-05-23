using System;
using System.Windows.Forms;
using System.IO;

namespace CRC16ANSI
{
    public partial class Form1 : Form
    {
        FileStream stream;
        BinaryReader reader;

        public Form1()
        {
            InitializeComponent();

            stream = new FileStream("terminalLog.txt", FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(stream);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ushort crc = 0;
            byte b;

            for (int i = 0; i < 19; i++)
            {
                b = reader.ReadByte();

                crc ^= b;

                for (int count = 0; count < 8; count++)
                {
                    if ((crc & 0x0001) == 1)
                    {
                        crc >>= 1;
                        crc ^= 0xa001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }

            char ch1 = (char)(0x40 | (crc >> 12));
            char ch2 = (char)(0x40 | ((crc >> 6) & 0x3f));
            char ch3 = (char)(0x40 | (crc & 0x3f));


            stream.Seek(0, SeekOrigin.Begin);

            crc = 0;
            byte t;

            ushort[] crcTable = new ushort[256];

            for (ushort i = 0; i < 256; i++)
            {


                crc = i;

                for (int count = 0; count < 8; count++)
                {
                    if ((crc & 0x0001) == 1)
                    {
                        crc >>= 1;
                        crc ^= 0xa001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
                crcTable[i] = crc;
            }

            crc = 0;

            for (int i = 0; i < 19; i++)
            {
                b = reader.ReadByte();
                t = (byte)(crc ^ b);
                crc = (ushort)(crc >> 8 ^ crcTable[t]);
            }

            ch1 = (char)(0x40 | (crc >> 12));
            ch2 = (char)(0x40 | ((crc >> 6) & 0x3f));
            ch3 = (char)(0x40 | (crc & 0x3f));



        }
    }
}
