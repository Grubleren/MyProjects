using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
namespace WindowsFormsApplication6
{
    public partial class Form1 : Form
    {
        WebBrowser browser;
        NetworkStream stream;
        WebResponse resp;
        public Form1()
        {
            InitializeComponent();
            browser = new WebBrowser();
            browser.Width = ClientRectangle.Width;
            browser.Height = ClientRectangle.Height;
            browser.Navigating += new WebBrowserNavigatingEventHandler(OnNavigating);
            browser.FileDownload += new EventHandler(OnDownload);
            Controls.Add(browser);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            WebRequest req = WebRequest.Create("http://192.168.0.16:7913/index.htm");
            resp = req.GetResponse();
            browser.Url = resp.ResponseUri;

        }

        void OnNavigating(object sender, WebBrowserNavigatingEventArgs e)
        {

            string ext = Path.GetExtension(e.Url.OriginalString);
            if (ext == ".wav" || ext == ".mp3" || ext == ".m3u")
            {
                e.Cancel = true;
                
                byte[] bytes = Encoding.ASCII.GetBytes(e.Url.OriginalString);
                WebRequest req = WebRequest.Create(e.Url.OriginalString);
                Stream stream = req.GetResponse().GetResponseStream();
                GoGo(stream);
                
            }
        }

        void OnDownload(object sender, EventArgs e)
        {

        }
        void GoGo(Stream stream)
        {
                FileStream filestream = new FileStream("c:/users/jhee/bach.mp3", FileMode.Create, FileAccess.Write);
            try
            {
                byte[] bytes = new byte[10000];
                int c = 10000;
                while (c > 0)
                {
                    c = stream.Read(bytes, 0, bytes.Length);
                    filestream.Write(bytes, 0, c);
                }
            }
            catch (Exception e)
            {
                // end of stream
            }
            filestream.Close();
            stream.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte[] bytes = Encoding.ASCII.GetBytes('{' + "stop" + '}');

            //client = new TcpClient();
            //client.Connect("192.168.0.16", 7913);
            //stream = client.GetStream();
            //stream.Write(bytes, 0, bytes.Length);
            //stream.Close();
            //client.Close();    

        }
    }
}