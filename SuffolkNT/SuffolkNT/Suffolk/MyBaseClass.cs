using System.Windows.Forms;
using System.Threading;
using System;

namespace suffolk
{
    public class MyBaseClass
    {

        public enum Selection
        {
            ThirdOctave,
            Octave,
            Fft
        }

        protected Label textView1;
        protected Label textView2;
        protected Label textView3;
        protected Label textView4;
        protected Label textView5;
        protected Button button4;
        protected SpectrumView spectrumView3;
        protected SpectrumView spectrumView1;
        protected SpectrumView fftSpectrumView;


        protected class DisplayData
        {
            public int[] rmsSpectrum3;
            public int[] leqSpectrum3;
            public int[] rmsSpectrum1;
            public int[] leqSpectrum1;
            public int rms;
            public int leq;
            public int peak;
            public int[] fftSpectrum;
        }

        protected DisplayData Inputs;
        protected DisplayData Outputs;

        protected FunctionBlock functionBlock;

        protected int noSpectralLines3;
        protected int noSpectralLines1;
        protected int noFftSpectralLines;
        protected object monitor;
        private int count;

        private int cursorRmsValue = int.MinValue;
        private int cursorLeqValue = int.MinValue;

        delegate void BBRunnableDelegate(Label label, string data);
        delegate void SpectrumRunnableDelegate();
        BBRunnableDelegate bbrunnable;
        SpectrumRunnableDelegate spectrumRunnable;


        protected MyBaseClass()
        {
            noSpectralLines3 = 27;
            noSpectralLines1 = 9;
            noFftSpectralLines = 401;

            Inputs = new DisplayData();
            Inputs.leqSpectrum3 = new int[noSpectralLines3];
            Inputs.leqSpectrum1 = new int[noSpectralLines1];

            Outputs = new DisplayData();
            Outputs.rmsSpectrum3 = new int[noSpectralLines3];
            Outputs.leqSpectrum3 = new int[noSpectralLines3];
            Outputs.rmsSpectrum1 = new int[noSpectralLines1];
            Outputs.leqSpectrum1 = new int[noSpectralLines1];
            Outputs.fftSpectrum = new int[noFftSpectralLines];
            functionBlock = new FunctionBlock(Inputs, Outputs);

            monitor = new object();
            bbrunnable = new BBRunnableDelegate(BBRunnable);
            spectrumRunnable = new SpectrumRunnableDelegate(SpectrumRunnable);
        }

        protected void StartTimer()
        {
            Thread thread = new Thread(new ThreadStart(MyTimerTask));
            thread.Start();
            count = 0;
        }

        public void onReset()
        {
            functionBlock.Reset();
        }

        public void onPC()
        {
            functionBlock.setPause(!functionBlock.getPause());
        }

        public MyBaseClass.Selection onSwap(MyBaseClass.Selection selection)
        {
            switch (selection)
            {
                case MyBaseClass.Selection.ThirdOctave:
                    spectrumView3.Visible = true;
                    spectrumView1.Visible = false;
                    fftSpectrumView.Visible = false;
                    button4.Text = "CPB1";
                    return Selection.Octave;
                case MyBaseClass.Selection.Octave:
                    spectrumView3.Visible = false;
                    spectrumView1.Visible = true;
                    fftSpectrumView.Visible = false;
                    button4.Text = "FFT";
                    return Selection.Fft;
                case MyBaseClass.Selection.Fft:
                    spectrumView3.Visible = false;
                    spectrumView1.Visible = false;
                    fftSpectrumView.Visible = true;
                    button4.Text = "CPB3";
                    return Selection.ThirdOctave;
            }
            return Selection.ThirdOctave;
        }

        public void SetCursorRmsValue(int cursorRmsValue)
        {
            this.cursorRmsValue = cursorRmsValue;
        }

        public void SetCursorLeqValue(int cursorLeqValue)
        {
            this.cursorLeqValue = cursorLeqValue;
        }

        private void BBRunnable(Label textView, string data)
        {
            textView.Text = data;
        }

        private void SpectrumRunnable()
        {
        }

