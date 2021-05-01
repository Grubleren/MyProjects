using System;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Text;

namespace TcpServerListener
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           

            TcpListener listener = new TcpListener(IPAddress.Any, 7912);
            listener.Start();
            TcpClient client = listener.AcceptTcpClient();
            NetworkStream stream = client.GetStream();
            BinaryReader reader = new BinaryReader(stream);
            FileStream fileStream = new FileStream("c:/users/jhee/output1.mpeg", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(fileStream);
            try
            {
                for (int i = 0; i < 10000000; i++)
                {
                    byte b = reader.ReadByte();
                    writer.Write(b);
                    writer.Flush();
                }
            }
            catch(Exception e1)
            {
                Console.WriteLine(e1.Message);
            }

            writer.Close();
            reader.Close();
            client.Close();
            listener.Stop();

        }
        void Go()
        {
            Thread thread = new Thread(new ThreadStart(Go1));
            thread.Start();


            WebRequest request;
            WebResponse response;
            Stream str;

            //request = WebRequest.Create("http://192.168.0.9:7913/stop");
            //response = request.GetResponse();
            //str = response.GetResponseStream();


            //request = WebRequest.Create("http://192.168.0.9:7913/running");
            //response = request.GetResponse();
            //str = response.GetResponseStream();
            //byte[] buffer = new byte[1000];
            //str.Read(buffer, 0, 1);

            request = WebRequest.Create("http://192.168.0.9:7913/media/musik/Musik/Bach/Gloria.wav");
            response = request.GetResponse();
            str = response.GetResponseStream();

            //TcpClient cli = new TcpClient();
            //cli.Connect("192.168.0.18",7913);
            //Stream stream = cli.GetStream();
            //string s = "GET /abcd HTTP/1.1\r\nHost: 192.168.0.18:7913\r\nConnection: Keep-Alive\r\n\r\n";
            //byte[] by =Encoding.ASCII.GetBytes(s);
            //stream.Write(by, 0, by.Length);
            //byte[]buffer = new byte[500];
            //stream.Read(buffer, 0, buffer.Length);
            //string s1 =Encoding.ASCII.GetString(buffer);
        }

        void Go1()
        {
            return;
            TcpListener lis = new TcpListener(IPAddress.Any, 7913);
            lis.Start();
            TcpClient cli = lis.AcceptTcpClient();
            Stream str = cli.GetStream();
            byte[] buffer = new byte[100];
            str.Read(buffer, 0, buffer.Length);
            string s1 = Encoding.ASCII.GetString(buffer);
            string s2 = "HTTP/1.1 200 OK\r\nContent-Length: 1\r\nServer: Music server\r\nDate: Mon, 28 Aug 2018 15:45:37 GMT\r\n\r\nA";
            buffer = Encoding.ASCII.GetBytes(s2);
            str.Write(buffer, 0, buffer.Length);
            str.Close();

            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://*:7913/");
            listener.Start();
            HttpListenerContext context = listener.GetContext();
            HttpListenerRequest request = context.Request;
            HttpListenerResponse response = context.Response;

            Stream stream = response.OutputStream;
            response.ContentLength64 = 1;
            response.StatusCode = (int)HttpStatusCode.OK;
            stream.WriteByte((byte)'A');
            stream.Close();
        }
    }
}
