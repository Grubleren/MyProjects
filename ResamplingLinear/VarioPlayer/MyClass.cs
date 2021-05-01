using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Android;
using Android.App;
using Android.Content.PM;
using Android.Media;
using Android.OS;
using Android.Support.V4.App;
using Android.Support.V4.Content;
using Android.Views;
using Android.Widget;

namespace JH.Applications
{
    class MyClass
    {
        static MyClass instance = null;
        Activity activity;

        ListView headerView;
        ListView listView;
        TextView popupView;
        RelativeLayout layoutList;
        RelativeLayout layoutControl;
        CheckBox checkBox1;
        Button pauseContButton;
        Button listViewButton;
        NumberPicker numberPicker;
        TextView label1;
        TextView label2;
        TextView label3;
        string[] displayedValues;

        Handler handler;
        AutoResetEvent resetEvent;
        bool headerClick;
        bool refresh;
        string[] newheaderName;
        string[] newListNames;

        bool mp3 = true;
        AudioTrack player;
        bool playing;
        bool pausePlaying;
        bool stopPlaying;
        bool skipMusic;
        public static int interval;
        public static int resolution = 65536;
        double bf;
        int selectedBf = 105;
        int minBf = 80;
        int maxBf = 140;
        int[] rnd;
        bool randomize;

        Interpolator interpolLeft;
        Interpolator interpolRight;

        string rootDirectory = "/sdcard/";
        bool listViewVisible = true;

        public static MyClass Instance()
        {
            if (instance == null)
            {
                instance = new MyClass();
            }
            return instance;
        }

        public void InitViews(MainActivity activity)
        {

            this.activity = activity;

            headerView = (ListView)activity.FindViewById(Resource.Id.listView1);
            listView = (ListView)activity.FindViewById(Resource.Id.listView2);
            popupView = (TextView)activity.FindViewById(Resource.Id.textView3);
            layoutList = (RelativeLayout)activity.FindViewById(Resource.Id.layout1);
            layoutControl = (RelativeLayout)activity.FindViewById(Resource.Id.layout2);
            checkBox1 = (CheckBox)activity.FindViewById(Resource.Id.checkbox1);
            pauseContButton = (Button)activity.FindViewById(Resource.Id.button2);
            listViewButton = (Button)activity.FindViewById(Resource.Id.button3);
            numberPicker = (NumberPicker)activity.FindViewById(Resource.Id.numberPicker1);
            label1 = (TextView)activity.FindViewById(Resource.Id.label1);
            label2 = (TextView)activity.FindViewById(Resource.Id.label2);
            label3 = (TextView)activity.FindViewById(Resource.Id.label3);

            label1.TextSize = 40;
            label2.TextSize = 40;
            label3.TextSize = 20;

            checkBox1.Checked = randomize;

            Thread thread = new Thread(new ThreadStart(new Action(() =>
            {
                displayedValues = GetDisplayValues(minBf, maxBf);
                SetupPicker();
            })));

            thread.Start();

            layoutList.Visibility = ViewVisible(true);
            layoutControl.Visibility = ViewVisible(false);

            headerView.ItemClick += new EventHandler<AdapterView.ItemClickEventArgs>(HeaderClickHandler);
            listView.ItemClick += new EventHandler<AdapterView.ItemClickEventArgs>(ListClickHandler);
            listView.ItemLongClick += new EventHandler<AdapterView.ItemLongClickEventArgs>(ListLongClickHandler);
        }

        public void Startup()
        {

            handler = new Handler();
            resetEvent = new AutoResetEvent(false);

            layoutList.Visibility = ViewVisible(true);

            newheaderName = new string[1];
            newheaderName[0] = rootDirectory;

            IEnumerable<string> files = Directory.EnumerateFileSystemEntries(rootDirectory);

            newListNames = new string[files.Count<string>()];

            for (int i = 0; i < newListNames.Length; i++)
            {
                newListNames[i] = Path.GetFileName(files.ElementAt<string>(i));
            }


            Thread thread = new Thread(new ThreadStart(new Action(() =>
            {
                refresh = true;
                UpdateList(newheaderName, newListNames);
            })));

            thread.Start();
        }

        ViewStates ViewVisible(bool v)
        {
            if (v)
                return ViewStates.Visible;
            else
                return ViewStates.Invisible;
        }

