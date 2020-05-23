using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.IO.Pipes;
using System.Security.Principal;

namespace PipeClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NamedPipeClientStream pipeServer = new NamedPipeClientStream(".", "testpipe", PipeDirection.InOut, PipeOptions.None, TokenImpersonationLevel.Impersonation);
            pipeServer.Connect();
            StreamWriter writer = new StreamWriter(pipeServer);
            writer.AutoFlush = true;

            for (int i = 0; i < 100; i++)
                writer.WriteLine(i.ToString());
          
        }
    }
}
