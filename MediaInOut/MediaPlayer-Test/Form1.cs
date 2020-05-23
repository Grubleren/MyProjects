using System;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        MediaPlayer player;
        int fs = 48000;
        public Form1()
        {
            InitializeComponent();
            player = new MediaPlayer();
            player.InitPlayer(2, fs, 4000, 12000);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        void Go()
        {
            int len = 4000;
            byte[] buffer = new byte[len * 4];
            short[] data = new short[len * 2];
            double phi = 0;
            double f = 1000;
            double phi0 = 2 * Math.PI / fs * f;
            for (int i = 0; i< 60; i++)
            {
                for(int j=0; j< len;j++)
                {
                    data[2 * j] = (short)(20000 * Math.Sin(phi));
                    data[2 * j + 1] = data[2 * j];
                    phi += phi0;
                }
                Buffer.BlockCopy(data, 0, buffer, 0, len * 4);
                player.Play(buffer.Length, buffer);
            }
            player.StopPlayer();
        }
    }
}
