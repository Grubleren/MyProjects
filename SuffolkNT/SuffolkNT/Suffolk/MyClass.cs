using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading;
using System;

namespace suffolk
{
    public class MyClass : MyBaseClass
    {

        ILANCom lanCom;
        private Queue<short[]> queue;

        static private MyClass instance = null;

        static public MyClass Instance(Suffolk activity)
        {
            if (instance == null)
            {
                instance = new MyClass();
                instance.InitViews(activity);
                instance.Startup(activity);
            }
            return instance;
        }

        private void Startup(Suffolk avtivity)
        {
            lanCom = new LANCom();
            queue = lanCom.GetQueue();

            Thread thread = new Thread(new ThreadStart(MachineStart));
            thread.Start();

            thread = new Thread(new ThreadStart(ConnectStart));
            thread.Start();

            StartTimer();

        }

        private void MachineStart()
        {

            int fs = 48000;
            int recordLength = 200;
            int length = fs * recordLength / 1000;

            ISoundCard soundCard = new SoundCard(fs, length);
            new Machine(lanCom, soundCard, fs, recordLength, length).run();
        }

        public void InitViews(Suffolk activity)
        {

            textView1 = activity.label4;
            textView2 = activity.label5;
            textView3 = activity.label6;
            textView4 = activity.label7;
            textView5 = activity.label8;

            button4 = activity.button1;

            spectrumView3 = activity.pictureBox1;
            spectrumView1 = activity.pictureBox2;
            fftSpectrumView = activity.pictureBox3;

            spectrumView1.Visible = false;
            fftSpectrumView.Visible = false;


            spectrumView3.Connect(this, Outputs.rmsSpectrum3, Outputs.leqSpectrum3, noSpectralLines3, 2000, 6000);
            spectrumView1.Connect(this, Outputs.rmsSpectrum1, Outputs.leqSpectrum1, noSpectralLines1, 2000, 6000);
            fftSpectrumView.Connect(this, null, Outputs.fftSpectrum, noFftSpectralLines, 3000, 6000);
        }


        public void ConnectStart()
        {
            while (true)
            {
                short[] buffer = null;
                if (queue != null && queue.Count > 0)
                    buffer = queue.Dequeue();
                int count = 0;
                if (buffer != null)
                {
                    Monitor.Enter(monitor);
                    for (int i = 0; i < noSpectralLines3; i++)
                    {
                        Outputs.rmsSpectrum3[i] = buffer[count];
                        count++;
                    }

                    for (int i = 0; i < noSpectralLines3; i++)
                    {
                        Inputs.leqSpectrum3[i] = buffer[count];
                        count++;
                    }

                    for (int i = 0; i < noSpectralLines1; i++)
                    {
                        Outputs.rmsSpectrum1[i] = buffer[count];
                        count++;
                    }

                    for (int i = 0; i < noSpectralLines1; i++)
                    {
                        Inputs.leqSpectrum1[i] = buffer[count];
                        count++;
                    }

                    Outputs.rms = buffer[count];
                    count++;
                    Inputs.leq = buffer[count];
                    count++;
                    Inputs.peak = buffer[count];
                    count++;

                    for (int i = 0; i < noFftSpectralLines; i++)
                    {
                        Outputs.fftSpectrum[i] = buffer[count];
                        count++;
                    }

                    functionBlock.Compute();

                    Monitor.Exit(monitor);

                }
                Thread.Sleep(10);
            }
        }
    }
}