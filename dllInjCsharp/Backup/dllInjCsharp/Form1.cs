using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace dllInjCsharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x = LoadDll();
        }

        [DllImport("dllMixed.dll")]
        public static extern int LoadDll();

    }
}
