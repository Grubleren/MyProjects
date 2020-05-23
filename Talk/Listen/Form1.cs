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

namespace Listen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Listen));
            thread.Name = "MyTalker";
            thread.Start();
        }

        private void Listen()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 7913);
            listener.Start();
            TcpClient client = listener.AcceptTcpClient();
            NetworkStream stream = client.GetStream();
            BinaryReader reader = new BinaryReader(stream);
            int count = 0;
            try
            {
                for (int i = 0; i < 1400; i++)
                {
                    int b = reader.ReadInt32();
                    double l = ((b >> 2) & 0x0FFF) * 1.4 / 4096;

                    Console.WriteLine("{0}    {1}", count, l);
                    count++;
                }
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
