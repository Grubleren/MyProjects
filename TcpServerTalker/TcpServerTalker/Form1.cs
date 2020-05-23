using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace TcpServerTalker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 7913);
            listener.Start();
            TcpClient client = listener.AcceptTcpClient();
            NetworkStream stream = client.GetStream();
            BinaryWriter writer = new BinaryWriter(stream);
            FileStream fileStream = new FileStream("c:/users/jhee/dump.dat", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fileStream);

            for (int i = 0; i < 10000; i++)
            {
                byte b = reader.ReadByte();
                writer.Write(b);
            }

            writer.Close();
            reader.Close();
            client.Close();
            listener.Stop();

        }
    }
}
