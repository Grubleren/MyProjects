using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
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

namespace FHT
{
    public partial class Form1 : Form
    {
        AxgcxCtrl gcx;
        BKData bkData;
        int N; 
        int M;

        public Form1()
        {
            InitializeComponent();
            gcx = axgcxCtrl1;
            M = 14;
            N = 1 << M;
            SetupGCX();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            float[] data= new  float[N];
            FileStream stream = new FileStream(@"c:/users/jhee/desktop/s.raw", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);


            for (int i = 0; i < N; i++)
                data[i] = reader.ReadInt16();

                FastHadamard(M, data);

            bkData.SetVector(DataDirectionType.DataDirectionZ, 1, data);

        }

        int BitReverse(int M, int num)
        {
            int result = 0;

            for (int i = 0; i < M; i++)
            {
                result = (result << 1) + (num & 1);
                num = num >> 1;
            }
            return result;
        } // BitReverse

        void FastHadamard(int M, float[] x)
        {
            int i1, k1, k2, N;
            float temp;
            N = 1 << M;
            k1 = N;

            for (int i = 0; i < N; i++)
            {
                int j = BitReverse(M, i);
                if (i < j)
                {
                    temp = x[i];
                    x[i] = x[j];
                    x[j] = temp;
                }
            }


            for (int k = 0; k < M; k++)
            {
                k2 = k1 >> 1;
                for (int j = 0; j < k2; j++)
                {
                    for (int i = j; i < N; i += k1)
                    {
                        i1 = i + k2;
                        temp = x[i] + x[i1];
                        x[i1] = x[i] - x[i1];
                        x[i] = temp;
                    }
                }
                k1 = k1 >> 1;
            }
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
            bkData = new BKData();
            gcx.detachAllData();
                bkData = new BKData();
                bkData.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Window");

                bkData.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Window");
                bkData.set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Window");


                bkData.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);

                bkData.set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);


                bkData.Initialize(N, 1, NumericFormat.NumericFormatSingle);

                bkData.XAxis.InitializeAsLinear(N, 0, (double)100/N, "");


                bkData.set_AttributeValue(buffers, buffersAttributeGroup, "function", "Autospectrum");

                bkData.set_AttributeValue(function, functionAttributeGroup, "power", true);
                bkData.set_AttributeValue(function, functionAttributeGroup, "domain", "Frequency");
                bkData.set_AttributeValue(function, functionAttributeGroup, "unit", "V²");
                bkData.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);
                bkData.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "spectralUnit", "PWR");

                bkData.set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1);
                bkData.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "Jeppe", "Programmer");

                gcx.attachData(bkData);

            IGcxAxisX xaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("XAXIS") as IGcxAxisX;
            tagDouble2 rangex = new tagDouble2();
            xaxis.AxisType = GcxAxisType.AxisLinear;
            rangex.max = 10;
            rangex.min = 0;
            xaxis.SetRange(rangex);
            IGcxAxisY yaxis = (gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            yaxis.AxisType = GcxAxisType.AxisLinear;
            range.max = 25;
            range.min = 0;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
            yaxis.range = range;
        }

    }
}
