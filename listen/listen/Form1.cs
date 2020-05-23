using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Net.Sockets;
using System.Net;
using System.IO;

namespace listen
{
    public partial class Form1 : Form
    {
        AutoResetEvent waitEvent = new AutoResetEvent(false);
        NetworkStream stream;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Listen));
            thread.Name = "MyListener";
            thread.Start();
        }

        private void Listen()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 7913);
            listener.Start();
            TcpClient client = listener.AcceptTcpClient();
            stream = client.GetStream();
            StreamReader reader = new StreamReader(stream);
            Thread thread = new Thread(new ThreadStart(Speak));
            thread.Name = "MySpeaker";
            thread.Start();
            Thread.Sleep(1000);

            StreamWriter saveMessage = new StreamWriter("C:/Http.txt");
            saveMessage.AutoFlush = true;
            string message = "asd";
            while (message != "")
            {
                message = reader.ReadLine();
                saveMessage.WriteLine(message);
                //Invoke(new Action(() => { label1.Text = message; }));
                //if (message == "quit")
                //    break;
            }
            saveMessage.Close();
            waitEvent.Set();
            //client.Close();
            //listener.Stop();
            //Invoke(new Action(() => { Close(); }));
        }

        private void Speak()
        {
            waitEvent.WaitOne();
            FileStream musicStream = new FileStream(@"C:\Users\jhee\Desktop\Coriolan\Coriolan.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(musicStream);
            BinaryWriter writer = new BinaryWriter(stream);
            StreamWriter streamWriter = new StreamWriter(stream);
            streamWriter.AutoFlush = true;
            waitEvent.WaitOne();
            byte[] buffer = new byte[44100 * 2 * 2];
            streamWriter.WriteLine("HTTP/1.1 200 OK");
            streamWriter.WriteLine("Server: Apache");
            streamWriter.WriteLine("Last-Modified: Wed, 03 Jul 2013 10:55:37 GMT");
            streamWriter.WriteLine("ETag: \"aeb06845-dc624-4e0994d44a9e7\"");
            streamWriter.WriteLine("Content-Type: audio/mpeg");
            streamWriter.WriteLine("Content-Length: 35280000");
            streamWriter.WriteLine("Accept-Ranges: bytes");
            streamWriter.WriteLine("Date: Wed, 03 Jul 2013 14:25:19 GMT");
            streamWriter.WriteLine("X-Varnish: 5031412800");
            streamWriter.WriteLine("Age: 0");
            streamWriter.WriteLine("Via: 1.1 varnish");
            streamWriter.WriteLine("Connection: keep-alive");
            streamWriter.WriteLine();
            int seconds = 0;
            while (seconds < 200)
            {
                buffer = reader.ReadBytes(buffer.Length);
                writer.Write(buffer, 0, buffer.Length);
                seconds++;
            }

        }

    }
}
