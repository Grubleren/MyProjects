using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

using Wave_IO;
using IR_calculated_from_esweep;



namespace OctaveFilters
{
    public unsafe partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double samplingFrequency = 44100;
            int M = 14;
            int N = (int)Math.Pow(2, M);
            double df = samplingFrequency / N;
            double centerFrequency = 125;
            int order = 6;
            Complex [] response = new Complex[N];

            for (int i = 0; i < 7; i++)
            {
                double fu = centerFrequency * Math.Sqrt(2);
                double fl = centerFrequency / Math.Sqrt(2);
                double fref = (fu - fl) / 2;

                for (int j = 0; j < N; j++)
                {
                    response[j].re = 0;
                    response[j].im = 0;
                }

                response[0].re = 1;
                for (int j = 1; j < N / 2; j++)
                {
                    double f = j * df;
                    response[j].re = Math.Sqrt(1 /(1 + Math.Pow(f / fref, 2 * order)));
                    response[N - j].re = response[j].re;
                }

                IppState ippState;
                ippState.State = IntPtr.Zero;
                IppWrapper.ippsFFTInitAlloc_C_64fc(ref ippState, M, FFTFactor.IPP_FFT_DIV_INV_BY_N, IppHintAlgorithm.ippAlgHintNone);
                fixed (Complex* pResponse = response)
                {
                    IppWrapper.ippsFFTInv_CToC_64fc_I(pResponse, ippState, null);
                }
                IppWrapper.ippsFFTFree_C_32fc(ippState);

                int length = 5001;
                int length_2 = length / 2;
                double[] impulseResponse = new double[length];

                impulseResponse[length_2] = 1;

                for (int j = 1; j <= length_2; j++)
                {
                    impulseResponse[length_2 + j] = response[j].re / response[0].re * Math.Cos(2 * Math.PI * (fu - fref) / samplingFrequency * j);
                    impulseResponse[length_2 - j] = impulseResponse[length_2 + j];
                }

                FileStream stream = new FileStream(((int)centerFrequency).ToString() + ".dat", FileMode.Create);
                BinaryWriter writer = new BinaryWriter(stream);

                for (int j = 0; j < length; j++)
                {
                    writer.Write(impulseResponse[j]);
                }

                writer.Close();


                centerFrequency *= 2;
                fref *= 2;
            }

        }
    }
}