        public void PauseContPlayer()
        {

            if (pausePlaying)
            {
                pauseContButton.Text = "Pause";
            }
            else
            {
                pauseContButton.Text = "Cont";
            }
            pausePlaying = !pausePlaying;
        }

        public void SkipMusic()
        {
            pauseContButton.Text = "Pause";
            skipMusic = true;
            stopPlaying = true;
        }

        public void ListView()
        {
            pauseContButton.Text = "Pause";
            stopPlaying = true;
            listViewVisible = true;
            layoutList.Visibility = ViewVisible(listViewVisible);
            layoutControl.Visibility = ViewVisible(!listViewVisible);

        }


        protected void UpdateList(string[] headerName, string[] listNames)
        {
            ArrayAdapter<string> headerAdapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleListItem1, headerName);
            ArrayAdapter<string> listAdapter = new ArrayAdapter<string>(activity, Android.Resource.Layout.SimpleListItem1, listNames);
            handler.Post(new Action(() => { headerView.Adapter = headerAdapter; listView.Adapter = listAdapter; }));

            if (refresh)
            {
                handler.Post(new Action(() => { headerView.Adapter = headerAdapter; listView.Adapter = listAdapter; }));
                refresh = false;
            }

            while (true)
            {
                resetEvent.WaitOne();


                if (refresh)
                {
                    handler.Post(new Action(() => { headerView.Adapter = headerAdapter; listView.Adapter = listAdapter; }));
                    refresh = false;
                }
                else if (headerClick)
                {
                    return;
                }
                else
                {
                    UpdateList(newheaderName, newListNames);
                    newheaderName[0] = headerAdapter.GetItem(0);
                    handler.Post(new Action(() => { headerView.Adapter = headerAdapter; listView.Adapter = listAdapter; }));
                }
            }
        }

        public void HeaderClickHandler(object sender, AdapterView.ItemClickEventArgs e)
        {
            if ((string)((ListView)sender).Adapter.GetItem(e.Position) == rootDirectory)
                return;

            headerClick = true;

            resetEvent.Set();

        }


        public void ListClickHandler(object sender, AdapterView.ItemClickEventArgs e)
        {

            string selectedName = (string)((ListView)sender).Adapter.GetItem(e.Position);
            string path = newheaderName[0] + selectedName;
            FileAttributes atr = File.GetAttributes(path);


            if (!atr.HasFlag(FileAttributes.Directory))
            {
                listViewVisible = false;
                layoutList.Visibility = ViewVisible(listViewVisible);
                layoutControl.Visibility = ViewVisible(!listViewVisible);
                stopPlaying = false;
                Play(path);
                return;
            }

            path += "/";
            IEnumerable<string> files = Directory.EnumerateFileSystemEntries(path);

            if (files == null)
                return;

            files = files.OrderBy(s => s);

            newListNames = new string[files.Count<string>()];

            for (int i = 0; i < newListNames.Length; i++)
            {
                newListNames[i] = Path.GetFileName(files.ElementAt<string>(i));
            }

            newheaderName = new string[1];
            newheaderName[0] = path;

            headerClick = false;
            resetEvent.Set();
        }

        void ListLongClickHandler(object sender, AdapterView.ItemLongClickEventArgs e)
        {

            string selectedName = (string)((ListView)sender).Adapter.GetItem(e.Position);
            string path = newheaderName[0] + selectedName;
            FileAttributes atr = File.GetAttributes(path);

            IEnumerable<string> files;

            if (atr.HasFlag(FileAttributes.Directory))
                files = Directory.EnumerateFileSystemEntries(path);
            else
            {
                files = Directory.EnumerateFileSystemEntries(Path.GetDirectoryName(path));
            }

            if (files == null)
                return;

            files = files.OrderBy(s => s);

            bool allDir = true;
            for (int i = 0; i < files.Count<string>(); i++)
            {
                atr = File.GetAttributes(path);
                if (!atr.HasFlag(FileAttributes.Directory))
                {
                    allDir = false;
                    break;
                }
            }

            if (allDir)
                return;

            listViewVisible = false;
            layoutList.Visibility = ViewVisible(listViewVisible);
            layoutControl.Visibility = ViewVisible(!listViewVisible);
            stopPlaying = false;
            PlayAll(files);
        }


