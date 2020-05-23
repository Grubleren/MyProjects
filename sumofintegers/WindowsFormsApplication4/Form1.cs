using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            int a = 0;
            for (int i = 1; i < 200; i++)
            {
                a = F(i, a);
                Console.WriteLine("{0} {1}  {2}", i, a, Math.Log10(a));
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // sum = x starting with 1, 2 , 3...., consequitive >=1
        int F(int x, int a)
        {
            if (x == 1)
                return 1;

            int sum = 1 + a;
            for (int i = 2; 2 * i <= x; i++)
                sum += F1(x, i); // starting with 2,3,4....

            return sum;
        }

        // has sum x starting with y, consequitive >= y
        int F1(int x, int y)
        {
            if (y == x)
                return 1;

            int sum = 1;
            for (int i = y; 2 * i <= x - y; i++)
                sum += F1(x - y, i); // starting with y, y+1....

            return sum;
        }

        int F2(int x, int a)
        {
            if (x == 1 || a == 1)
                return 1;

            int sum = 0;
            int p = Math.Min(x, a);
            for (int i = 1; i <= p; i++)
            {
                int k = x - i;
                int j = Math.Min(k, i);
                sum += F(k, j);
            }
            return sum;
        }


    }
}
