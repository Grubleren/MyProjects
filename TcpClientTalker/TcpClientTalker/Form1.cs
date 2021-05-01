using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace TcpClientTalker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TcpClient client = new TcpClient();
            client.Connect("192.168.0.12", 7912);
            NetworkStream stream = client.GetStream();
            BinaryWriter writer = new BinaryWriter(stream);
            BinaryReader red = new BinaryReader(stream);
            FileStream fileStream = new FileStream("c:/users/jhee/numhex.txt", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fileStream);

            byte[] by = new byte[5];
            by[0] = (byte)'H';
            by[1] = (byte)'E';
            by[2] = (byte)'L';
            by[3] = (byte)'L';
            by[4] = (byte)'O';




            for (int i = 0; i < 10000; i++)
            {
                Console.Write((char)red.ReadByte());
            }

            writer.Close();
            reader.Close();
            client.Close();

        }
    }
}
