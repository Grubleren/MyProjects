using System;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        MediaPlayer player;
        MediaRecorder recorder;
        int fs = 48000;
        public Form1()
        {
            InitializeComponent();
            player = new MediaPlayer();
            recorder = new MediaRecorder();
            player.InitPlayer(2, fs, 4800, 12000);
            recorder.InitRecorder(2, fs, 4800, 12000);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            int len = 4800;
            byte[] buffer = new byte[len * 4];
            short[] data = new short[len * 2];
            for (int i = 0; i < len;i++ )
            {
                data[2*i]=(short)(200*Math.Sin(2*Math.PI/fs*i*500));
                data[2 * i + 1] = data[2*i];
            }
            Buffer.BlockCopy(data, 0, buffer, 0, 4 * len);
                for (int i = 0; i < 200; i++)
                {

                    player.Play(buffer.Length, buffer);
                }
            recorder.StopRecorder();
            player.StopPlayer();
        }
    }
}
