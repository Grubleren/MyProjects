using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WebXiApi;

namespace WebXiTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            IWebXi webxi = new WebXi("10.116.60.40");
            webxi.Login("unittest");
            IWebXiResponse response = webxi.Get("/WebXi", WebXiEnums.Recursive.On);
            webxi.Logout();
            Close();
        }
    }
}
