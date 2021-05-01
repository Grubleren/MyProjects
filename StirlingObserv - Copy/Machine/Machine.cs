using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace JH.Applications
{
    public unsafe partial class Machine : Form
    {
        public class BindingSourceObject
        {
            FunctionBlock functionBlock;

            public BindingSourceObject(FunctionBlock functionBlock)
            {
                this.functionBlock = functionBlock;
            }

            public AnalysisType Subscriber
            {
                get { return functionBlock.analysisType; }
            }
            public AnalysisType Publisher
            {
                get { return functionBlock.Publisher; }
                set { functionBlock.Publisher = value; }
            }
            public string DataType
            {
                get { return functionBlock.DataType; }
                set { functionBlock.DataType = value; }
            }
        }

        BindingSource bindingSource = new BindingSource();

        public FunctionBlocks functionBlocks;

        public SoundCardSetup soundCardSetup;
        public SoundCardSetup playBackSetup;
        GeneratorSetup generatorSetup;
        AfilterSetup aFilterSetup;
        UpsamplingSetup upsamplingSetup;
        UpsamplingSetup upsampling441480Setup;
        FftAdapterSetup fftAdaptorSetup;
        TsrSetup tsrSetup;
        FftSetup fftSetup;
        CpbSetup cpbSetup1;
        CpbSetup cpbSetup3;
        CpbSetup cpbSetup12;
        DetectorBankSetup detectorsSetup1;
        DetectorBankSetup detectorsSetup3;
        DetectorBankSetup detectorsSetup12;
        StatisticsSetup statisticsSetup;
        BBDetectorSetup bbDetectorSetup;
        DefaultSetup graphAdapterSetup;
        DefaultSetup valueAdapterSetup;
        DisplaySetup graphSetup;
        DisplaySetup valueSetup;

        int M;

        SoundCardDialog soundCardDialog;
        PlayBackDialog playBackDialog;
        GeneratorDialog generatorDialog;
        AfilterDialog afilterDialog;
        UpsamplingDialog upsamplingDialog;
        FftAdapterDialog fftAdapterDialog;
        FftDialog fftDialog;
        Cpb1Dialog cpb1Dialog;
        Cpb3Dialog cpb3Dialog;
        StatisticsDialog statisticsDialog;
        BBDialog bBDialog;

        void SoundCardCallBack(bool value)
        {
            checkBox1.Checked = value;
        }
        
        [DllImport("DLL2.dll")]
        public static extern Status InitWin(int a, int b, int* c);

        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool InitPlayer(int nChannels, int bufLen, int fs);
        public unsafe Machine()
        {
            SoundCardDelegate soundCardCallback =  SoundCardCallBack;

            InitializeComponent();
            //InitPlayer(1, 57, 86);
            //int c = 27;

            //InitWin(1,2,&c);

            //KeyPreview = true;

            InitDisplay();

            functionBlocks = new FunctionBlocks();

            functionBlocks.Add(new FunctionBlockHandler(), AnalysisType.FBHandler);
            functionBlocks.Add(new SoundCard(soundCardCallback), AnalysisType.Soundcard);
            functionBlocks.Add(new PlayBack(), AnalysisType.Playback);
            functionBlocks.Add(new Generator(), AnalysisType.Generator);
            functionBlocks.Add(new Afilter(), AnalysisType.AWeighting);
            functionBlocks.Add(new Upsampling(), AnalysisType.Upsampling);
            functionBlocks.Add(new Upsampling441480(), AnalysisType.Upsampling441480);
            functionBlocks.Add(new FftAdapter(), AnalysisType.FFTAdapter);
            functionBlocks.Add(new FftAnalysis(), AnalysisType.FFTAnalysis);
            functionBlocks.Add(new TsrAnalysis(), AnalysisType.TSRAnalysis);
            functionBlocks.Add(new CpbAnalysis(), AnalysisType.OctaveAnalysis);
            functionBlocks.Add(new DetectorBank(), AnalysisType.OctaveDetectorBank);
            functionBlocks.Add(new CpbAnalysis(), AnalysisType.ThirdOctaveAnalysis);
            functionBlocks.Add(new DetectorBank(), AnalysisType.ThirdOctaveDetectorBank);
            functionBlocks.Add(new CpbAnalysis(), AnalysisType.TwelfthOctaveAnalysis);
            functionBlocks.Add(new DetectorBank(), AnalysisType.TwelfthOctaveDetectorBank);
            functionBlocks.Add(new Statistics(), AnalysisType.Statistics);
            functionBlocks.Add(new BBDetector(), AnalysisType.BroadbandDetector);
            functionBlocks.Add(new GraphAdapter(), AnalysisType.GraphAdapter);
            functionBlocks.Add(new GraphHandler(), AnalysisType.Graph);
            functionBlocks.Add(new GraphAdapter(), AnalysisType.ValueAdapter);
            functionBlocks.Add(new ValueHandler(), AnalysisType.Value);
            functionBlocks.Add(new CursorHandler(), AnalysisType.ValueCursor);


            soundCardSetup = new SoundCardSetup();
            playBackSetup = new SoundCardSetup();
            generatorSetup = new GeneratorSetup();
            fftAdaptorSetup = new FftAdapterSetup();
            upsamplingSetup = new UpsamplingSetup();
            upsampling441480Setup = new UpsamplingSetup();
            fftSetup = new FftSetup();
            tsrSetup = new TsrSetup();
            aFilterSetup = new AfilterSetup();
            cpbSetup1 = new CpbSetup();
            cpbSetup3 = new CpbSetup();
            cpbSetup12 = new CpbSetup();
            detectorsSetup1 = new DetectorBankSetup();
            detectorsSetup3 = new DetectorBankSetup();
            detectorsSetup12 = new DetectorBankSetup();
            statisticsSetup = new StatisticsSetup();
            bbDetectorSetup = new BBDetectorSetup();
            graphAdapterSetup = new DefaultSetup();
            valueAdapterSetup = new DefaultSetup();
            graphSetup = new DisplaySetup();
            valueSetup = new DisplaySetup();

            soundCardDialog = new SoundCardDialog(this);
            playBackDialog = new PlayBackDialog(this);
            generatorDialog=new GeneratorDialog(this);
            afilterDialog=new AfilterDialog(this);
            upsamplingDialog=new UpsamplingDialog(this);
            fftAdapterDialog=new FftAdapterDialog(this);
            fftDialog=new FftDialog(this);
            cpb1Dialog=new Cpb1Dialog(this);
            cpb3Dialog=new Cpb3Dialog(this);
            statisticsDialog = new StatisticsDialog(this);
            bBDialog=new BBDialog(this);

            Setup();

            UpdateSettings(dataGridView);

            Reset();

            bool testing = false;
            if (testing)
            {
                Assembly testDll = Assembly.LoadFile(@"C:\Users\JHee\MyProjects\StirlingObserv\Test\bin\Release\test.dll");
                Type testType = testDll.GetExportedTypes()[0];
                object test = Activator.CreateInstance(testType, new object[] { this });
                MethodInfo method = testType.GetMethod("run");
                ThreadStart threadStart = delegate() { method.Invoke(test, null); };
                Thread testThread = new Thread(new ThreadStart(threadStart));
                testThread.Start();
            }
        }

        void Reset()
        {
            foreach (DictionaryEntry entry in functionBlocks)
                ((FunctionBlock)entry.Value).Reset();
        }

        private void InitDisplay()
        {

        }

        void Setup()
        {
            int samplingFrequency = 48000;
            M = 10;
            int soundBufferLength = 4800;

            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).Init(button3, button4, button10);

            tsrSetup.M = 27;
            functionBlocks[AnalysisType.TSRAnalysis].Settings = tsrSetup;

            soundCardSetup.length = soundBufferLength;
            soundCardSetup.samplingFrequency = samplingFrequency;
            soundCardSetup.sesitivity = 1;
            soundCardSetup.nChannels = 1;
            functionBlocks[AnalysisType.Soundcard].Settings = soundCardSetup;

            playBackSetup.length = soundBufferLength;
            playBackSetup.path = Environment.CurrentDirectory + @"\Coriolan.wav";
            playBackSetup.delay = 20;
            playBackSetup.sesitivity = 1;
            playBackSetup.nChannels = 2;
            functionBlocks[AnalysisType.Playback].Settings = playBackSetup;

            generatorSetup.samplingFrequency = samplingFrequency;
            generatorSetup.frequency = 1000;
            generatorSetup.level = (int)(1000 * Math.Sqrt(2));
            generatorSetup.generatorType = GeneratorType.WhiteNoise;
            generatorSetup.length = soundBufferLength;
            generatorSetup.delay = 1;
            functionBlocks[AnalysisType.Generator].Settings = generatorSetup;

            aFilterSetup.length = soundCardSetup.length;
            functionBlocks[AnalysisType.AWeighting].Settings = aFilterSetup;

            upsamplingSetup.length = soundBufferLength;
            functionBlocks[AnalysisType.Upsampling].Settings = upsamplingSetup;

            upsampling441480Setup.length = 4410;
            functionBlocks[AnalysisType.Upsampling441480].Settings = upsampling441480Setup;

            fftAdaptorSetup.length = (1 << M);
            fftAdaptorSetup.overlap = 2;
            functionBlocks[AnalysisType.FFTAdapter].Settings = fftAdaptorSetup;

            fftSetup.M = M;
            fftSetup.averagingType = FftAnalysis.AveragingType.Exponential;
            fftSetup.numberOfAverages = 10;
            fftSetup.type = 0;
            functionBlocks[AnalysisType.FFTAnalysis].Settings = fftSetup;

            cpbSetup1.length = soundBufferLength;
            cpbSetup1.samplingFrequency = samplingFrequency;
            cpbSetup1.lowFrequency = 31;
            cpbSetup1.highFrequency = 8000;
            cpbSetup1.filterType = OctaveFilterType.Octave;
            functionBlocks[AnalysisType.OctaveAnalysis].Settings = cpbSetup1;

            cpbSetup3.length = soundBufferLength;
            cpbSetup3.samplingFrequency = samplingFrequency;
            cpbSetup3.lowFrequency = 25;
            cpbSetup3.highFrequency = 10000;
            cpbSetup3.filterType = OctaveFilterType.ThirdOctave;
            functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings = cpbSetup3;

            cpbSetup12.length = soundBufferLength;
            cpbSetup12.samplingFrequency = 48802;
            cpbSetup12.lowFrequency = 50;
            cpbSetup12.highFrequency = 5000;
            cpbSetup12.filterType = OctaveFilterType.TwelfthOctave;
            functionBlocks[AnalysisType.TwelfthOctaveAnalysis].Settings = cpbSetup12;

            detectorsSetup1.N = 2000;
            detectorsSetup1.samplingFrequency = samplingFrequency;
            detectorsSetup1.nDetectors = 9;
            functionBlocks[AnalysisType.OctaveDetectorBank].Settings = detectorsSetup1;

            detectorsSetup3.N = 250;
            detectorsSetup3.samplingFrequency = samplingFrequency;
            detectorsSetup3.nDetectors = 27;
            functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings = detectorsSetup3;

            detectorsSetup12.N = 250;
            detectorsSetup12.samplingFrequency = samplingFrequency;
            detectorsSetup12.nDetectors = 81;
            functionBlocks[AnalysisType.TwelfthOctaveDetectorBank].Settings = detectorsSetup12;

            statisticsSetup.nClass = 200;
            statisticsSetup.range = 2000;
            functionBlocks[AnalysisType.Statistics].Settings = statisticsSetup;

            bbDetectorSetup.N = 2000;
            bbDetectorSetup.samplingFrequency = samplingFrequency;
            functionBlocks[AnalysisType.BroadbandDetector].Settings = bbDetectorSetup;

            functionBlocks[AnalysisType.GraphAdapter].Settings = graphAdapterSetup;

            functionBlocks[AnalysisType.ValueAdapter].Settings = valueAdapterSetup;

            graphSetup.gcx = axgcxCtrl1;
            functionBlocks[AnalysisType.Graph].Settings = graphSetup;
            valueSetup.label = label1;
            functionBlocks[AnalysisType.Value].Settings = valueSetup;

        }

        public void UpdateSettings(DataGridView gridView)
        {
            dataGridView = gridView;
            AnalysisType[] analysisTypes = new AnalysisType[]{ 
                                                AnalysisType.AWeighting,
                                                AnalysisType.Upsampling,
                                                AnalysisType.Upsampling441480,
                                                AnalysisType.FFTAdapter,
                                                AnalysisType.FFTAnalysis,
                                                AnalysisType.TSRAnalysis,
                                                AnalysisType.OctaveAnalysis,
                                                AnalysisType.OctaveDetectorBank,
                                                AnalysisType.ThirdOctaveAnalysis,
                                                AnalysisType.ThirdOctaveDetectorBank,
                                                AnalysisType.TwelfthOctaveAnalysis,
                                                AnalysisType.TwelfthOctaveDetectorBank,
                                                AnalysisType.Statistics,
                                                AnalysisType.BroadbandDetector,
                                                AnalysisType.GraphAdapter,
                                                AnalysisType.Graph,
                                                AnalysisType.ValueAdapter,
                                                AnalysisType.Value};

            for (int i = 0; i < functionBlocks.Count - 5; i++)
                bindingSource.Add(new BindingSourceObject((FunctionBlock)functionBlocks[analysisTypes[i]]));

            // Initialize the DataGridView.
            dataGridView.AutoGenerateColumns = false;
            dataGridView.AutoSize = false;
            dataGridView.AllowUserToResizeColumns = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToOrderColumns = false;
            dataGridView.RowHeadersVisible = false;
            dataGridView.Font = new System.Drawing.Font("Ariel", 10.0f, System.Drawing.FontStyle.Regular);
            dataGridView.DataSource = bindingSource;
            dataGridView.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.Fill);

            // Initialize and add a text box column.
            DataGridViewColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Subscriber";
            column.Name = "Subscriber";
            column.Width = 180;
            dataGridView.Columns.Add(column);

            DataGridViewComboBoxColumn combo = new DataGridViewComboBoxColumn();
            combo.DataSource = new AnalysisType[]{ 
                                                AnalysisType.Soundcard,
                                                AnalysisType.Playback,
                                                AnalysisType.Generator,
                                                AnalysisType.AWeighting,
                                                AnalysisType.Upsampling,
                                                AnalysisType.Upsampling441480,
                                                AnalysisType.FFTAdapter,
                                                AnalysisType.FFTAnalysis,
                                                AnalysisType.TSRAnalysis,
                                                AnalysisType.OctaveAnalysis,
                                                AnalysisType.OctaveDetectorBank,
                                                AnalysisType.ThirdOctaveAnalysis,
                                                AnalysisType.ThirdOctaveDetectorBank,
                                                AnalysisType.TwelfthOctaveAnalysis,
                                                AnalysisType.TwelfthOctaveDetectorBank,
                                                AnalysisType.Statistics,
                                                AnalysisType.BroadbandDetector,
                                                AnalysisType.GraphAdapter,
                                                AnalysisType.ValueAdapter,
                                                AnalysisType.None};
            combo.DataPropertyName = "Publisher";
            combo.Name = "Publisher";
            combo.Width = 160;
            dataGridView.Columns.Add(combo);

            combo = new DataGridViewComboBoxColumn();
            string[] dataSource1 = new string[] { "", "All", "Linear", "Exponential", "Time", "Inst", "Autospectrum", "Autocorrelation", "AutocorrelationII", "Count", "FRF", "Autospectrum1", "Autospectrum2", "Distribution", "Distribution1", "200", "1000", };
            string[] dataSource = new string[dataSource1.Length+ DisplayComponent.cpb3Freq.Length];
            for (int i = 0; i < dataSource1.Length; i++)
                dataSource[i] = dataSource1[i];
            for (int i = 0; i < DisplayComponent.cpb3Freq.Length; i++)
                dataSource[i+dataSource1.Length] = DisplayComponent.cpb3Freq[i];
            combo.DataSource = dataSource;
            combo.DataPropertyName = "DataType";
            combo.Name = "DataType";
            combo.Width = 120;
            dataGridView.Columns.Add(combo);

            int h = dataGridView.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            h += dataGridView.ColumnHeadersHeight;
            int w = dataGridView.Columns.GetColumnsWidth(DataGridViewElementStates.Visible);
            dataGridView.Height = h;
            dataGridView.Width = w;
            dataGridView.ScrollBars = ScrollBars.None;
            dataGridView.EditMode = DataGridViewEditMode.EditOnEnter;

            functionBlocks[AnalysisType.AWeighting].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.Upsampling].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.Upsampling441480].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.FFTAdapter].Publisher = AnalysisType.Upsampling;
            functionBlocks[AnalysisType.FFTAnalysis].Publisher = AnalysisType.FFTAdapter;
            functionBlocks[AnalysisType.TSRAnalysis].Publisher = AnalysisType.Soundcard;
            functionBlocks[AnalysisType.OctaveAnalysis].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.OctaveDetectorBank].Publisher = AnalysisType.OctaveAnalysis;
            functionBlocks[AnalysisType.ThirdOctaveAnalysis].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Publisher = AnalysisType.ThirdOctaveAnalysis;
            functionBlocks[AnalysisType.TwelfthOctaveAnalysis].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.TwelfthOctaveDetectorBank].Publisher = AnalysisType.TwelfthOctaveAnalysis;
            functionBlocks[AnalysisType.Statistics].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.BroadbandDetector].Publisher = AnalysisType.Playback;
            functionBlocks[AnalysisType.GraphAdapter].Publisher = AnalysisType.TSRAnalysis;
            functionBlocks[AnalysisType.Graph].Publisher = AnalysisType.GraphAdapter;
            functionBlocks[AnalysisType.ValueAdapter].Publisher = AnalysisType.BroadbandDetector;
            functionBlocks[AnalysisType.Value].Publisher = AnalysisType.ValueAdapter;
            functionBlocks[AnalysisType.ValueCursor].Publisher = AnalysisType.Graph;

            functionBlocks[AnalysisType.AWeighting].DataType = "";
            functionBlocks[AnalysisType.Upsampling].DataType = "";
            functionBlocks[AnalysisType.Upsampling441480].DataType = "";
            functionBlocks[AnalysisType.FFTAdapter].DataType = "";
            functionBlocks[AnalysisType.FFTAnalysis].DataType = "";
            functionBlocks[AnalysisType.TSRAnalysis].DataType = "";
            functionBlocks[AnalysisType.OctaveAnalysis].DataType = "";
            functionBlocks[AnalysisType.OctaveDetectorBank].DataType = "All";
            functionBlocks[AnalysisType.ThirdOctaveAnalysis].DataType = "";
            functionBlocks[AnalysisType.ThirdOctaveDetectorBank].DataType = "All";
            functionBlocks[AnalysisType.TwelfthOctaveAnalysis].DataType = "";
            functionBlocks[AnalysisType.TwelfthOctaveDetectorBank].DataType = "All";
            functionBlocks[AnalysisType.Statistics].DataType = "";
            functionBlocks[AnalysisType.BroadbandDetector].DataType = "";
            functionBlocks[AnalysisType.GraphAdapter].DataType = "Time";
            functionBlocks[AnalysisType.Graph].DataType = "200";
            functionBlocks[AnalysisType.ValueAdapter].DataType = "Exponential";
            functionBlocks[AnalysisType.Value].DataType = "1000";
            functionBlocks[AnalysisType.ValueCursor].DataType = "1000";

            ((GraphHandler)functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;

        }

        protected void display_previewKey(object sender, PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = true;
        }

        protected void display_keyDown(object sender, KeyEventArgs e)
        {
        }

        void button1_Click(object sender, EventArgs e)
        {
            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).StartSound();
        }

        void button2_Click(object sender, EventArgs e)
        {
            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).StartPlay();
        }

        void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            DataGridView view = sender as DataGridView;
            view.CommitEdit(DataGridViewDataErrorContexts.Commit);
            ((GraphHandler)functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;
        }

        void button5_Click(object sender, EventArgs e)
        {
            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).StopSound();
        }

        void button6_Click(object sender, EventArgs e)
        {
            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).StopPlay();
        }

        void Reset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        void StopGenerator_Click(object sender, EventArgs e)
        {
            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).StopGenerator();
        }

        void StartGenerator_Click(object sender, EventArgs e)
        {
            ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).StartGenerator();
        }

        void textBox1_Enter(object sender, KeyEventArgs e)
        {
            if (e.KeyValue != 13)
                return;

            try
            {
                ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).PauseSound();
                ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).PausePlay();
                Thread.Sleep(100);

                M = 10;
                if (M < 2) M = 2;

                FftAdapterSetup setup1 = functionBlocks[AnalysisType.FFTAdapter].Settings as FftAdapterSetup;
                setup1.length = 1 << M;
                functionBlocks[AnalysisType.FFTAdapter].Settings = setup1;

                FftSetup setup2 = functionBlocks[AnalysisType.FFTAnalysis].Settings as FftSetup;
                setup2.M = M;
                functionBlocks[AnalysisType.FFTAnalysis].Settings = setup2;
                ((GraphHandler)functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;

                ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).ContinueSound();
                ((FunctionBlockHandler)functionBlocks[AnalysisType.FBHandler]).ContinuePlay();

            }
            catch
            {

            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (soundCardDialog.IsDisposed)
                soundCardDialog = new SoundCardDialog(this);
            DisplayDialog(soundCardDialog);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            if (playBackDialog.IsDisposed)
                playBackDialog = new PlayBackDialog(this);
            DisplayDialog(playBackDialog);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            if (generatorDialog.IsDisposed)
                generatorDialog = new GeneratorDialog(this);
            DisplayDialog(generatorDialog);
        }

        private void label6_Click(object sender, EventArgs e)
        {
            if (afilterDialog.IsDisposed)
                afilterDialog = new AfilterDialog(this);
            DisplayDialog(afilterDialog);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            if (upsamplingDialog.IsDisposed)
                upsamplingDialog = new UpsamplingDialog(this);
            DisplayDialog(upsamplingDialog);
        }

        private void label8_Click(object sender, EventArgs e)
        {
            if (fftAdapterDialog.IsDisposed)
                fftAdapterDialog = new FftAdapterDialog(this);
            DisplayDialog(fftAdapterDialog);
        }

        private void label9_Click(object sender, EventArgs e)
        {
            if (fftDialog.IsDisposed)
                fftDialog = new FftDialog(this);
            DisplayDialog(fftDialog);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            if (cpb1Dialog.IsDisposed)
                cpb1Dialog = new Cpb1Dialog(this);
            DisplayDialog(cpb1Dialog);
        }

        private void label11_Click(object sender, EventArgs e)
        {
            if (cpb3Dialog.IsDisposed)
                cpb3Dialog = new Cpb3Dialog(this);
            DisplayDialog(cpb3Dialog);
        }

        private void label12_Click(object sender, EventArgs e)
        {
            if (statisticsDialog.IsDisposed)
                statisticsDialog = new StatisticsDialog(this);
            DisplayDialog(statisticsDialog);
        }

        private void label13_Click(object sender, EventArgs e)
        {
            DisplayDialog(bBDialog);
        }

        private void DisplayDialog(Form form)
        {
            form.Show();
            form.WindowState = FormWindowState.Normal;
            form.BringToFront();
        }

        private void Machine_Load(object sender, EventArgs e)
        {

        }

    }
}
