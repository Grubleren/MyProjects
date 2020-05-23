using System;
using System.Windows.Forms;
using System.Threading;
using WebXiApi;
using System.Drawing;
using AxGCXLib;
using BKDATALIBLib;

namespace WebXiApiStreamingTester
{
    public partial class Form1 : Form
    {
        const int span = 6400;
        BKData[] data = new BKData[2];
        private static int _streamId;
        private static string _streamName;
        private static int[] _sequences;
        private static string[] _messageTypes;
        private static IWebXi _webXi;
        private const string ModuleIpAddress = "localhost:1337";
        private int spectrumCount;

        public Form1()
        {
            InitializeComponent();
            data[0] = new BKData();
            data[1] = new BKData();
            InitBKData(data[0]);
            InitBKData(data[1]);
            axgcxCtrl1.attachData(data[0]);
            axgcxCtrl2.attachData(data[1]);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(StreamData));
            thread.Start();
        }

        private void StreamData()
        {

            #region Init

            Console.WriteLine(@"Initializing values...");

            // Init the different values
            _streamId = 1;
            _streamName = "UNITTEST STREAM";
            _sequences = new[] { 4, 5 };
            _messageTypes = new[] { "SequenceData" };


            // Init the webxi object
            _webXi = new WebXi(ModuleIpAddress);
            _webXi.Reporter += _webXi_Reporter;
            _webXi.DataQualityChangedEvent += _webXi_Reporter;
            _webXi.InterpretationEvent += _webXi_Reporter;
            _webXi.DebugMessageEvent += _webXi_Reporter;
            _webXi.StateChangedEvent += _webXi_Reporter;
            _webXi.StatusEvent += _webXi_Reporter;
            _webXi.TriggerEvent += _webXi_Reporter;

            #endregion

            #region Create Stream

            Console.WriteLine(@"Creating stream with ID " + _streamId + @"....");

            // Create the stream
            _webXi.Streaming.CreateStream(_streamName, _sequences, _messageTypes, true, "jhee");

            var streamIds = _webXi.Streaming.GetStreams();

            int streamId;
            if (streamIds != null)
            {
                streamId = streamIds[0];
            }
            else
            {
                return;
            }

            Console.WriteLine(@"Stream created with ID " + streamId);

            #endregion

            #region Open Stream

            Console.WriteLine(@"Opening stream...");

            _webXi.Streaming.OpenStream(_streamId);

            var url = Prefix.Streams + _streamId + "/State";
            var response = _webXi.Get(url, false, true);

            object value;
            if (response.BodyAsDictionary.TryGetValue("State", out value))
            {
                if (value.ToString().Equals("Open"))
                {
                    Console.WriteLine(@"Stream opened...");
                }
                else
                {
                    Console.WriteLine(@"Could not open stream...");
                    return;
                }
            }

            #endregion

            #region Read Values

            Console.WriteLine(@"Reading values from stream...");

            const int timeout = 2000;
            float[][] spectre;
            spectre = new float[2][];
 
            try
            {

                for (spectrumCount = 0; spectrumCount < 1000000; spectrumCount++)
                {
                    //var valuesAddedToBuffer = _webXi.Streaming.GetSequenceData(_streamId, _sequenceId, numberOfRequestedSamples, timeout, ref buffer);

                    long time;
                    var sizeOfSpectrum = _webXi.Streaming.GetSpectre(_streamId, _sequences[0], timeout, out spectre[0], out time);
                    sizeOfSpectrum = _webXi.Streaming.GetSpectre(_streamId, _sequences[1], timeout, out spectre[1], out time);

                    data[0].SetVector(DataDirectionType.DataDirectionZ, 1, spectre[0]);
                    data[1].SetVector(DataDirectionType.DataDirectionZ, 1, spectre[1]);

                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            #endregion

            #region Delete Stream

            Console.WriteLine(@"Deleting stream...");

            _webXi.Streaming.DeleteStream(_streamId, "jhee");

            url = Prefix.Streams + _streamId;
            response = _webXi.Get(url, false, true);

            if (response.BodyAsDictionary.TryGetValue("Error", out value))
            {
                if (value.ToString().Equals("Requested node not found."))
                {
                    Console.WriteLine(@"Stream was successfully deleted");
                }
                else
                {
                    Console.WriteLine(@"Stream not deleted.");
                }
            }

            #endregion

            Console.Read();
            Invoke(new Action(() => Close()));
        }

        static void _webXi_Reporter(object sender, EventArgs e)
        {
            Console.WriteLine(sender.ToString());
        }

        private void InitBKData(BKData data)
        {

            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";

            int xSize = span + 1;

            data.Initialize(xSize, 1, NumericFormat.NumericFormatSingle);

            data.XAxis.InitializeAsLinear(xSize, 0, 6400 / span, "Hz");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Bilbo");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Bilbo");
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

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            spectrumCount = int.MaxValue / 2;
        }
    }
}
