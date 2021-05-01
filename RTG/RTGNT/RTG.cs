using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;

namespace JH.Applications
{
    public partial class RTG : Form
    {
        int fs;
        double f0;
        double f1;
        double T;
        byte[] buffer;
        int nData;
        bool running;
        MediaPlayer player;
        IRTGenerator generator;

        public RTG()
        {
            InitializeComponent();

            player = new MediaPlayer();
            fs = 48000;
            nData = 2 * 1000; // stereo
        }

        private void Play(object sender, EventArgs e)
        {
            if (running)
                return;

            running = true;

            ushort volume = 0x0f00;
            WaveOutSetVolume(IntPtr.Zero, (uint)((volume << 16) | volume));

            switch ((string)comboBox1.SelectedItem)
            {
                case "Linear sweep":
                    generator = new LSweep();
                    break;
                case "Exp. sweep":
                    generator = new ESweep();
                    break;
                case "Sine":
                    generator = new Sine();
                    break;
                case "White noise":
                    generator = new WNoise();
                    break;
                case "Pink noise":
                    generator = new PNoise();
                    break;
                default:
                    generator = new WNoise();
                    break;
            }

            f0 = double.Parse(textBox1.Text);
            f1 = double.Parse(textBox2.Text);
            T = double.Parse(textBox3.Text);

            player.InitPlayer(2, fs, 4000, 12000);

            generator.Initialize(fs, f0, f1, T, nData);
            generator.Running = true;
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            FileStream stream = new FileStream("C:/users/jhee/RTG.raw", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);
            while (generator.Running)
            {
                buffer = generator.GenerateNextBuffer();
                writer.Write(buffer, 0, buffer.Length);
                if(generator.Running)
                    player.Play(buffer.Length, buffer);

            }

            player.StopPlayer();
            stream.Close();
            running = false;
        }

        public void StopPlaying(object sender, EventArgs e)
        {
            if (generator == null || !generator.Running)
                return;

            generator.Running = false;
        }

        [DllImport("winmm.dll", EntryPoint = "waveOutSetVolume", SetLastError = true)]
        public static extern int WaveOutSetVolume(IntPtr hwo, uint dwVolume);

        private void RTG_Closing(object sender, EventArgs e)
        {
            StopPlaying(null, null);
        }


    }
}
