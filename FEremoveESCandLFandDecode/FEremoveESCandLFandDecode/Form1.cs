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

namespace FEremoveESCandLFandDecode
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //FileStream streamOrg = new FileStream("c:/users/jhee/FE/disk.img.b64", FileMode.Open, FileAccess.Read);
            //BinaryReader readerOrg = new BinaryReader(streamOrg);

            //FileStream streamSpgm = new FileStream("c:/users/jhee/FE/disk.img.b64.spmg", FileMode.Create, FileAccess.Write);
            //BinaryWriter writerSpgm = new BinaryWriter(streamSpgm);

            //while(streamOrg.Position < streamOrg.Length)
            //{
            //    byte b = readerOrg .ReadByte();
            //    if (b == 27)
            //    {
            //        do
            //        {
            //            b = readerOrg.ReadByte();
            //        } while (b != (byte)'m');

            //    }
            //    else
            //        writerSpgm.Write(b);
            //}
            //streamOrg.Close();
            //streamSpgm.Close();

            //streamSpgm = new FileStream("c:/users/jhee/FE/disk.img.b64.spmg", FileMode.Open, FileAccess.Read);
            //BinaryReader readerSpgm = new BinaryReader(streamSpgm);

            //FileStream streamNoSpace = new FileStream("c:/users/jhee/FE/disk.img.b64.spmg.nospace", FileMode.Create, FileAccess.Write);
            //BinaryWriter writerNoSpace = new BinaryWriter(streamNoSpace);

            //for (int i = 0; i < streamSpgm.Length; i++)
            //{
            //    byte b = readerSpgm.ReadByte();
            //    if (b != 32)
            //    {
            //        writerNoSpace.Write(b);
            //    }
            //}
            //streamNoSpace.Close();
            //streamSpgm.Close();


            //streamNoSpace = new FileStream("c:/users/jhee/FE/disk.img.b64.spmg.nospace", FileMode.Open, FileAccess.Read);
            //BinaryReader readerNoSpace = new BinaryReader(streamNoSpace);

            //FileStream streamFinal = new FileStream("c:/users/jhee/FE/disk.img.txt", FileMode.Create, FileAccess.Write);
            //BinaryWriter writerFinal = new BinaryWriter(streamFinal);

            //for (int i = 0; i < streamNoSpace.Length; i++)
            //{
            //    byte b = readerNoSpace.ReadByte();
            //    if (b != 10)
            //    {
            //        writerFinal.Write(b);
            //    }
            //}
            //streamNoSpace.Close();
            //streamFinal.Close();


            FileStream streamFinal = new FileStream("c:/users/jhee/FE/EleventhKorrektur_no_nl.txt", FileMode.Open, FileAccess.Read);
            BinaryReader readerFinal = new BinaryReader(streamFinal);

            FileStream streamBinary = new FileStream("c:/users/jhee/FE/new_image.dat", FileMode.Create, FileAccess.Write);
            BinaryWriter writerBinary = new BinaryWriter(streamBinary);

            for (int i = 0; i < streamFinal.Length/4; i++)
            {
                byte b0 = Convert(readerFinal.ReadByte());
                byte b1 = Convert(readerFinal.ReadByte());
                byte b2 = Convert(readerFinal.ReadByte());
                byte b3 = Convert(readerFinal.ReadByte());

                byte b10 = (byte)((b0 << 2) | ((b1 >> 4) & 0x3));
                byte b11 = (byte)((b1 << 4) | ((b2 >> 2) & 0xf));
                byte b12 = (byte)((b2 << 6) | ((b3 ) & 0x3f));

                writerBinary.Write(b10);
                writerBinary.Write(b11);
                writerBinary.Write(b12);
            }
            streamFinal.Close();
            streamBinary.Close();


        }

        byte Convert(byte b)
        {
            if (b >= 65 && b <= 65 + 26)
                return (byte)(b - 65);
            if (b >= 65+32 && b <= 65 +32 + 26)
                return (byte)(b - 65-32+26);
            if (b >= 48 && b <= 57)
                return (byte)(b - 48 +52);
            if (b == 43)
                return (byte)(62);
            if (b == 47)
                return (byte)(63);

            return 0;
        }
    }
}
