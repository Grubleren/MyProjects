using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace webserveremulator
{
    public partial class Form1 : Form
    {
        NetworkStream stream;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void Listen()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 7913);
            listener.Start();
            TcpClient client = listener.AcceptTcpClient();
            stream = client.GetStream();
            StreamReader reader = new StreamReader(stream);
            Thread.Sleep(1000);

            StreamWriter saveMessage = new StreamWriter("C:/Http.txt");
            saveMessage.AutoFlush = true;
            string message = "asd";
            while (message != "")
            {
                message = reader.ReadLine();
                saveMessage.WriteLine(message);
            }
            saveMessage.Close();
            reader.Close();
            client.Close();
            listener.Stop();
        }
        private void Speak()
        {
            TcpClient client = new TcpClient();
            client.Connect("159.20.6.38", 80);
            stream = client.GetStream();
            StreamReader messageReader = new StreamReader("c:/http.txt");
            StreamWriter messageWriter = new StreamWriter("c:/http1.txt");
            StreamWriter streamWriter = new StreamWriter(stream);
            StreamReader streamReader = new StreamReader(stream);
            string s;
            while (!messageReader.EndOfStream)
            {
                s = messageReader.ReadLine();
                streamWriter.WriteLine(s);
                Console.WriteLine(s);
            }
            Console.WriteLine("Message sent");
            while (true)
            {
                s = streamReader.ReadLine();
                Console.WriteLine(s);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Listen));
            thread.Name = "MyListener";
            thread.Start();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Speak));
            thread.Name = "MySpeaker";
            thread.Start();


        }
    }
}
