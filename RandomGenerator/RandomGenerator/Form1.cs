using System;
using System.Windows.Forms;
using System.IO;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int fs = 48000;
            int timeDuration = 2 * 60;
            int numberOfSamples = timeDuration * fs;
            JH.Applications.Random random = new JH.Applications.Random();
            double[] noise = new double[numberOfSamples];
            for (int i = 0; i < numberOfSamples; i++)
                noise[i] = 20000 * (Math.Sin(2 * 3.1415926536 / fs * 1000 * i) + 0.01*Math.Sin(2 * 3.1415926536 /fs * 80*i) + 0.001 * random.RandomGauss());
            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs;
            waveIO.SaveRealData(@"C:\Users\Jens Hee\Documents\MyData\noise.wav", noise, 1);
            Close();
        }
    }
}
