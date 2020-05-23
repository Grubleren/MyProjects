using JH.Applications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
            double[,] hada = new double[2, 2];
            double[,] cNot = new double[4, 4];
            Hada(hada);
            CNot(cNot);

            SingleGate gate1 = new SingleGate(hada);
            SingleGate gate2 = new SingleGate(hada);
            DoubleGate gate3 = new DoubleGate(cNot);

            double[] inp = new double[2];
            double[] inp2 = new double[4];

            inp[0] = 1;
            inp[1] = 1;
            inp2[0] = 0;
            inp2[1] = 0;
            inp2[2] = 1;
            inp2[3] = 1;


            gate1.Input = inp;

            gate2.Input = gate1.Output;

            gate1.Clock = true;
            gate2.Clock = true;

            gate3.Input = inp2;
            gate3.Clock = true;
        }

        void Hada(double[,] mtx)
        {
            mtx[0, 0] = 1;
            mtx[0, 1] = 1;
            mtx[1, 0] = 1;
            mtx[1, 1] = -1;
        }
        void CNot(double[,] mtx)
        {
            mtx[0, 0] = 1;
            mtx[1, 1] = 1;
            mtx[2,3] = 1 ;
            mtx[3,2] = 1 ;
        }
    }
}
