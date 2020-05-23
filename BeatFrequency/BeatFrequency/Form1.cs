using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using JH.Applications;
using System.Net;
using System.IO;
using System.Threading;
using NAudio.Wave;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
using System.Runtime.InteropServices;

namespace BeatFrequency
{
    public partial class Form1 : Form
    {

        int M;
        int N;
        int fs;
        int fsnew;
        int delta;
        double bf;
        int intv ;

        AxgcxCtrl gcx;
        BKData[] bkData;
        WebResponse response;
        Stream streamNet;
        double[][] input = new double[2][];
        Thread thread;
        MediaPlayer player;
        public Form1()
        {
            InitializeComponent();
            for (int i = 0; i < 2; i++)
            {
                input[i] = new double[10000];
            }
            M = 12;
            N = 1 << M;
            fsnew = 100;
            fs = 44100;
            delta = fs / fsnew;
            bf = 120;
            intv = 100;
            gcx = axgcxCtrl1;
            SetupGCX();
            player = new MediaPlayer();
            player.InitPlayer(2, fs, 4000, 20000);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            WebRequest request = WebRequest.Create("http://live-icy.gss.dr.dk/A/A25H.mp3");
            response = request.GetResponse();
            streamNet = response.GetResponseStream();

            thread = new Thread(new ThreadStart(Go));
            thread.Start();

        }

        void Go()
        {
            FileStream streamOut = new FileStream("c:/users/jhee/raw.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(streamOut);
            int count = 0;
            int i = 0;
            int sec = 0;
            Queue<double> queue = new Queue<double>();
            for (int j = 0; j < N - intv; j++)
                queue.Enqueue(0);
            Complex[] dataC = new Complex[N];
            float[] autospec = new float[N];
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);

            IMp3FrameDecompressor decompressor;
            Mp3Frame frame;
            byte[] buffer = new byte[1 << 16];

            ReadFullyStream stNet = new ReadFullyStream(streamNet);
            frame = Mp3Frame.LoadFromStream(stNet);
            decompressor = CreateFrameDecompressor(frame);
            int nBytes = decompressor.DecompressFrame(frame, buffer, 0);
                     
            while (true)
            {
                frame = Mp3Frame.LoadFromStream(stNet);
                if (frame != null)
                {
                    nBytes = decompressor.DecompressFrame(frame, buffer, 0);

                    //byte[] buf = new byte[nBytes];
                    //for (int j = 0; j < nBytes; j++)
                    //    buf[j] = buffer[j];
                    //    writer.Write(buf);
                    //    streamOut.Flush();

                    int nInput = nBytes / 4;

                    for (int j = 0; j < 2; j++)
                    {
                        for (int i1 = 0; i1 < nInput; i1++)
                        {
                            input[j][i1] = (short)((buffer[4 * i1 + 2 * j + 1] << 8) | buffer[4 * i1 + 2 * j]);
                        }

                    }

                    bool result;

                   result = player.Play(nBytes, buffer);
                    

                    for (int i1 = 0; i1 < nInput; i1++)
                    {
                        double x = input[0][i1] * 1e-5;

                        if (count == delta - 1)
                        {
                            queue.Enqueue(x);
                            if (i == intv-1)
                            {
                                sec++;
                                for (int j = 0; j < N; j++)
                                {

                                    dataC[j].re = queue.ElementAt<double>(j);
                                    dataC[j].im = 0;
                                }
                                for (int j = 0; j < intv; j++)
                                    queue.Dequeue();
                    
                                fft.FftForward(dataC);
                                for (int j = N / 2; j < N; j++)
                                {
                                    dataC[j].re = 0;
                                    dataC[j].im = 0;
                                }
                                fft.FftInverse(dataC);
                                for (int j = 0; j < N; j++)
                                {
                                    dataC[j].re = (Math.Sqrt(dataC[j].re * dataC[j].re + dataC[j].im * dataC[j].im))*(1-Math.Cos(2*Math.PI/N*i));
                                    dataC[j].im = 0;
                                }
                                fft.FftForward(dataC);
                                for (int j = 0; j < N; j++)
                                {
                                    autospec[j] = (float)(dataC[j].re * dataC[j].re + dataC[j].im * dataC[j].im);
                                }
                                double max = 0;
                                int maxi = 0;
                                for (int j = 65; j < 100; j++)
                                {
                                    if (autospec[j] > max)
                                    {
                                        max = autospec[j];
                                        maxi = j;
                                    }
                                }
                                for (int j = 130; j < 200; j++)
                                {
                                    if (autospec[j] > max)
                                    {
                                        max = autospec[j];
                                        maxi = j;
                                    }
                                }

                                double l0 = Math.Sqrt(autospec[maxi - 1]);
                                double l1 = Math.Sqrt(autospec[maxi]);
                                double l2 = Math.Sqrt(autospec[maxi + 1]);

                                double xi1 =  (l1/l0 -2)/(1+l1/l0) + maxi; 
                                double xi2 =  (2 - l1/l2)/(1+l1/l2) + maxi; 
                                double xi = (xi1+xi2)/2;
                                bf = (double)xi / N * 100 * 60;
                                if (maxi >= 130)
                                    bf /= 2;
                                Invoke(new Action(() => label1.Text = sec.ToString() +"    "+bf.ToString("0.0")));
                                bkData[0].SetVector(DataDirectionType.DataDirectionZ, 1, autospec);
                                i = -1;
                            }
                            i++;
                            count = -1;
                        }
                        count++;
                    }
                }
                else
                {
                    Console.WriteLine("Frame error");
                    Thread.Sleep(1000);

                    streamNet.Close();
                    response.Close();

                    WebRequest request = WebRequest.Create("http://live-icy.gss.dr.dk/A/A04H.mp3");
                    response = request.GetResponse();
                    streamNet = response.GetResponseStream();

                    stNet = new ReadFullyStream(streamNet);
                    frame = Mp3Frame.LoadFromStream(stNet);
                    decompressor = CreateFrameDecompressor(frame);
                    nBytes = decompressor.DecompressFrame(frame, buffer, 0);
                }
            }
        }

