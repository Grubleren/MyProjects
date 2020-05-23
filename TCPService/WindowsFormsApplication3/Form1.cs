using System;
using System.Windows.Forms;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;
using System.IO.Compression;

namespace WindowsFormsApplication3
{
    public partial class Form1 : Form
    {
        TcpClient client;
        NetworkStream stream;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 49772);
            listener.Start();
            client = listener.AcceptTcpClient();
            stream = client.GetStream();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string message = textBox1.Text;
            //byte[] sendBuffer = new byte[message.Length];
            //stream.Write(sendBuffer, 0, sendBuffer.Length);

            byte[] receiveBuffer = new byte[1000];
            int count = stream.Read(receiveBuffer,0, receiveBuffer.Length);
            message = Encoding.ASCII.GetString(receiveBuffer, 0, count);

            int idx1 = message.IndexOf("Host");
            int idx2 = message.IndexOf("DNT");
 
            byte[] sendBuffer = new byte[count - 12 + 10];
            for (int i = 0; i < idx1+6; i++)
                sendBuffer[i] = receiveBuffer[i];

            string txt = "jenshee.dk\r\n";
            byte[] b = Encoding.ASCII.GetBytes(txt);

            for (int i = 0; i < txt.Length; i++)
                sendBuffer[idx1+6+i] = b[i];

            for (int i = idx1+6+txt.Length; i < sendBuffer.Length; i++)
                sendBuffer[i] = receiveBuffer[idx2+i-idx1-6-txt.Length];

            message = Encoding.ASCII.GetString(sendBuffer, 0, sendBuffer.Length);
            textBox2.Text += message + "\r\n";

            TcpClient client = new TcpClient();
            client.Connect("jenshee.dk", 80);
            NetworkStream stream1 = client.GetStream();
            GZipStream stream2 = new GZipStream(stream1,CompressionMode.Decompress);
            stream1.Write(sendBuffer, 0, sendBuffer.Length);
            count = stream1.Read(receiveBuffer, 0, 313);
            count = stream2.Read(receiveBuffer, 313, 600);
            message = Encoding.ASCII.GetString(receiveBuffer, 0, count);
            textBox2.Text += message + "\r\n";
            if (message.Contains("quit"))
            {
                client.Close();
                Close();
            }
        }
    }
}