        bool PlayAll(IEnumerable<string> files)
        {

            Handler handler = new Handler();
            Thread thread = new Thread(new ThreadStart(new Action(() =>
            {

                int nFiles = files.Count<string>();
                rnd = new int[nFiles];
                GenerateRnd();
                int index = 0;
                while (index < nFiles && (!stopPlaying || skipMusic))
                {
                    skipMusic = false;
                    stopPlaying = false;
                    playing = true;
                    string path = files.ElementAt<string>(rnd[index]);
                    FileAttributes atr = File.GetAttributes(path);
                    if (!atr.HasFlag(FileAttributes.Directory))
                    {
                        handler.Post(new Action(() => Play(path)));
                    }
                    while (playing)
                    {
                        System.Threading.Thread.Sleep(100);
                    }

                    index++;
                }
            })));
            thread.Start();
            return true;
        }

        public void Randomize()
        {
            randomize = !randomize;
            GenerateRnd();
            checkBox1.Checked = randomize;
        }

        void GenerateRnd()
        {
            Random random = new Random();
            if (rnd == null)
                return;

            int nFiles = rnd.Length;
            for (int i = 0; i < nFiles; i++)
                rnd[i] = i;
            if (!randomize)
                return;

            int nRandomizations = 1000;
            for (int i = 0; i < nRandomizations; i++)
            {
                int r0 = (int)(nFiles * random.NextDouble());
                int r1 = (int)(nFiles * random.NextDouble());
                int t = rnd[r0];
                rnd[r0] = rnd[r1];
                rnd[r1] = t;
            }
        }

