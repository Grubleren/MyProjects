using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 
using System.IO;
using System.Threading;

namespace Streamingtest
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
            client.Connect("192.168.0.9", 7913);
            Stream stream1 = client.GetStream();
            FileStream stream = new FileStream("C:/users/jhee/streamingtest.raw", FileMode.Open, FileAccess.Read);
            byte[] bytes = new byte[4096];

            while (stream.Position < stream.Length)
            {
                int len = stream.Read(bytes, 0, bytes.Length);
                stream1.Write(bytes, 0, len);
                Thread.Sleep(30);
            }
            stream.Close();
            client.Close();
        }
    }
}