        private static IMp3FrameDecompressor CreateFrameDecompressor(Mp3Frame frame)
        {
            WaveFormat waveFormat = new Mp3WaveFormat(frame.SampleRate, frame.ChannelMode == ChannelMode.Mono ? 1 : 2,
                frame.FrameLength, frame.BitRate);
            return new AcmMp3FrameDecompressor(waveFormat);
        }

        void SetupGCX()
        {
            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";
            bkData = new BKData[1];
            gcx.detachAllData();
            for (int i = 0; i < 1; i++)
            {
                bkData[i] = new BKData();
                bkData[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Window");

                bkData[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Window");
                bkData[i].set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Window");


                bkData[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);

                bkData[i].set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);


                bkData[i].Initialize(N, 1, NumericFormat.NumericFormatSingle);

                bkData[i].XAxis.InitializeAsLinear(N, 0, (double)(60*fsnew) / N, "");


                bkData[i].set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                bkData[i].set_AttributeValue(function, functionAttributeGroup, "power", true);
                bkData[i].set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                bkData[i].set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
                bkData[i].set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);
                bkData[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "spectralUnit", "PWR");

                bkData[i].set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);
                bkData[i].set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "Jeppe", "Programmer");

                gcx.attachData(bkData[i]);
            }

            IGcxAxisX xaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("XAXIS") as IGcxAxisX;
            tagDouble2 rangex = new tagDouble2();
            xaxis.AxisType = GcxAxisType.AxisLinear;
            rangex.max = 5*60;
            rangex.min = 0;
            xaxis.SetRange(rangex);
            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisLinear;
            range.max = 0.15;
            range.min = 0;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

    }
}
