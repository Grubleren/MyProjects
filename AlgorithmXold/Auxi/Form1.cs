using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Auxi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int[,] table = new int[,] { { 0, 0, 0 }, { 0, 1, 1 }, { 0, 2, 0 }, { 0, 3, 0 }, { 0, 4, 0 }, { 1, 0, 0 }, { 1, 1, 0 }, { 1, 2, 1 }, { 1, 3, 0 }, { 1, 4, 0 }, { 2, 0, 0 }, { 2, 1, 0 }, { 2, 2, 0 }, { 2, 3, 1 }, { 2, 4, 0 }, { 3, 0, 0 }, { 3, 1, 0 }, { 3, 2, 0 }, { 3, 3, 0 }, { 3, 4, 1 }, { 4, 0, 0 }, { 4, 1, 0 }, { 4, 2, 0 }, { 4, 3, 0 }, { 4, 4, 0 } };
            int[] n = new int[5];
            int[] b = new int[5];

            for (int i = 0; i < 25; i++)
            {
                for (int k = 0; k < 5; k++)
                {
                    n[k] = 0;
                    b[k] = 0;
                }

                n[table[i, 0]] = 1;
                b[table[i, 1]] = 1;

                int res = (n[1] ^ n[3] ^ b[1] ^ b[3]);

                int y = table[i, 2];

                if (y != res)
                {
                    Console.Write("{0}   {1}   {2}   {3}", table[i, 0], table[i, 1], y, res);
                    Console.WriteLine();
                }
            }
        }
    }
}
