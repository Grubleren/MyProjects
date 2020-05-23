    using System;
    using System.Net;
    using System.Threading;
    using System.Linq;
    using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Web;
using System.Diagnostics;

namespace WindowsFormsApplication1
{
    public class WebServer
    {
        private readonly HttpListener _listener = new HttpListener();
        private readonly Func<HttpListenerRequest, string> _responderMethod;

        public WebServer(string[] prefixes, Func<HttpListenerRequest, string> method)
        {
            if (!HttpListener.IsSupported)
                throw new NotSupportedException(
                    "Needs Windows XP SP2, Server 2003 or later.");

            // URI prefixes are required, for example 
            // "http://localhost:8080/index/".
            if (prefixes == null || prefixes.Length == 0)
                throw new ArgumentException("prefixes");

            // A responder method is required
            if (method == null)
                throw new ArgumentException("method");

            foreach (string s in prefixes)
                _listener.Prefixes.Add(s);

            _responderMethod = method;
            _listener.Start();
        }

        public WebServer(Func<HttpListenerRequest, string> method, params string[] prefixes)
            : this(prefixes, method) { }

        public void Run()
        {
            ThreadPool.QueueUserWorkItem((o) =>
            {
                Console.WriteLine("Webserver running...");
                try
                {
                    while (_listener.IsListening)
                    {
                        ThreadPool.QueueUserWorkItem((c) =>
                        {
                            var ctx = c as HttpListenerContext;
                            try
                            {
                                HttpListenerRequest request = ctx.Request;

                                Console.WriteLine("URL: {0}", request.Url.OriginalString);
                                Console.WriteLine("Raw URL: {0}", request.RawUrl);
                                Console.WriteLine("Query: {0}", request.QueryString);

                                    // Display the referring URI.
                                Console.WriteLine("Referred by: {0}", request.UrlReferrer);

                                //Display the HTTP method.
                                Console.WriteLine("HTTP Method: {0}", request.HttpMethod);
                                //Display the host information specified by the client;
                                Console.WriteLine("Host name: {0}", request.UserHostName);
                                Console.WriteLine("Host address: {0}", request.UserHostAddress);
                                Console.WriteLine("User agent: {0}", request.UserAgent);
                                string rstr = "";
                                string path = "y:/musik" + HttpUtility.UrlDecode(request.RawUrl);
                                string ext = Path.GetExtension(path);
                                if (ext == ".htm" || ext == ".html")
                                {
                                    StreamReader st = new StreamReader(path);
                                    rstr = st.ReadToEnd();
                                    st.Close();
                                }
                                else
                                {
                                    Process.Start(path);
                                    rstr = "Playing:  " + path;
                                }
                                byte[] buf = Encoding.UTF8.GetBytes(rstr);
                                ctx.Response.ContentLength64 = buf.Length;
                                ctx.Response.OutputStream.Write(buf, 0, buf.Length);
                            }
                            catch { } // suppress any exceptions
                            finally
                            {
                                // always close the stream
                                ctx.Response.OutputStream.Close();
                            }
                        }, _listener.GetContext());
                    }
                }
                catch { } // suppress any exceptions
            });
        }

        public void Stop()
        {
            _listener.Stop();
            _listener.Close();
        }
    }


    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            WebServer ws = new WebServer(SendResponse, "http://localhost:8080/");
            ws.Run();
            Console.WriteLine("A simple webserver. Press a key to quit.");
            while (true)
            {
                Thread.Sleep(10);
            }
            ws.Stop();
        }

        public static string SendResponse(HttpListenerRequest request)
        {
            return string.Format("<HTML><BODY>My web page.<br>{0}</BODY></HTML>", DateTime.Now);
        }
    }
}