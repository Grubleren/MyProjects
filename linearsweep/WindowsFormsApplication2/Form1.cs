using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream st = new FileStream("c:/users/jhee/sweep.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(st);
            int fs = 48000;
            double S = 300;
            double f0 = 20;
            double f1 = 20000;
            double f = f0;
            double df = S / fs;
            double dt = 1.0 / fs;
            int i = 0;
            double t = 0;
            double phi = 0;
            double ddphi = S * dt * dt;
            double dphi = 0.5 * ddphi + f0 * dt;
            while (f < f1)
            {
                double fi = f * t;
                short l = (short)(30000 * Math.Sin(2 * Math.PI * phi));
                t += dt;
                phi += dphi;
                dphi += ddphi;
                f = dphi * fs;
                writer.Write(l);
            }
            writer.Close();
        }
    }
}