        private string DataToString(int data)
        {
            string text;
            if (data != int.MinValue)
                text = string.Format("{0:#.0}", data / 100.0) + " dB";
            else
                text = "- - -";
            return text;
        }

        public void MyTimerTask()
        {
            while (true)
            {
                Console.WriteLine("MyTimerTask");
                Monitor.Enter(monitor);
                Console.WriteLine("MyTimerTask enter");

                spectrumView1.Invoke(spectrumRunnable);
                spectrumView3.Invalidate();
                spectrumView1.Invalidate();
                fftSpectrumView.Invalidate();
                if (count == 0)
                {
                    string data = DataToString(Outputs.rms);
                    textView1.Invoke(bbrunnable, new object[] { textView1, data });
                    data = DataToString(Outputs.leq);
                    textView2.Invoke(bbrunnable, new object[] { textView2, data });
                    data = DataToString(Outputs.peak);
                    textView3.Invoke(bbrunnable, new object[] { textView3, data });
                    data = DataToString(cursorRmsValue);
                    textView4.Invoke(bbrunnable, new object[] { textView4, data });
                    data = DataToString(cursorLeqValue);
                    textView5.Invoke(bbrunnable, new object[] { textView5, data });

                }
                count++;
                count %= 5;

                Console.WriteLine("MyTimerTask exit");
                Monitor.Exit(monitor);
                Console.WriteLine("MyTimerTask end");
                Thread.Sleep(200);
            }
        }


        protected class FunctionBlock
        {
            public FunctionBlock(DisplayData dataIn, DisplayData dataOut)
            {
                this.dataIn = dataIn;
                this.dataOut = dataOut;
                noSpectralLines3 = dataIn.leqSpectrum3.Length;
                doseSpectrum3 = new double[noSpectralLines3];
                noSpectralLines1 = dataIn.leqSpectrum1.Length;
                doseSpectrum1 = new double[noSpectralLines1];
            }

            public void Compute()
            {
                if (running)
                {
                    dose += Math.Pow(10, dataIn.leq / 1000.0);
                    for (int i = 0; i < noSpectralLines3; i++)
                        doseSpectrum3[i] += Math.Pow(10, dataIn.leqSpectrum3[i] / 1000.0);

                    for (int i = 0; i < noSpectralLines1; i++)
                        doseSpectrum1[i] += Math.Pow(10, dataIn.leqSpectrum1[i] / 1000.0);
                    count++;

                    if (count % 5 == 0)
                    {
                        peakMax = Math.Max(peakMax, dataIn.peak);
                        dataOut.peak = peakMax;
                        dataOut.leq = (int)(100 * 10 * Math.Log10(dose / count));
                        for (int i = 0; i < noSpectralLines3; i++)
                            dataOut.leqSpectrum3[i] = (int)(100 * 10 * Math.Log10(doseSpectrum3[i] / count));

                        for (int i = 0; i < noSpectralLines1; i++)
                            dataOut.leqSpectrum1[i] = (int)(100 * 10 * Math.Log10(doseSpectrum1[i] / count));

                    }
                }
            }

            public void Reset()
            {
                dose = 0;
                for (int i = 0; i < noSpectralLines3; i++)
                    doseSpectrum3[i] = 0;
                for (int i = 0; i < noSpectralLines1; i++)
                    doseSpectrum1[i] = 0;
                count = 0;
                peakMax = int.MinValue;

                dataOut.leq = int.MinValue;
                dataOut.peak = int.MinValue;
                for (int i = 0; i < noSpectralLines3; i++)
                    dataOut.leqSpectrum3[i] = 0;
                for (int i = 0; i < noSpectralLines1; i++)
                    dataOut.leqSpectrum1[i] = 0;
            }

            public bool getPause()
            {
                return running;
            }

            public void setPause(bool value)
            {
                running = value;
            }

            DisplayData dataIn;
            public DisplayData dataOut;
            bool running = true;
            double dose;
            int count;
            double[] doseSpectrum3;
            double[] doseSpectrum1;

            int peakMax;
            int noSpectralLines3;
            int noSpectralLines1;
        }
    }
}