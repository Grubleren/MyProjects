using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CpuTimes cpuTimes = new CpuTimes();

            IntPtr start = cpuTimes.Clock();
            for (int i = 0; i < 20000000; i++)
                ;
            IntPtr end = cpuTimes.Clock();
            Console.WriteLine(cpuTimes.CpuTime(end, start));
        }
    }
}
