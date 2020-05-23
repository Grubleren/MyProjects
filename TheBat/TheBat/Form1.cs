using System;
using System.Windows.Forms;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
using System.Threading;
using System.Net.Sockets;
using System.IO;
using System.Linq;
using System.Drawing;
using JH.Applications;

namespace TheBat
{
    public partial class Form1 : Form
    {
        int samplingFrequency;
        double dT;
        int N;
        double sweepStart;
        double sweepStop;
        double sweepTime;
        double taperLow;
        double taperHigh;
        int noPeriods;
        double beta;
        double dF;
        int delay;
        int blockSize;
        int dataLength;
        int firstSweepZero;
        int secondSweepZero;
        double sweepRate;

        NetworkStream stream;
        BinaryReader reader;
        StreamWriter writer;
        Complex[] frequencyResponse;
        int M;
        long[] frfRe;
        long[] frfIm;
        int nMsg;
        byte[] bre = null;
        byte[] bim = null;
        double frfLen;
 
        BKData data;
        AxgcxCtrl gcx;

        double sos = 34.300;


        public Form1()
        {
            InitializeComponent();
            gcx = axgcxCtrl1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            samplingFrequency = 48000;
            dT = 1.0 / samplingFrequency;
            dF = 110;
            sweepStart = 1000;
            sweepStop = 20000;
            noPeriods = 40;  // original sweep periods
            beta = dF / noPeriods;
            sweepTime = Math.Log(sweepStop / sweepStart) / beta;
            blockSize = 48000;
            dataLength = (int)Math.Ceiling(sweepTime * samplingFrequency / blockSize) * blockSize;
            sweepRate = Math.Exp(beta * dT);
            delay = 298;

            frfLen = sweepStop / dF + 1;
            M = 1 + (int)Math.Ceiling(Math.Log((int)Math.Ceiling(frfLen)) / Math.Log(2));
            N = 1 << M;
            frequencyResponse = new Complex[N];

            SetupGCX();

            Thread ti = new Thread(new ThreadStart(DataIn));
            ti.Start();
        }

        void DataIn()
        {
            while (true)
            {
                try
                {
                    SetupIoT();
                    Processing();
                }
                catch
                {
                }

                reader.Close();
                writer.Close();

                PostProcessing();
            }
        }

        void SetupIoT()
        {
            String ipAddress = "192.168.1.1";
            TcpClient client;
            client = new TcpClient();
            client.Connect(ipAddress, 7913);
            stream = client.GetStream();
            reader = new BinaryReader(stream);
            writer = new StreamWriter(stream);

            writer.Write("delay," + delay.ToString() + '\0');
            writer.Write("f0," + sweepStart.ToString() + '\0');
            writer.Write("f1," + sweepStop.ToString() + '\0');
            writer.Write("nPeriods," + noPeriods.ToString() + '\0');
            writer.Write("dF," + dF.ToString() + '\0');
            writer.Write("nFrfLines," + 100.ToString() + '\0');
            writer.Flush();


            writer.Write("start," + '\0');
            writer.Flush();
        }

