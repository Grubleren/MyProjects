using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using System.IO;
using System.Drawing;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        WebResponse response;
        Stream stream;
        FileStream soundStream;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Communicate));
            thread.Name = "Communicate";
            thread.Start();
        }

        private void Form1_Closed(object sender, EventArgs e)
        {
            soundStream.Close();
            stream.Close();
            response.Close();
        }

        private void Communicate()
        {
            byte[] buffer = new byte[1000];
            try
            {
                WebRequest request = WebRequest.Create("http://live-icy.gss.dr.dk/A/A04H.mp3");
                response = request.GetResponse();
                stream = response.GetResponseStream();

                BinaryReader reader = new BinaryReader(stream);
                soundStream = new FileStream("c:/users/jhee/stream.mp3", FileMode.Create, FileAccess.Write);

                while (true)
                {
                    int c = reader.Read(buffer, 0, buffer.Length);
                    soundStream.Write(buffer, 0, c);
                    soundStream.Flush();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                try
                {
                    Invoke(new Action(() => { Close(); }));
                }
                catch
                {
                }
            }
        }
    }
}
