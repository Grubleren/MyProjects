using System;
using System.Windows.Forms;
using System.IO;
using System.IO.Pipes;

namespace PipeServer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NamedPipeServerStream pipeServer = new NamedPipeServerStream("testpipe", PipeDirection.InOut, 1);
            pipeServer.WaitForConnection();
            StreamReader stream = new StreamReader(pipeServer);
            while (true)
            {
                Console.WriteLine(stream.ReadLine());
            }

        }
    }
}
