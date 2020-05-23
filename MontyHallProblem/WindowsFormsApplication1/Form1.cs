using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random random = new Random();

            int open;
            int closed;
            int[] empty = new int[2];
            int winn = 0;
            int k = 0;
            
            while (k < 1000000)
            {
                
                int treasure = 1 + (int)(3 * random.NextDouble());
                if (treasure == 1)
                {
                    empty[0] = 2;
                    empty[1] = 3;
                }
                else if (treasure == 2)
                {
                    empty[0] = 1;
                    empty[1] = 3;
                }
                else if (treasure == 3)
                {
                    empty[0] = 1;
                    empty[1] = 2;
                }
                else
                {
                    Console.WriteLine("ERROR");
                    break;
                }

                int initialGuess = 1 + (int)(3 * random.NextDouble());

                if (initialGuess == treasure)
                {
                    int rnd = (int)(2 * random.NextDouble());
                    open = empty[rnd];
                    closed = empty[1 - rnd];
                }
                else
                {
                    if (initialGuess == empty[0])
                        open = empty[1];
                    else
                        open = empty[0];
                    closed = treasure;
                }

                int finalGuess = closed;

                if (finalGuess == treasure)
                    winn++;
                k++;
            }
            Console.WriteLine(winn);
        }
    }
}
