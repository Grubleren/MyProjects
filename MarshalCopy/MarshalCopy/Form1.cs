using System;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MarshalCopy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            unsafe
            {
                byte[] data = new byte[1000];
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

                Console.WriteLine("Result string:");
                Console.WriteLine(Encoding.ASCII.GetString(b));
            }
            Close();
        }
    }
}
