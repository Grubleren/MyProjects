using System;
using System.Windows.Forms;
using BKDATALIBLib;
using AxGCXLib;
//using BKDATASTANDARDPLUGINSLib;
using GCXLib;
using System.Threading;


namespace WindowsFormsApplication12
{
    public partial class Form1 : Form
    {
        IBKData data = (IBKData)new BKData();
        float[] dataBuffer = new float[401];

        public Form1()
        {
            InitializeComponent();
            DefBKData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Start));
            thread.Start();
        }

        private void Start()
        {
            for (int k = 0; k < 100; k++)
            {
                for (int i = 0; i < 401; i++)
                    dataBuffer[i] = (float)(k);
                data.SetVector(DataDirectionType.DataDirectionZ, 1, dataBuffer);
                Thread.Sleep(100);
            }
        }

        private void DefBKData()
        {

            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";

            int xSize = 401;
            
            data.Initialize(xSize, 1, NumericFormat.NumericFormatSingle);

            data.XAxis.InitializeAsLinear(xSize, 0, 16, "Hz");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Bilbo");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Ch1");
            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Notch");

            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);
            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "power", true);

            //This attribute has been set for display of cursor calculation readouts.
            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "function", "Autospectrum");
            //This attribute is required for frequency correction readouts.
            data.set_AttributeValue("Function", "BKFunctionAttributeGroup", "domain", "Frequency");
            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "spectralUnit", "PWR");
            data.set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1.5);

            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "unit", "V²");

            data.set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);

            axgcxCtrl1.attachData(data);

        }
    }
}
