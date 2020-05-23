using System;
using System.Windows.Forms;
using System.Threading;
using WAV_EQLib;

namespace WindowsFormsApplication4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            axWavEQ1.Loadresponse("C:/WavEq-Test.txt");
//            axWavEQ1.LoadWave(@"C:\Users\jhee\Desktop\Coriolan\Coriolan mono.wav");
            axWavEQ1.LoadWave(@"C:\untitled8.wav");
            axWavEQ1.RunFilter();
            axWavEQ1.SaveWave("C:/result8.wav");
        }
    }
}