        void Processing()
        {
            byte[] b = reader.ReadBytes(4);
            nMsg = BitConverter.ToInt32(b, 0);
            int countFrf = 0;
            while (nMsg > 0)
            {
                bre = reader.ReadBytes(nMsg * 8);
                bim = reader.ReadBytes(nMsg * 8);
                frfRe = new long[nMsg];
                frfIm = new long[nMsg];
                for (var i = 0; i < nMsg; i++)
                {
                    frfRe[i] = BitConverter.ToInt64(bre, i * sizeof(long));
                    frfIm[i] = BitConverter.ToInt64(bim, i * sizeof(long));
                }

                for (int i = 0; i < frfRe.Length; i++)
                {
                    frequencyResponse[(int)(sweepStart / dF) + i + countFrf].re = frfRe[i];
                    frequencyResponse[(int)(sweepStart / dF) + i + countFrf].im = frfIm[i];
                }
                countFrf += nMsg;
                Console.WriteLine("{0}   {1}", nMsg, countFrf);
                Console.WriteLine("{0}   {1}  {2}", nMsg, (int)frfRe[nMsg - 1], (int)frfIm[nMsg - 1]);

                b = reader.ReadBytes(4);
                nMsg = BitConverter.ToInt32(b, 0);
            }

        }
        private void PostProcessing()
        {

            Complex[] inverseFFTFrequencyResponse = new Complex[frequencyResponse.Length];
            for (int i = 0; i < frequencyResponse.Length; i++)
                inverseFFTFrequencyResponse[i] = frequencyResponse[i];

            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            fft.FftInverse(inverseFFTFrequencyResponse);

            Complex[] impulseResponse = new Complex[inverseFFTFrequencyResponse.Length];

            CompensateForSweep(inverseFFTFrequencyResponse, impulseResponse);
            float[] compImp = new float[impulseResponse.Length];
            for (int i = 0; i < compImp.Length; i++)
                compImp[i] = (float)(Math.Sqrt(impulseResponse[i].re * impulseResponse[i].re + impulseResponse[i].im * impulseResponse[i].im));

            data.SetVector(DataDirectionType.DataDirectionZ, 1, compImp);

            FindPeakWithinRange(compImp);

        }

        void FindPeakWithinRange(float[] impulseResponse)
        {
            double range = 15; // dB
            double tRange = 0.7; // ms
            double dt = 1000.0 / samplingFrequency;
            double max = 0;
            double t = 0;
            int i = 0;
            
            while (t < tRange)
            {
                double level = LogMagitude(impulseResponse[i]);
                if (level > max)
                {
                    max = level;
                }
                t += dt;
                i++;
            }
            Console.WriteLine("Max: {0}", max);

            bool pass = true;
            while (i < impulseResponse.Length && pass)
            {
                double level = LogMagitude(impulseResponse[i]);
                if (level > max - range)
                {
                    pass = false;
                    break;
                }
                i++;
            }
            Invoke(new Action(() =>
            {
                if (pass)
                    label1.Text = "Full speed ahead";
                else
                    label1.Text = "Stop";
            }));
        }

        double LogMagitude(double l)
        {
            return 20 * Math.Log10(l);
        }

        private void CompensateForSweep(Complex[] response, Complex[] finalResponse)
        {
            double rate = 1 / sweepRate;
            double factor = 1;
            for (int i = 0; i < finalResponse.Length; i++)
            {
                double p = (1 - factor) / beta * samplingFrequency;
                int j = (int)Math.Floor(p);
                double yl = response[j].re;
                double yu = response[j + 1].re;
                finalResponse[i].re = (yl + (yu - yl) * (p - j)) * factor;
                yl = response[j].im;
                yu = response[j + 1].im;
                finalResponse[i].im = (yl + (yu - yl) * (p - j)) * factor;
                factor *= rate;
            }
        }

        void SetupGCX()
        {
            const string buffers = "Buffers";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";
            data = new BKData();
            gcx.detachAllData();
            gcx.ClientSize = new Size(800, 400);
            for (int i = 0; i < 1; i++)
            {
                data = new BKData();
                data.set_AttributeValue(buffers, buffersAttributeGroup, "title", "A-Weighting error");
                data.set_AttributeValue(function, functionAttributeGroup, "slice", false);
                data.Initialize(N, 1, NumericFormat.NumericFormatSingle);
                data.XAxis.InitializeAsLinear(N, 0, dT, "Hz");

                data.set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                data.set_AttributeValue(function, functionAttributeGroup, "power", false);
                data.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                data.set_AttributeValue(function, functionAttributeGroup, "unit", "V/V");
                data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1.0);

                gcx.attachData(data);
            }

            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisdB;
            range.max = 130;
            range.range = 80;
            range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
            yaxis.range = range;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

    }
}

