using System;
using System.Windows.Forms;

namespace JH.Apllications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            double powMath;
            int powMathdB100;
            double pow;
            int powdB100;
            double diff;
            double max = double.MinValue;
            for (int i = 0; i < 1600000; i++)
            {
                powMath = Math.Pow(10, i / 100000.0);
                pow = DB10000.FromdB10000(i);
                diff = Math.Abs(powMath - pow) / powMath;
                if (diff > max)
                    max = diff;
            }

            max = double.MinValue;
            for (int i = 0; i < 1600000; i++)
            {
                double v = Math.Pow(10, i / 100000.0);
                powMathdB100 = i;
                powdB100 = DB10000.TodB10000(v);
                diff = Math.Abs(powMathdB100 - powdB100);
                if (diff > max)
                    max = diff;
            }

            max = double.MinValue;
            for (int i = 0; i < 1600000; i++)
            {
                double v = Math.Pow(10, i / 100000.0);
                powdB100 = DB10000.TodB10000(v);
                powMath = DB10000.FromdB10000(powdB100);
                diff = Math.Abs(powMath - v) / v;
                if (diff > max)
                    max = diff;
            }

            max = double.MinValue;
            for (int i = 0; i < 1600000; i++)
            {
                powMath = DB10000.FromdB10000(i);
                powdB100 = DB10000.TodB10000(powMath);
                diff = Math.Abs(powdB100 - i);
                if (diff > max)
                    max = diff;
            }

            int x = DB10000.TodB10000(1234567);
            double v1 = DB10000.FromdB10000(x);


        }
    }
}