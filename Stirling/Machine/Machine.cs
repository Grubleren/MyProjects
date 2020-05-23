using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Machine : Form
    {
        FunctionBlocks functionBlocks;

        SoundCard soundCard;
        PlayBack playBack;
        Tcp tcp;
        SoundCardBase actualSoundCard;
        Afilter aFilter;
        FftAdapter fftAdapter;
        Upsampling upsampling;
        FftAnalysis fftAnalysis;
        CpbAnalysis cpbAnalysis1;
        CpbAnalysis cpbAnalysis3;
        CpbAdapter cpbAdapter;
        DetectorBank detectors1;
        DetectorBank detectors3;
        BBDetector bbDetector;
        Display display;
        OutputAdapter outputAdapter;

        SoundCardSetup soundCardSetup;
        AdapterSetup fftAdaptorSetup;
        AfilterSetup aFilterSetup;
        UpsamplingSetup upsamplingSetup;
        FftSetup fftSetup;
        CpbSetup cpbSetup1;
        CpbSetup cpbSetup3;
        CpbAdapterSetup cpbAdapterSetup;
        DetectorBankSetup detectorsSetup1;
        DetectorBankSetup detectorsSetup3;
        BBDetectorSetup bbDetectorSetup;
        DisplaySetup displaySetup;

        bool running;

        public Machine()
        {
            InitializeComponent();

            functionBlocks = new FunctionBlocks();

            soundCard = new SoundCard(DataType.SoundCard);
            playBack = new PlayBack(DataType.SoundCard);
            tcp = new Tcp(DataType.SoundCard);
            aFilter = new Afilter(DataType.Afilter);
            fftAdapter = new FftAdapter(DataType.FftAdaptor);
            upsampling = new Upsampling(DataType.Upsampling);
            fftAnalysis = new FftAnalysis(DataType.Fft);
            cpbAnalysis1 = new CpbAnalysis(DataType.Cpb1);
            cpbAnalysis3 = new CpbAnalysis(DataType.Cpb3);
            cpbAdapter = new CpbAdapter(DataType.CpbA);
            detectors1 = new DetectorBank(DataType.DetectorBank1);
            detectors3 = new DetectorBank(DataType.DetectorBank3);
            bbDetector = new BBDetector(DataType.BB);
            outputAdapter = new OutputAdapter(DataType.None);
            display = new Display(DataType.None);

            soundCardSetup = new SoundCardSetup();
            aFilterSetup = new AfilterSetup();
            fftAdaptorSetup = new AdapterSetup();
            upsamplingSetup = new UpsamplingSetup();
            fftSetup = new FftSetup();
            cpbSetup1 = new CpbSetup();
            cpbSetup3 = new CpbSetup();
            cpbAdapterSetup = new CpbAdapterSetup();
            detectorsSetup1 = new DetectorBankSetup();
            detectorsSetup3 = new DetectorBankSetup();
            bbDetectorSetup = new BBDetectorSetup();
            displaySetup = new DisplaySetup();

            actualSoundCard = soundCard;
         
            functionBlocks.Clear();
            functionBlocks.Add(actualSoundCard);
            functionBlocks.Add(aFilter);
            functionBlocks.Add(cpbAnalysis1);
            functionBlocks.Add(cpbAnalysis3);
            functionBlocks.Add(cpbAdapter);
            functionBlocks.Add(fftAdapter);
            functionBlocks.Add(upsampling);
            functionBlocks.Add(fftAnalysis);
            functionBlocks.Add(detectors1);
            functionBlocks.Add(detectors3);
            functionBlocks.Add(bbDetector);
            functionBlocks.Add(outputAdapter);
            functionBlocks.Add(display);
        }

        private void Connect()
        {
            aFilter.SetInput(actualSoundCard.GetOutput());
            cpbAnalysis1.SetInput(actualSoundCard.GetOutput());
            cpbAdapter.SetInput(cpbAnalysis1.GetOutput());
            fftAdapter.SetInput(actualSoundCard.GetOutput());
            upsampling.SetInput(fftAdapter.GetOutput());
            fftAnalysis.SetInput(upsampling.GetOutput());
            cpbAnalysis3.SetInput(actualSoundCard.GetOutput());
            detectors1.SetInput(cpbAnalysis1.GetOutput());
            detectors3.SetInput(cpbAnalysis3.GetOutput());
            bbDetector.SetInput(aFilter.GetOutput());

            display.SetInput(outputAdapter.GetOutput());
        }

        private void Setup()
        {
            int samplingFrequency = 48000;
            int M = int.Parse(textBox1.Text);

            soundCardSetup.bufferSize = 2400;
            soundCardSetup.path = @"C:\Users\Jens Hee\Desktop\MicCalibPinkSpeakers\2250Recording60.wav";
            actualSoundCard.setup = soundCardSetup;

            aFilter.setup = aFilterSetup;

            fftAdaptorSetup.length = (1 << M) * 15 / 16;
            fftAdaptorSetup.overlap = fftAdaptorSetup.length / 3;
            fftAdapter.setup = fftAdaptorSetup;

            upsamplingSetup.length = fftAdaptorSetup.length;
            upsampling.setup = upsamplingSetup;

            fftSetup.M = M;
            fftSetup.averagingType = FftAnalysis.AveragingType.Exponential;
            fftSetup.numberOfAverages = int.Parse(textBox2.Text);
            fftAnalysis.setup = fftSetup;

            cpbSetup1.samplingFrequency = samplingFrequency;
            cpbSetup1.lowFrequency = 31;
            cpbSetup1.highFrequency = 8000;
            cpbSetup1.filterType = OctaveFilterType.Octave;
            cpbAnalysis1.setup = cpbSetup1;

            cpbSetup3.samplingFrequency = samplingFrequency;
            cpbSetup3.lowFrequency = 25;
            cpbSetup3.highFrequency = 10000;
            cpbSetup3.filterType = OctaveFilterType.ThirdOctave;
            cpbAnalysis3.setup = cpbSetup3;

            cpbAdapterSetup.bufferSize = 2400;
            cpbAdapter.setup = cpbAdapterSetup;

            detectorsSetup1.N = 2000;
            detectorsSetup1.samplingFrequency = samplingFrequency;
            detectorsSetup1.nDetectors = 9;
            detectors1.setup = detectorsSetup1;

            detectorsSetup3.N = 20;
            detectorsSetup3.samplingFrequency = samplingFrequency;
            detectorsSetup3.nDetectors = 27;
            detectors3.setup = detectorsSetup3;

            bbDetectorSetup.N = 2000;
            bbDetectorSetup.samplingFrequency = samplingFrequency;
            bbDetector.setup = bbDetectorSetup;

            displaySetup.pictureBox = pictureBox1;
            displaySetup.label = label1;
            display.setup = displaySetup;

            functionBlocks.UpdateSettings();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (running)
                return;

            Connect();

            Setup();

            outputAdapter.SetInput(actualSoundCard.GetOutput());
            outputAdapter.SetInput(fftAdapter.GetOutput());
            outputAdapter.SetInput(upsampling.GetOutput());
            outputAdapter.SetInput(aFilter.GetOutput());
            outputAdapter.SetInput(fftAnalysis.GetOutput());
            outputAdapter.SetInput(cpbAnalysis1.GetOutput());
            outputAdapter.SetInput(cpbAnalysis3.GetOutput());
            outputAdapter.SetInput(cpbAdapter.GetOutput());
            outputAdapter.SetInput(detectors1.GetOutput());
            outputAdapter.SetInput(detectors3.GetOutput());
            outputAdapter.SetInput(bbDetector.GetOutput());

            comboBox1.SelectedIndex = 8;

            functionBlocks.Reset();

            running = true;
            Thread thread = new Thread(new ThreadStart(Compute));
            thread.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            running = false;
        }

        private void Compute()
        {
            while (running)
            {
                functionBlocks.Compute();
                actualSoundCard.dataRequested = !functionBlocks.GetNewData();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            display.SetDisplayType((DataType)comboBox1.SelectedIndex);
        }
    }
}
