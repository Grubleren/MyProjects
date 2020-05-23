using System;
using System.Windows.Forms;
using System.IO;
using System.Collections;

namespace WindowsFormsApplication8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream streamIn = new FileStream(@"G:\GZ12.pvr/data0001.ts", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);
            FileStream streamOut = new FileStream("C:/users/jhee/out.ts", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);


            byte b3 = reader.ReadByte();
            byte b2 = reader.ReadByte();
            byte b1 = reader.ReadByte();
            byte b0 = reader.ReadByte();
            double startTime = (b3 * 0x1000000 + b2 * 0x10000 + b1 * 0x100 + b0) / 90000.0;

            streamIn.Seek(streamIn.Length - 192, SeekOrigin.Begin);
            
            b3 = reader.ReadByte();
            b2 = reader.ReadByte();
            b1 = reader.ReadByte();
            b0 = reader.ReadByte();
            double endTime = (b3 * 0x1000000 + b2 * 0x10000 + b1 * 0x100 + b0) / 90000.0;

            int blockSize = (int)Math.Round(streamIn.Length / 192.0 / (endTime - startTime)) * 192; // Helge Beethoven 3235 * 188

            streamIn.Seek(0, SeekOrigin.Begin);

            ArrayList list = new ArrayList();
            list.Add(new TimeSpan(0, 10, 0));
            list.Add(new TimeSpan(1, 6, 0));

            for (int i = 0; i < list.Count; i += 2)
            {
                streamIn.Seek((int)((TimeSpan)list[i]).TotalSeconds * blockSize, SeekOrigin.Begin);
                int seconds = (int)((TimeSpan)list[i+1]).TotalSeconds - (int)((TimeSpan)list[i]).TotalSeconds;
                int count = 0;
                while (count < seconds && streamIn.Position < streamIn.Length-blockSize)
                {
                    byte[] b = reader.ReadBytes(blockSize);
                    if (b.Length != blockSize)
                        throw new FileLoadException("File read error");

                    writer.Write(b);
                    count++;
                }
            }

            int totalSeconds = (int)((TimeSpan)list[list.Count - 1]).TotalSeconds;
            int length = (int)(streamIn.Length - streamIn.Position);
            if (totalSeconds > streamIn.Length / blockSize)
            {
                byte[] b = reader.ReadBytes(length);
                if (b.Length != length)
                    throw new FileLoadException("File read error");

                writer.Write(b);
            }


            reader.Close();
            writer.Close();
            Close();
        }

    }
}
