using System;
using System.Threading;
using System.Windows.Forms;
using System.IO;
using JH.Applications;
using JH.Applications;

namespace SpellAndSpeak
{
    public partial class Form1 : Form
    {
        SoundCard soundCard;
        SoundCardSetup soundCardSetup;
        Trigger trigger;
        WordRecorder wordRecorder;
        int count = 1;
        bool learn;
        int nFreq;

        void callback(bool b)
        {

        }

        public Form1()
        {
            InitializeComponent();

            label1.Text = "En";

            soundCard = new SoundCard(callback);
            trigger = new Trigger();
            CpbAnalysis cpb = new CpbAnalysis();
            DetectorBank detector = new DetectorBank();

            wordRecorder = new WordRecorder();

            soundCardSetup = new SoundCardSetup();
            CpbSetup cpbSetup = new CpbSetup();
            DetectorBankSetup detectorSetup = new DetectorBankSetup();

            soundCardSetup.samplingFrequency = 48000;
            soundCardSetup.length = 480;
            soundCardSetup.sesitivity = 1;
            soundCardSetup.nChannels = 1;


            cpbSetup.length = soundCardSetup.length;
            cpbSetup.samplingFrequency = soundCardSetup.samplingFrequency;
            cpbSetup.lowFrequency = 100;
            cpbSetup.highFrequency = 4000;
            cpbSetup.filterType = OctaveFilterType.TwelfthOctave;
            cpb.Settings = cpbSetup;
            nFreq = ((CpbSetup)cpb.Settings).nFilters;

            detectorSetup.N = 10;
            detectorSetup.samplingFrequency = soundCardSetup.samplingFrequency;
            detectorSetup.nDetectors = nFreq;
            detector.Settings = detectorSetup;

            soundCard.Settings = soundCardSetup;

            soundCard.Reset();

            cpb.SetIterator(trigger.CreateIterator());
            cpb.Disposable = trigger.Subscribe(cpb as IObserver<JH.Applications.DataObject>);

            detector.SetIterator(cpb.CreateIterator());
            detector.Disposable = cpb.Subscribe(detector as IObserver<JH.Applications.DataObject>);
            detector.dataSelector = nFreq;

            wordRecorder.SetIterator(detector.CreateIterator());
            wordRecorder.Disposable = detector.Subscribe(wordRecorder as IObserver<JH.Applications.DataObject>);
            wordRecorder.dataSelector = 0;



        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        void WaitForTrigger()
        {
            soundCard.Compute();


        }

        void WaitForEnd()
        {
            while (!wordRecorder.end)
                Thread.Sleep(100);
            wordRecorder.end = false;
            soundCardSetup.running = false;
            soundCard.Settings = soundCardSetup;
            if (learn)
                Invoke(new Action(() => { button1.Text = "Ready"; }));
            else
            {
                Recognise();
                Invoke(new Action(() => { button2.Text = "Ready"; }));
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            learn = true;
            trigger.SetIterator(soundCard.CreateIterator());
            trigger.Disposable = soundCard.Subscribe(trigger as IObserver<JH.Applications.DataObject>);
            wordRecorder.stream = new FileStream("En" + count.ToString() + ".dat", FileMode.Create, FileAccess.Write);
            count++;

            soundCardSetup.running = true;
            soundCard.Settings = soundCardSetup;

            Thread thread = new Thread(new ThreadStart(WaitForTrigger));
            thread.Start();
            thread = new Thread(new ThreadStart(WaitForEnd));
            thread.Start();
            Invoke(new Action(() => { button1.Text = "Running"; }));

        }

        private void button2_Click(object sender, EventArgs e)
        {
            learn = false;
            trigger.SetIterator(soundCard.CreateIterator());
            trigger.Disposable = soundCard.Subscribe(trigger as IObserver<JH.Applications.DataObject>);
            wordRecorder.stream = new FileStream("Unknown.dat", FileMode.Create, FileAccess.Write);

            soundCardSetup.running = true;
            soundCard.Settings = soundCardSetup;

            Thread thread = new Thread(new ThreadStart(WaitForTrigger));
            thread.Start();
            thread = new Thread(new ThreadStart(WaitForEnd));
            thread.Start();
            Invoke(new Action(() => { button2.Text = "Running"; }));

        }

        private void Recognise()
        {
            double max = double.MinValue;
            int minIndex = -1;
            for (int i = 1; i <= 6; i++)
            {
                double dist = Signature("En1.dat", "En" + i.ToString() + ".dat");

                Console.WriteLine("{0,15:0.000000}", dist);
                if (dist > max)
                {
                    max = dist;
                    minIndex = i;
                }
            }
            Invoke(new Action(() => { label2.Text = minIndex.ToString(); }));
        }

        private double Distance(double[] vec)
        {
            double sum = 0;
            for (int i = 0; i < vec.Length; i++)
            {
                sum += Math.Pow(vec[i], 2);
            }

            return sum;
        }

        private double Signature(string file1, string file2)
        {
            FileStream stream1 = new FileStream(file1, FileMode.Open, FileAccess.Read);
            BinaryReader reader1 = new BinaryReader(stream1);
            FileStream stream2 = new FileStream(file2, FileMode.Open, FileAccess.Read);
            BinaryReader reader2 = new BinaryReader(stream2);

            double[][] data1 = GetWord(reader1);
            double[][] data2 = GetWord(reader2);
            
            int size = Math.Min(data1.Length, data2.Length);

            double max1 = double.MinValue;
            double max2 = double.MinValue;

            for (int j = 0; j < nFreq; j++)
            {
                for (int i = 0; i < size; i++)
                    max1 = Math.Max( data1[i][j], max1);
                for (int i = 0; i < size; i++)
                    max2 = Math.Max( data2[i][j], max2);
            }
            
            
            int M = (int)Math.Ceiling(Math.Log10(size * 2) / Math.Log10(2));
            int N = 1 << M;

            FFT2D fft = new FFT2D();
            fft.Init(M);
            Complex[][] d1In = new Complex[N][];
            Complex[][] d2In = new Complex[N][];
            Complex[][] d1Out = new Complex[N][];
            Complex[][] d2Out = new Complex[N][];

            for (int i = 0; i < N; i++)
            {
                d1In[i] = new Complex[N];
                d2In[i] = new Complex[N];
                d1Out[i] = new Complex[N];
                d2Out[i] = new Complex[N];
            }

            double range = 40;

            for (int j = 0; j < nFreq; j++)
            {
                for (int i = 0; i < size; i++)
                    d1In[i][j].re = data1[i][j] - max1 + range >= 0 ? data1[i][j] - max1 + range : 0;
                for (int i = 0; i < size; i++)
                    d2In[i][j].re = data2[i][j] - max2 + range >= 0 ? data2[i][j] - max2 + range : 0;
            }
            double sum = 0;
            for (int j = 0; j < nFreq; j++)
            {
                for (int i = 0; i < size; i++)
                    sum+= Math.Pow(data1[i][j] - data2[i][j],2);
            }
            sum /= nFreq * size;

            fft.FftForward(d1In, d1Out);
            fft.FftForward(d2In, d2Out);

            double diff = Compare(N, fft, d1Out, d2Out);

            fft.Free();
            stream1.Close();
            stream2.Close();

            return diff;

        }

        double Compare(int N, FFT2D fft2D, Complex[][] reference, Complex[][] spectrum)
        {
            FileStream stream = new FileStream("d2.dat", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            FileStream stream1 = new FileStream("sascor.dat", FileMode.Create, FileAccess.Write);
            BinaryWriter writer1 = new BinaryWriter(stream1);
            Complex[][] H = new Complex[N][];
            Complex[][] h = new Complex[N][];
            for (int i = 0; i < N; i++)
            {
                H[i] = new Complex[N];
                h[i] = new Complex[N];
            }

            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    H[k][m] = spectrum[k][m] / (reference[k][m]);
                }

            //LpFiltering(N, H);
            fft2D.FftInverse(H, h);

            for (int i = 0; i < N/2; i++)
                writer1.Write((short)(h[0][i].re*10000));
            writer1.Close();
            double max = 0;
            double sum = 0;
            int count = 0;
            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    double le = h[k][m].re * h[k][m].re + h[k][m].im * h[k][m].im;
                    if (le > max)
                    {
                        max = le;
                    }
                    sum += le;
                    count++;
                }
            for (int k1 = -N/2; k1 < N/2; k1++)
                for (int m1 = -N/2; m1 < N/2; m1++)
                {
                    int k = k1 < 0 ? k1 + N : k1;
                    int m = m1 < 0 ? m1 + N : m1;
                    
                    double le = h[k][m].re * h[k][m].re + h[k][m].im * h[k][m].im;
                    writer.Write(Math.Log10(le/max) *250/5+250);
                    count++;
                }
            writer.Close();
            double diff = Math.Sqrt(max / sum * count);

            return diff;
        }

        public void LpFiltering(int N, Complex[][] spectrum)
        {
            Hanning2D hanning2D = new Hanning2D();
            hanning2D.Init(N, 75);
            double[][] hanning = hanning2D.hanning;

            for (int k = 0; k < N; k++)
                for (int m = 0; m < N; m++)
                {
                    spectrum[k][m].re *= hanning[k][m];
                    spectrum[k][m].im *= hanning[k][m];
                }
        }

        double[][] GetWord(BinaryReader reader)
        {
            FileStream stream = (FileStream)reader.BaseStream;
            int len = (int)(stream.Length / nFreq / 8);
            double[][] data = new double[len][];

            for (int j = 0; j < len; j++)
            {
                data[j] = new double[nFreq];
                for (int i = 0; i < nFreq; i++)
                {
                    data[j][i] = reader.ReadDouble();
                }
            }
            return data;
        }


    }

}
