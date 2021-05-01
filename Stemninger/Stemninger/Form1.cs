using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stemninger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int nToner = 12;
            double[] phytagoras = new double[nToner + 1];
            double[] middel = new double[nToner + 1];
            double[] veltempereret = new double[nToner + 1];
            double[] pSkala = new double[nToner + 1];
            double[] mSkala = new double[nToner + 1];
            double[] vSkala = new double[nToner + 1];
            double[] pD= new double[nToner + 1];
            double[] mD= new double[nToner + 1];
            double[] vD= new double[nToner + 1];
            double pQuint = 1.5;
            double mQuint = Math.Pow(1.25 * 4, 1.0 / 4);
            double vQuint = Math.Pow(Math.Pow(2, 1.0 / 12), 7);
            double pQuart= 1200 * Math.Log(1.5*1.5*1.5*1.5/4) / Math.Log(2);
            double mQuart = 1200 * Math.Log(Math.Pow(1.25 * 4, 1.0 / 4)) / Math.Log(2);
            double vQuart = 1200 * Math.Log(Math.Pow(Math.Pow(2, 1.0 / 12), 7)) / Math.Log(2);
            double pTerts = 1200 * Math.Log(1.5) / Math.Log(2);
            double mTerts = 1200 * Math.Log(Math.Pow(1.25 * 4, 1.0 / 4)) / Math.Log(2);
            double vTerts = 1200 * Math.Log(Math.Pow(Math.Pow(2, 1.0 / 12), 7)) / Math.Log(2);

            for (int i = 0; i < nToner + 1; i++)
            {
                phytagoras[i] = Math.Pow(pQuint, i);
                middel[i] = Math.Pow(mQuint, i);
                veltempereret[i] = Math.Pow(vQuint, i);
            }


            double quint= 1200 * Math.Log(1.5) / Math.Log(2);
            double terts = 1200 * Math.Log(1.25) / Math.Log(2);
            double quart = 1200 * Math.Log(4.0/3) / Math.Log(2);
            double pHis_C = 1200 * Math.Log(phytagoras[nToner] / Math.Pow(2, 7)) / Math.Log(2);
            double mHis_C = 1200 * Math.Log(middel[nToner] / Math.Pow(2, 7)) / Math.Log(2);
            double vHis_C = 1200*Math.Log(veltempereret[nToner] / Math.Pow(2, 7))/Math.Log(2);
            double pU =  1200*Math.Log(Math.Pow(2, 7)/phytagoras[nToner-1])/Math.Log(2);
            double mU = 1200*Math.Log(Math.Pow(2, 7) / middel[nToner - 1])/Math.Log(2);
            double vU = 1200 * Math.Log(Math.Pow(2, 7) / veltempereret[nToner - 1]) / Math.Log(2);

          for (int i = 0; i < nToner + 1; i++)
            {
                pSkala[i] = Skala(i, phytagoras);
                mSkala[i] = Skala(i, middel);
                vSkala[i] = Skala(i, veltempereret);
            }
            Array.Sort(pSkala);
            Array.Sort(mSkala);
            Array.Sort(vSkala);

            for (int i = 0; i < nToner; i++)
            {
                pSkala[i] = 1200 * Math.Log(pSkala[i])/ Math.Log(2);
                mSkala[i] = 1200 * Math.Log(mSkala[i]) / Math.Log(2);
                vSkala[i] = 1200 * Math.Log(vSkala[i]) / Math.Log(2);
                Console.WriteLine("{0,5:0}     {1,10:0}     {2,10:0}     {3,10:0}     {4,10:0}     {5,10:0}     {6,10:0}", i, pSkala[i] - mSkala[i], pSkala[i] - vSkala[i], mSkala[i] - vSkala[i], pSkala[i], mSkala[i], vSkala[i]);
            }        
        }

        double Skala(int index, double[] quints)
        {
            double s = quints[index];
            while (s > 2.05)
                s /= 2;

            return s;

        }
    }
}