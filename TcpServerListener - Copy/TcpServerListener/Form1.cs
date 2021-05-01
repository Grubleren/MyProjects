using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Text;
using System.Collections;

namespace TcpServerListener
{
    public partial class Form1 : Form
    {
        bool flag;
        int nBytes;
        byte[] bytes;
        object monitor = new object();
        Queue queue = new Queue();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            nBytes = 5000;
            bytes = new byte[nBytes];

            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();

            TcpListener listener = new TcpListener(IPAddress.Any, 7912);
            listener.Start();
            TcpClient client = listener.AcceptTcpClient();
            NetworkStream stream = client.GetStream();
            BinaryReader reader = new BinaryReader(stream);

            try
            {
                while (true)
                {
                    bytes = reader.ReadBytes(nBytes);
                    if (bytes != null)
                        queue.Enqueue(bytes);
                }
            }
            catch (Exception e1)
            {
                Console.WriteLine(e1.Message);
            }

            reader.Close();
            client.Close();
            listener.Stop();

        }
        void Go()
        {
            WebRequest req = HttpWebRequest.Create("http://dl5.webmfiles.org/big-buck-bunny_trailer.webm");
            WebResponse res = req.GetResponse();
            string[] ks = res.Headers.AllKeys;
            string[] kv = new string[ks.Length];
            int c = 0;
            foreach (string k in ks)
            {
                kv[c] = res.Headers.Get(k);
                c++;
            }

            HttpListener listener = new HttpListener();
            HttpListenerContext context = null;

            listener.Prefixes.Add("http://+:7913/");
            listener.Start();

            while (true)
            {
                try
                {
                    context = listener.GetContext();

                    context.Response.ContentEncoding = Encoding.UTF8;
                    context.Response.ContentType = "video/webm";
                    context.Response.ContentLength64 = 1000000;
                    context.Response.StatusCode = (int)HttpStatusCode.OK;
                    
                    c = 0;
                    foreach (string s in ks)
                    {
                        try
                        {
                            if (c!=3)
                            context.Response.AddHeader(s, kv[c]);
                        }
                        catch { }
                        finally
                        {
                            c++;
                        }
                    }
                    HttpListenerRequest request = context.Request;
                    // Obtain a response object.
                    HttpListenerResponse response = context.Response;
                    // Construct a response.
                    string clientInformation = ClientInformation(context);
                    byte[] buffer = System.Text.Encoding.UTF8.GetBytes("<HTML><BODY> " + clientInformation + "</BODY></HTML>");
                    // Get a response stream and write the response to it.
                    response.ContentLength64 = buffer.Length;
                    System.IO.Stream output = response.OutputStream;
                    output.Write(buffer, 0, buffer.Length);
                    output.Close();
                    listener.Stop();
                    context.Response.StatusDescription = "OK";
                    context.Response.StatusCode = (int)HttpStatusCode.OK;

                    //FileStream fs = new FileStream("c:/users/jhee/xyz1.webm", FileMode.Open, FileAccess.Read);
                    //BinaryReader reader1 = new BinaryReader(fs);

                    //using (Stream str = context.Response.OutputStream)
                    //{
                    //    for (int i = 0; i < 1000; i++)
                    //    {
                    //        byte[] b = reader1.ReadBytes(1000);
                    //        str.Write(b,0,b.Length);
                    //    }
                    //}

                    using (Stream stream = context.Response.OutputStream)
                    {
                        while (true)
                        {
                            if (queue.Count > 0)
                            {
                                byte[] bytes1 = (byte[])queue.Dequeue();
                                if (bytes1 != null)
                                    stream.Write(bytes1, 0, bytes1.Length);
                            }
                            else
                                Thread.Sleep(1);
                        }
                    }

                }
                catch { }
                finally
                {
                    Console.WriteLine("Response and file close");
                    context.Response.Close();

                }
            }
        }

        public static string ClientInformation(HttpListenerContext context)
        {
            System.Security.Principal.IPrincipal user = context.User;
            System.Security.Principal.IIdentity id = user.Identity;
            if (id == null)
            {
                return "Client authentication is not enabled for this Web server.";
            }

            string display;
            if (id.IsAuthenticated)
            {
                display = String.Format("{0} was authenticated using {1}", id.Name,
                    id.AuthenticationType);
            }
            else
            {
                display = String.Format("{0} was not authenticated", id.Name);
            }
            return display;
        }
    }
}