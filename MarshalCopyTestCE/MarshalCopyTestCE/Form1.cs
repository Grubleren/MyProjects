using System;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;

namespace MarshalCopyTestCE
{
    public partial class Form1 : Form
    {
        Thread thread;
        Thread thread1;
        bool threadrunning = true;
        bool threadrunning1 = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            thread = new Thread(new ThreadStart(MarshalCopy));
            thread.Name = "MarshalCopy";
            thread.Start();

            thread1 = new Thread(new ThreadStart(Allocate));
            thread1.Name = "Allocate";
            thread1.Start();

        }

        private void Form1_Closed(object sender, EventArgs e)
        {
            threadrunning = false;
            threadrunning1 = false;
        }

        private void MarshalCopy()
        {
            byte[] data = new byte[1000];
            while (threadrunning)
            {
                unsafe
                {
                    data[104] = 65; // A
                    data[105] = 66; // B
                    data[106] = 67; // C
                    data[107] = 68; // D

                    fixed (byte* p = &data[104])
                    {
                        fixed (byte* p1 = &data[100])
                        {
                            *(int*)p1 = (int)p;
                        }
                    }

                    IntPtr p2 = new IntPtr(BitConverter.ToInt32(data, 100));
                    byte[] b = new byte[4];
                    Marshal.Copy(p2, b, 0, 4); // Er dette lovligt? p2 peger jo på managed memory, men underliggende bruges formentlig unmanaged memcpy.
                    Thread.Sleep(100);
                }
            }
            Console.WriteLine(data.ToString());
        }

        private void Allocate()
        {
            byte[] data = null;
            for (int i = 0; (i < int.MaxValue) && threadrunning1; i++)
            {
                data = new byte[1000];
                Thread.Sleep(100);
            }
            Console.WriteLine(data.ToString());
        }
    }
}
