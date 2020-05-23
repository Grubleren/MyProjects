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

namespace RSTDtest
{
    public partial class Form1 : Form
    {
        int fs;
        double f1;
        double f2;
        int duration;
        int order;
        int nDecim;
        int decimFactor;
        int length;

        double[,] delayLine;
        double[] a;
        double[] b;
        double[] input;
        double[] driveSin;
        double[] outputReal;
        double[] driveCos;
        double[] outputImag;

        public Form1()
        {
            fs = 8192;
            f1 = 110.0 / fs;
            f2 = 2000.0 / fs;
            duration = 30 * fs;

            order = 7;
            nDecim = 10;
            decimFactor = 4;

            delayLine = new double[nDecim, order];
            a = new double[order + 1];
            b = new double[order + 1];

            length = 1 << 20;
            input = new double[length];
            driveSin = new double[length];
            outputReal = new double[length];
            driveCos = new double[length];
            outputImag = new double[length];

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Init();
            Heterodyne();
            Decimate();

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs;
            waveIO.SaveRealData("C:/sin.wav", outputReal, 10000);
            waveIO.SaveRealData("C:/cos.wav", outputImag, 10000);

            Close();
        }

        void Heterodyne()
        {
            for (int i = 0; i < duration; i++)
            {
                outputReal[i] = driveSin[i] * driveSin[i];
                outputImag[i] = driveSin[i] * driveCos[i];
            }
        } //Heterodyne

        void Filter(int decim, double[] input, int offsetIn, double[] output, int offsetOut, int length)
        {
            double v, y;
            int n = 0;
            for (int i = 0; i < length; i++)
            {
                v = input[i + offsetIn];
                for (int j = 0; j < order; j++)
                    v += a[j + 1] * delayLine[decim, j];

                if ((i & (decimFactor - 1)) == 0)
                {
                    y = b[0] * v;
                    for (int j = 0; j < order; j++)
                        y += b[j + 1] * delayLine[decim, j];
                    output[n + offsetOut] = y;
                    n++;
                }

                for (int j = order - 1; j >= 1; j--)
                    delayLine[decim, j] = delayLine[decim, j - 1];
                delayLine[decim, 0] = v;
            }

        } //Filter

        void Decimate()
        {
            int length = duration;
            for (int i = 0; i < nDecim; i++)
                for (int j = 0; j < order; j++)
                    delayLine[i, j] = 0.0f;

            double[] input = outputReal;
            double[] output = outputReal;
            int offsetIn = 0;
            int offsetOut = 0;
            for (int i = 0; i < nDecim; i++)
            {
                Filter(i, input, offsetIn, output, offsetOut, length);
                length = length / decimFactor;
                offsetIn = offsetOut;
                offsetOut = offsetIn + length;
            }

            length = duration;
            for (int i = 0; i < nDecim; i++)
                for (int j = 0; j < order; j++)
                    delayLine[i, j] = 0.0f;

            input = outputImag;
            output = outputImag;
            offsetIn = 0;
            offsetOut = 0;
            for (int i = 0; i < nDecim; i++)
            {
                Filter(i, input, offsetIn, output, offsetOut, length);
                length = length / decimFactor;
                offsetIn = offsetOut;
                offsetOut = offsetIn + length;
            }

        } //Decimate

        void Init()
        {

            a[1] = 4.824399;
            a[2] = -10.64609;
            a[3] = 13.73417;
            a[4] = -11.11714;
            a[5] = 5.623224;
            a[6] = -1.641968;
            a[7] = 0.2132024;

            b[0] = 0.3478958e-2;
            b[1] = -0.4541443e-2;
            b[2] = 0.7218781e-2;
            b[3] = -0.1057617e-2;
            b[4] = -0.1057617e-2;
            b[5] = 0.7218781e-2;
            b[6] = -0.4541443e-2;
            b[7] = 0.3478958e-2;

            double S = (f2 - f1) / duration;

            for (int i = 0; i < duration; i++)
            {
                driveSin[i] = Math.Sin(2 * Math.PI * (0.5 * S * i * i + f1 * i));
                driveCos[i] = Math.Cos(2 * Math.PI * (0.5 * S * i * i + f1 * i));
            }
        } //Init
    }
}


