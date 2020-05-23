using System;
using System.Windows.Forms;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace WindowsFormsApplication3
{
    public partial class Form1 : Form
    {
        Socket socket;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            socket.Connect(IPAddress.Parse("46.30.213.23"), 80);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string message = @"GET /php/hello.php HTTP/1.1\r\nAccept: text/html, application/xhtml+xml, */*\r\nAccept-Language: da-DK\r\nUser-Agent: Mozilla/5.0 (Windows NT 6.1; WOW64; Trident/7.0; rv:11.0) like Gecko\r\nAccept-Encoding: gzip, deflate\r\nHost: 192.168.0.17\r\nDNT: 1\r\nConnection: Keep-Alive\r\n";
            byte[] sendBuffer = new byte[message.Length];
            for (int i = 0; i < message.Length; i++)
                sendBuffer[i] = (byte)message[i];
            socket.Send(sendBuffer);

            byte[] receiveBuffer = new byte[1000];
            int count = socket.Receive(receiveBuffer);
            message = Encoding.ASCII.GetString(receiveBuffer, 0, count);
            textBox2.Text += message + "\r\n";
            if (message.Contains("quit"))
            {
                socket.Disconnect(false);
                Close();
            }
        }
    }
}
