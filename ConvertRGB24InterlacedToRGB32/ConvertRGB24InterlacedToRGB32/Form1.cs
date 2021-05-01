using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConvertRGB24InterlacedToRGB32
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream stream24 = new FileStream("C:/users/jhee/rgb32test.raw", FileMode.Open, FileAccess.Read);
            FileStream stream32x4 = new FileStream("C:/users/jhee/rgbx432.raw", FileMode.Create, FileAccess.Write);

            byte[] imagex4 = new byte[640 * 240 * 4 * 16];

            int i = 0;
            while(i < 239)
            {
                int j = 0;
                while(j < 639)
                {



                    j++;
                }
                i += 640;
            }


        }
    }
}
