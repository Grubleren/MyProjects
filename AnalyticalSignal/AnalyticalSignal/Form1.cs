using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        double sumXM = 0;
        double sumYM = 0;
        double sumX2M = 0;
        double sumY2M = 0;
        double sumXYM = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int fs = 48000;
            int nData = fs;
            int nCoeff = 501;
            int nSec = 60 * 4;
            int delay = nCoeff / 2;

            double[] hilbertCoeff = new double[nCoeff];
            double[] dIn = new double[nData];
            double[] dOut = new double[nData];
            double[] dReal = new double[nData];
            double[] dImag = new double[nData];

            StreamReader stream = new StreamReader(@"C:\Users\JHee\MyProjects\Remez\hilbert.txt");
            int i = 0;
            while (!stream.EndOfStream)
            {
                hilbertCoeff[i] = double.Parse(stream.ReadLine());
                i++;
            }
            stream.Close();

            FileStream fStream = new FileStream(@"C:\Users\JHee\Desktop/watermusic\w2.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(fStream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);

            FileStream streamDelay = new FileStream("c:/users/jhee/delay.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerDelay = new BinaryWriter(streamDelay);
            fStream.Seek(waveIO.DataStart, SeekOrigin.Begin);

            for (i = 0; i < delay; i++)
                writerDelay.Write((short)0);

            for (i = 0; i < nSec - 1; i++)
            {
                waveIO.ReadSamples(reader, dIn);
                for (int j = 0; j < nData; j++)
                    writerDelay.Write((short)(dIn[j] * 1.0 / (1 << 16)));
            }
            waveIO.ReadSamples(reader, dIn);
            for (int j = 0; j < nData - delay; j++)
                writerDelay.Write((short)(dIn[j] * 1.0 / (1 << 16)));

            writerDelay.Close();


            FileStream streamHilbert = new FileStream("c:/users/jhee/hilbert.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerHilbert = new BinaryWriter(streamHilbert);
            fStream.Seek(waveIO.DataStart, SeekOrigin.Begin);

            double[] dOutr = new double[dIn.Length];
            double[] delayCoeff = new double[501];
            delayCoeff[250] = 1;
            FIR fir = new FIR();
            fir.Init(hilbertCoeff, nCoeff);
            FIR fir1 = new FIR();
            fir1.Init(delayCoeff, nCoeff);

            for (i = 0; i < nSec; i++)
            {
                waveIO.ReadSamples(reader, dIn);
                fir1.Fir(dIn, dOutr, dIn.Length);
                fir.Fir(dIn, dOut, dIn.Length);
                for (int j = 0; j < nData; j++)
                    writerHilbert.Write((short)(Math.Sqrt(dOut[j] *dOut[j] +dOutr[j] *dOutr[j]) * 1.0 / (1 << 16)));
            }
            fir.Free();
            writerHilbert.Close();

            reader.Close();

            FileStream streamReal = new FileStream("c:/users/jhee/delay.raw", FileMode.Open, FileAccess.Read);
            BinaryReader readReal = new BinaryReader(streamReal);
            FileStream streamImag = new FileStream("c:/users/jhee/hilbert.raw", FileMode.Open, FileAccess.Read);
            BinaryReader readImag = new BinaryReader(streamImag);
            FileStream streamPhase = new FileStream("c:/users/jhee/phase.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerPhase = new BinaryWriter(streamPhase);
            FileStream streamMag = new FileStream("c:/users/jhee/mag.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writerMag = new BinaryWriter(streamMag);

            double phr = 0;
            double phase = 0;
            double magr = 0;

            int nAvgP = fs * 10;
            int nAvgM = fs;
            double[] dlP = new double[nAvgP];
            double[] dlM = new double[nAvgM];
            int wiP = 0;
            int wiM = 0;
            double ps = 0;
            double ms = 0;
            double psr = 0;
            double msr = 0;
            int count = 0;
            double minm = double.MaxValue;

            for (i = 0; i < nSec; i++)
            {
                for (int j = 0; j < nData; j++)
                {
                    double re = readReal.ReadInt16();
                    double im = readImag.ReadInt16();
                    double ph = Math.Atan2(im, re);
                    double mag = 10 * Math.Log10(re * re + im * im);
                    if (double.IsNegativeInfinity(mag))
                        mag = magr;
                    
                    double dp = ph - phr;
                    phr = ph;
                    if (dp > Math.PI)
                        dp -= 2 * Math.PI;
                    else if (dp < -Math.PI)
                        dp += 2 * Math.PI;
                    phase += dp;

                    double pl = dlP[wiP];
                    dlP[wiP] = phase;
                    ps += phase - pl;
                    wiP = wiP == nAvgP - 1 ? 0 : wiP + 1;
                    writerPhase.Write((short)(-(ps - psr) / nAvgP * fs / 2 / Math.PI * 10));

                    if (count == nAvgM)
                    {
                        sumXM = 0;
                        sumYM = 0;
                        sumX2M = 0;
                        sumY2M = 0;
                        sumXYM = 0;

                        for (int k = 0; k < nAvgM; k++)
                        {
                            sumXM += k;
                            sumYM += dlM[k];
                            sumX2M += (double)k * k;
                            sumY2M += dlM[k] * dlM[k];
                            sumXYM += k * dlM[k];
                        }
                    }

                    double ml = dlM[wiM];
                    dlM[wiM] = mag;
                    wiM = wiM == nAvgM - 1 ? 0 : wiM + 1;

                    ms = slopeM(dlM.Length, count, mag, ml);
                    count++;
                    
                    double m = -1.0 / (ms * fs) * 60;
                    if (m > 6)
                        m = 6;
                    if (m < 0)
                        m = 0;
                    writerMag.Write((short)(m * 5000));
                    if (m > 0 && m < minm)
                        minm = m;

                    psr = ps;
                    msr = ms;
                    magr = mag;
                }
            }
            Console.WriteLine(minm);
            writerPhase.Close();
            writerMag.Close();

            Close();
        }

        private double slopeM(int n, int i, double newest, double oldest)
        {

            sumXM += n;
            sumYM += newest - oldest;
            sumX2M += (double)i * i - (double)(i-n)*(i-n);
            sumY2M += newest * newest - oldest * oldest;
            sumXYM += i * newest - (i - n) * oldest;

            return (n * sumXYM - sumXM * sumYM) / (n * sumX2M - sumXM * sumXM);
        }
    }
}