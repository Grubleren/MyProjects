using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        BKData data;
        int recordLength;
        int fs;

        public Form1()
        {
            InitializeComponent();
            data = new BKData();
            recordLength = 1024;
            fs = 1 << 14;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitBKData();
            float[] timeSignal = new float[recordLength];
            for (int i = 0; i < recordLength; i++)
                timeSignal[i] = (float)Math.Sin(2* Math.PI / recordLength * 10 * i);
            data.SetVector(DataDirectionType.DataDirectionZ, 1, timeSignal);
        }

        private void InitBKData()
        {

            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";

            int xSize = recordLength;

            data.Initialize(xSize, 1, NumericFormat.NumericFormatSingle);

            data.XAxis.InitializeAsLinear(xSize, 0, 1.0 / fs, "s");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Bilbo");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Bilbo");
            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Notch");


            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "function", "Time");
            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "domain", "Time");
            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "unit", "V");

            data.set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);

            axgcxCtrl1.attachData(data);
            IGcxAxisY yaxix = (axgcxCtrl1.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
            tagDynamicRange range = new tagDynamicRange();
            range.min = -2;
            range.max = 2;
            range.flags = DYNAMIC_RANGE_FLAG.DR_MINMAX;
            yaxix.range = range;
        }

    }
}
