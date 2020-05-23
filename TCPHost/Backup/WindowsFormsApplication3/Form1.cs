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
            socket.Connect(IPAddress.Parse("127.0.0.1"), 80);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string message = textBox1.Text;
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
