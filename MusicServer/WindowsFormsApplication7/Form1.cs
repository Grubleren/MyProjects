using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Threading;
using System.IO;
using System.Text;

namespace WindowsFormsApplication7
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }
        void Go()
        {
            HttpListener listener = null;
            listener = new HttpListener();

            listener.Prefixes.Add("http://*:7913/");
            listener.Start();

            while (true)
            {
                try
                {
                    HttpListenerContext context = listener.GetContext();
                    string url = context.Request.Url.LocalPath;
                    string path = "Y:/musik" + url;
                    FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read);
                    if (Path.GetExtension(path) == ".mp3" || Path.GetExtension(path) == ".m3u")
                    {
                        context.Response.ContentEncoding = Encoding.UTF8;
                        context.Response.ContentType = "audio/m3u";
                    }
                    context.Response.ContentLength64 = file.Length;
                    context.Response.StatusCode = (int)HttpStatusCode.OK;
                    byte[] bytes = new byte[10000];

                    using (Stream stream = context.Response.OutputStream)
                    {
                        {
                            while (file.Position < file.Length)
                            {
                                int c = file.Read(bytes, 0, bytes.Length);
                                stream.Write(bytes, 0, c);
                            }
                        }
                    }
                    file.Close();

                }
                catch (Exception e)
                {
                    listener.Stop();
                    listener.Start();
                }
            }
        }
    }
}
