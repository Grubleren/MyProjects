using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BKDATALIBLib;
using AxGCXLib;
using GCXLib;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        int fs;
        BKData bkData;
        AxgcxCtrl gcx;
        public Form1()
        {
            InitializeComponent();
            bkData = new BKData();
            gcx = axgcxCtrl1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            fs = 100000*125*25;
            int len = 100000;
            double passBand = 25600;
            double stopBand = 65536 - 26500;
            int M= (int)(Math.Log(len)/Math.Log(2)+5);
            int N = 1 << M;
            FFT fft = new FFT();
            fft.Init(M, FFTFactor.IPP_FFT_DIV_INV_BY_N);
            Complex[] impResp = new Complex[N];
            Window(impResp, passBand, len);
            fft.FftForward(impResp);
            float[] power = new float[N/2];
            for (int i = 0; i < N / 2; i++)
                power[i] = (float)Complex.AbsSqr(impResp[i]);
            GraphHandler(bkData);
            UpdateGraph(N / 2, bkData, power);
        }

        private void Window(Complex[] impResp, double passBand, int len)
        {
            double pass = passBand/fs*Math.PI*2*1.2;
            for (int i = 0; i < len; i++)
                impResp[i].re = (short)(10000*(1 +-1.17213698*Math.Cos(2 * Math.PI / len * i) +0.18462471*Math.Cos(4 * Math.PI / len * i))*SinX_X(pass*(i - len / 2)));
        }

        private double SinX_X(double x)
        {
            double y;
            if (x == 0)
                return 1;

            y = Math.Sin(x) / x;

            return y;
        }
        void GraphHandler(BKData data)
        {
            data = new BKData();
            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Stirling");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Stirling");
            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Stirling");


            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);

            data.set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);

        }
        void UpdateGraph(int nLines, BKData data, float[] graphData)
        {

            data.Initialize(nLines, 1, NumericFormat.NumericFormatSingle);

            data.XAxis.InitializeAsLinear(nLines, 0, (double)fs/2 / nLines, "Hz");

            const string buffers = "Buffers";
            const string buffersAttributeGroup = "BKBuffersAttributeGroup";
            const string function = "Function";
            const string functionAttributeGroup = "BKFunctionAttributeGroup";

            data.set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

            data.set_AttributeValue(function, functionAttributeGroup, "power", (true));
            data.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
            data.set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
            data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);

            data.set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);
 
                gcx.detachAllData();
                gcx.attachData(data);
                BeginInvoke(new Action(() =>
                {
                    tagDouble2 rangex = new tagDouble2();
                    IGcxAxisX xaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("XAXIS") as IGcxAxisX;
                    rangex.max = 150000;
                    xaxis.SetRange(rangex);

                    IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
                    tagDynamicRange range = new tagDynamicRange();

                    {
                        yaxis.AxisType = GcxAxisType.AxisdB;
                        range.max = 290;
                        range.range = 150;
                        range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
                        yaxis.range = range;
                        range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
                        yaxis.range = range;
                    }
                    gcx.Invoke(new Action(() => data.SetVector(DataDirectionType.DataDirectionZ, 1, graphData)));
                    gcx.Invalidate();

                }));



    }

    }
}