        bool Play(string path)
        {
            FileStream stream;
            MyBinaryReader reader;
            try
            {
                playing = true;
                pausePlaying = false;
                stream = new FileStream(path, FileMode.Open, FileAccess.Read);
                reader = new MyBinaryReader(stream);

                label3.Text = "File name: " + Path.GetFileName(path);

                string ext = Path.GetExtension(path);

                mp3 = ext == ".mp3";
                int fs = 0;
                if (mp3)
                {
                    Mp3Decoder.Init();
                    int fsBlockLength = 5000;
                    byte[] bytes = new byte[fsBlockLength];
                    while (fs == 0 && reader.BaseStream.Position < reader.BaseStream.Length - fsBlockLength)
                    {
                        reader.ReadBytesEx(bytes);
                        fs = Mp3Decoder.GetSamplingFrequency(bytes.Length, bytes);
                    }
                    reader.BaseStream.Seek(0, SeekOrigin.Begin);
                    bf = BeatFrequency(fs, reader);
                    interval = (int)System.Math.Round(selectedBf / bf * resolution);
                    reader.BaseStream.Seek(0, SeekOrigin.Begin);
                    Mp3Decoder.Init();
                    if (fs == 0)
                    {
                        playing = false;
                        pausePlaying = true;

                        return false;
                    }
                }
                else if (ext == ".wav")
                {
                    WaveIO waveIO = new WaveIO();
                    waveIO.ReadWaveFileInfo(reader);
                    stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                    fs = waveIO.SamplingFrequency;
                    bf = BeatFrequency(fs, reader);
                    interval = (int)System.Math.Round(selectedBf / bf * resolution);
                    stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
                }
                else
                {
                    playing = false;
                    pausePlaying = true;

                    return false;
                }

                if (selectedBf / bf < 0.5 || selectedBf / bf > 2)
                {
                    playing = false;
                    pausePlaying = true;

                    return false;
                }
                label1.Text = string.Format("Org.: {0:#.0} BPM", bf);
                label2.Text = string.Format("New:  {0}  BPM", selectedBf);

                AudioAttributes.Builder attributes = new AudioAttributes.Builder();
                attributes.SetUsage(AudioUsageKind.Media);
                attributes.SetContentType(AudioContentType.Music);

                AudioFormat.Builder audioFormat = new AudioFormat.Builder();
                audioFormat.SetSampleRate(fs);
                audioFormat.SetEncoding(Android.Media.Encoding.Pcm16bit);
                audioFormat.SetChannelMask(ChannelOut.Stereo);

                int bufferSize = 4800;
                player = new AudioTrack(attributes.Build(), audioFormat.Build(), bufferSize * 4 * 2, AudioTrackMode.Stream, AudioManager.AudioSessionIdGenerate);

                Thread thread = new Thread(new ThreadStart(new Action(() =>
                {
                    byte[] byteBuffer = new byte[bufferSize * (mp3 ? 1 : 4)];
                    short[] inBufferLeft = new short[bufferSize * (mp3 ? 10 : 2)];
                    short[] inBufferRight = new short[bufferSize * (mp3 ? 10 : 2)];
                    short[] outBufferLeft = new short[inBufferLeft.Length * 2];
                    short[] outBufferRight = new short[inBufferRight.Length * 2];
                    short[] outBuffer = new short[outBufferLeft.Length * 2];

                    interpolLeft = new Interpolator();
                    interpolRight = new Interpolator();
                    int nOutSamples = 0;
                    int count = 0;
                    long fileLength = 0;
                    fileLength = reader.BaseStream.Length;

                    while (!stopPlaying && count < fileLength / byteBuffer.Length * byteBuffer.Length)
                    {
                        if (mp3)
                        {
                            reader.ReadBytesEx(byteBuffer);
                            nOutSamples = Mp3Decoder.DecodeFrame(byteBuffer.Length, byteBuffer, inBufferLeft, inBufferRight);
                        }
                        else
                        {
                            reader.ReadShorts(byteBuffer, inBufferLeft, inBufferRight);
                            nOutSamples = byteBuffer.Length / 4;
                        }

                        if (nOutSamples != 0)
                        {
                            int nSamples = interpolLeft.Interpolate(nOutSamples, inBufferLeft, outBufferLeft);
                            nSamples = interpolRight.Interpolate(nOutSamples, inBufferRight, outBufferRight);
                            for (int i = 0; i < nSamples; i++)
                            {
                                outBuffer[2 * i] = outBufferLeft[i];
                                outBuffer[2 * i + 1] = outBufferRight[i];
                            }
                            player.Write(outBuffer, 0, nSamples * 2, WriteMode.Blocking);
                            player.Play();

                            while (pausePlaying && !stopPlaying)
                            {
                                try
                                {
                                    System.Threading.Thread.Sleep(100);
                                }
                                catch
                                {
                                }
                            }
                        }
                        count += byteBuffer.Length;
                    }
                    playing = false;
                    pausePlaying = true;
                    player.Stop();
                    reader.Close();
                })));
                thread.Start();

            }
            catch (System.Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return true;
        }

        public class Interpolator
        {
            int delta;
            short prevSample;

            public int Interpolate(int nSamples, short[] inBuffer, short[] outBuffer)
            {
                int outCount = 0;
                int inCount = 0;
                short s0 = 0;
                short s1 = 0;
                short firstSample = inBuffer[0];
                outBuffer[outCount] = (short)(prevSample + (((firstSample - prevSample) * delta) >> 16));
                outCount++;
                if (delta + interval < resolution)
                {
                    delta = delta + interval;
                    outBuffer[outCount] = (short)(prevSample + (((firstSample - prevSample) * delta) >> 16));
                    outCount++;
                }
                if (delta + interval > 2 * resolution)
                    inCount++;

                delta = (delta + interval) & 0xffff;

                while (inCount < nSamples - 1)
                {
                    s0 = inBuffer[inCount];
                    s1 = inBuffer[inCount + 1];
                    outBuffer[outCount] = (short)(s0 + (((s1 - s0) * delta) >> 16));
                    outCount++;
                    if (delta < resolution - interval)
                    {
                        delta = delta + interval;
                        outBuffer[outCount] = (short)(s0 + (((s1 - s0) * delta) >> 16));
                        outCount++;
                    }
                    if (delta + interval > 2 * resolution)
                        inCount++;

                    delta = (delta + interval) & 0xffff;
                    inCount++;
                }
                prevSample = s1;
                return outCount;
            }
        }

        double BeatFrequency(int fs, MyBinaryReader reader)
        {

            int M = 12;
            int N = 1 << M;
            int fsnew = 100;
            int delta = fs / fsnew;
            double bf = 120;

            int count = 0;
            int i = 0;
            bool calculated = false;

            int bufferLength = 4800;
            byte[] byteBuffer = new byte[bufferLength * (mp3 ? 1 : 4)];
            short[] dataLeft = new short[bufferLength * (mp3 ? 10 : 2)];
            short[] dataRight = new short[bufferLength * (mp3 ? 10 : 2)];
            Complex[] dataC = new Complex[N];
            for (int k = 0; k < N; k++)
                dataC[k] = new Complex();
            double[] autospec = new double[N];
            Complex[] state = Init_Fft_JH(M);

            while (!calculated)
            {
                int nInput;
                if (mp3)
                {
                    reader.ReadBytesEx(byteBuffer);
                    nInput = Mp3Decoder.DecodeFrame(byteBuffer.Length, byteBuffer, dataLeft, dataRight);
                }
                else
                {
                    reader.ReadShorts(byteBuffer, dataLeft, dataRight);
                    nInput = byteBuffer.Length / 4;
                }

                if (nInput != 0)
                {
                    for (int i1 = 0; i1 < nInput && !calculated; i1++)
                    {
                        double x = dataLeft[i1] * 1e-8;

                        if (count == delta - 1)
                        {
                            dataC[i].re = x;
                            dataC[i].im = 0;


                            if (i == N - 1)
                            {
                                FftFwd_JH(M, dataC, state);
                                for (int j = N / 2; j < N; j++)
                                {
                                    dataC[j - N / 2].im *= -1;
                                    dataC[j].re = 0;
                                    dataC[j].im = 0;
                                }
                                FftFwd_JH(M, dataC, state);
                                for (int j = 0; j < N; j++)
                                {
                                    dataC[j].re = System.Math.Sqrt(Complex.AbsSqr(dataC[j]));
                                    dataC[j].im = 0;
                                }
                                FftFwd_JH(M, dataC, state);
                                for (int j = 0; j < N; j++)
                                {
                                    autospec[j] = (float)(Complex.AbsSqr(dataC[j]));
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
                                bf = (double)maxi / N * 100 * 60;
                                if (maxi >= 130)
                                    bf /= 2;
                                calculated = true;
                            }
                            i++;
                            count = -1;
                        }
                        count++;
                    }
                }
            }
            return bf;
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

        Complex[] Init_Fft_JH(int M)
        {
            int N = 1 << M;
            Complex[] W = new Complex[N / 2 * 2];
            for (int i = 0; i < W.Length; i++)
                W[i] = new Complex();

            for (int i = 0; i < N / 2; i++)
            {
                W[i].re = System.Math.Cos(2 * System.Math.PI / N * i);
                W[i].im = -System.Math.Sin(2 * System.Math.PI / N * i);
            }

            return W;

        } // Init


        void FftFwd_JH(int M, Complex[] X, Complex[] W)
        {
            int N = 1 << M;
            Complex T = new Complex();

            for (int i = 0; i < N; i++)
            {
                int j = BitReverse(M, i);
                if (i < j)
                {
                    T.re = X[i].re;
                    T.im = X[i].im;
                    X[i].re = X[j].re;
                    X[i].im = X[j].im;
                    X[j].re = T.re;
                    X[j].im = T.im;
                }
            }

            int l1;
            int l2 = 1;

            Complex w;

            int phi = 0;
            int dphi = N >> 1;

            for (int l = 0; l < M; l++)
            {
                l1 = l2;
                l2 <<= 1;
                phi = 0;
                for (int j = 0; j < l1; j++)
                {
                    w = W[phi];
                    for (int i = j; i < N; i += l2)
                    {
                        int i1 = i + l1;

                        T.re = X[i1].re * w.re - X[i1].im * w.im;
                        T.im = X[i1].re * w.im + X[i1].im * w.re;

                        X[i1].re = X[i].re - T.re;
                        X[i1].im = X[i].im - T.im;
                        X[i].re += T.re;
                        X[i].im += T.im;
                    }
                    phi += dphi;
                }
                dphi >>= 1;
            }
        } // Fft

        void SetupPicker()
        {
            numberPicker.ValueChanged += new EventHandler<NumberPicker.ValueChangeEventArgs>(ValueChangeListener);
            numberPicker.SetDisplayedValues(displayedValues);
            numberPicker.MinValue = 0;
            numberPicker.MaxValue = displayedValues.Length - 1;
            numberPicker.Value = maxBf - selectedBf;
            numberPicker.WrapSelectorWheel = false;
        }

        string[] GetDisplayValues(int minimumInclusive, int maximumInclusive)
        {

            List<string> result = new List<string>();

            for (int i = maximumInclusive; i >= minimumInclusive; i--)
            {
                result.Add(i.ToString());
            }

            return result.ToArray();

        }

        void ValueChangeListener(object sender, NumberPicker.ValueChangeEventArgs e)
        {
            selectedBf = int.Parse(displayedValues[e.NewVal]);
            interval = (int)System.Math.Round(selectedBf / bf * resolution);
            label2.Text = string.Format("New:  {0}  BPM", selectedBf);

        }
    }

}
