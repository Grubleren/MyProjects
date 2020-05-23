using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Casino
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

            double factor = 1.1;
            int sum = 0;
            int i = 0;
            while (true)
            {
                int count = 0;
                double bet = 1/factor;
                double money = 0;
                while (money < 100)
                {
                    bet *= factor;
                    money -= bet;
                    int result = (int)(37 * random.NextDouble());
                    if (result < 18)
                        money += 2 * bet;
                    count++;
                }

                sum += count;
                i++;
                double avg = (double)sum / i;
            }
        }
    }
}