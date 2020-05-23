using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Sockets;
using System.Net;
using System.IO;
using System.Threading;

namespace Talk
{
    public partial class Form1 : Form
    {
        AutoResetEvent wait = new AutoResetEvent(false);
        byte[] buffer;
        string message;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Talk));
            thread.Name = "MyTalker";
            thread.Start();

        }

        private void TextBoxKeyDown(object sender, KeyEventArgs e)
        {
            int key = e.KeyValue;
            if (key != 13)
                return;
            message = textBox1.Text;
            wait.Set();
        }

        private void Talk()
        {
            FileStream fstream = new FileStream("C:/users/jhee/audiodump.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter fwriter = new BinaryWriter(fstream);
            TcpClient client = new TcpClient();
            client.Connect("192.168.1.1", 7913);
            NetworkStream stream = client.GetStream();
            BinaryReader reader = new BinaryReader(stream);
            BinaryWriter writer = new BinaryWriter(stream);
            int count = 0;
            try
            {
                while (count < 30000)
                {
                    buffer = reader.ReadBytes(19200);
                    if ((count % 100) == 0)
                        Console.WriteLine(count);
                    fwriter.Write(buffer);
                    count++;
                }
                fwriter.Flush();
            }
            catch (Exception e)
            {
                Console.WriteLine(count);
                Console.WriteLine(e.Message);
            }
            stream.Close();
            stream.Dispose();
            client.Close();
            Invoke(new Action(() => { Close(); }));
        }
    }
}
