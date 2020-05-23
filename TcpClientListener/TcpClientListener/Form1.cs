using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;

namespace TcpClientListener
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        private void Go()
        {
            TcpClient client = new TcpClient();
            client.Connect("192.168.0.9", 7913);
            NetworkStream stream = client.GetStream();
            BinaryReader reader = new BinaryReader(stream);
            FileStream fileStream = new FileStream("c:/users/jhee/stream.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(fileStream);
            
            for (int i = 0; i < 48000*2*100; i++)
            {
                    short data = reader.ReadInt16();
                    writer.Write(data);
            }
            writer.Close();
            reader.Close();
            client.Close();

        }
    }
}
