using System;
using System.Windows.Forms;

namespace Metronome
{
    public partial class Form1 : Form
    {
        int delay;
        int beat;
        BufferPlayer player;
        BufferPlayerInOut outputs;
        IRTGenerator generator;


        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
            textBox2.Text = "120.0";
            delay = 0;
            beat = 120000;
            player = new BufferPlayer();
            outputs = new BufferPlayerInOut();
            player.BufferInput = outputs;
            generator = new MetronomeBeat();
            generator.InitializeTables(0, 0, 10000);
            ((MetronomeBeat)generator).Beat = beat;
            ((MetronomeBeat)generator).Delay = delay;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            delay += 10;
            ((MetronomeBeat)generator).Delay = delay;
            textBox1.Text = delay.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            delay -= 10;
            ((MetronomeBeat)generator).Delay = delay;
            textBox1.Text = delay.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            beat += 100;
            ((MetronomeBeat)generator).Beat = beat;
            textBox2.Text = (beat/1000.0).ToString("#.0");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            beat -= 100;
            ((MetronomeBeat)generator).Beat = beat;
            textBox2.Text = (beat / 1000.0).ToString("#.0");
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    delay = int.Parse(textBox1.Text);
                    ((MetronomeBeat)generator).Delay = delay;
                }
            }
            catch
            {

            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    beat = (int)(double.Parse(textBox2.Text)*1000);
                    ((MetronomeBeat)generator).Beat = beat;
                }
            }
            catch
            {

            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (player.PlayingSound)
                return;

            ((MetronomeBeat)generator).Running = true;

            generator.Initialize();
            player.SamplingFrequency = generator.SamplingFrequency;
            player.MaxBufferSize = generator.BufferSize;
            player.NoBlocksToPlay = generator.NoBlocksToPlay;

            switch (generator.NoBlocksToPlay)
            {
                case 0:
                    return;
                case 1:
                    player.NoBuffers = 1;
                    generator.GenerateNextBuffer();
                    outputs.bufferSize[0] = generator.BufferSizeLast;
                    outputs.buffer[0] = generator.Buffer[0];
                    break;
                case 2:
                    player.NoBuffers = 2;
                    generator.GenerateNextBuffer();
                    outputs.bufferSize[0] = generator.BufferSize;
                    outputs.buffer[0] = generator.Buffer[0];
                    generator.GenerateNextBuffer();
                    outputs.bufferSize[1] = generator.BufferSizeLast;
                    outputs.buffer[1] = generator.Buffer[1];
                    break;
                default:
                    player.NoBuffers = 2;
                    generator.GenerateNextBuffer();
                    outputs.bufferSize[0] = generator.BufferSize;
                    outputs.buffer[0] = generator.Buffer[0];
                    generator.GenerateNextBuffer();
                    outputs.bufferSize[1] = generator.BufferSize;
                    outputs.buffer[1] = generator.Buffer[1];
                    break;
            }

            player.Finished += new BufferPlayer.FinishedEventHandler(FinishedPlaying);
            player.PlayingError += new BufferPlayer.PlayingErrorEventHandler(PlayingError);
            player.BufferPlayedEvent += new BufferPlayer.BufferPlayedEventHandler(BufferPlayed);

            player.Play();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            player.StopPlaying();

        }

        private void BufferPlayed(object sender, int noBlocksPlayed)
        {
            if (noBlocksPlayed <= generator.NoBlocksToPlay - 2)
            {
                outputs.buffer[generator.ActiveBuffer] = generator.Buffer[generator.ActiveBuffer];
                outputs.bufferSize[generator.ActiveBuffer] = generator.BlockCounter == generator.NoBlocksToPlay - 1 ? generator.BufferSizeLast : generator.BufferSize;
                generator.GenerateNextBuffer();
            }
        }

        private void FinishedPlaying(object sender, EventArgs args)
        {
            ((MetronomeBeat)generator).Running = false;
        }

        private void PlayingError(string error)
        {
            Console.WriteLine("Playing error " + error);
        }

        double f0;
        double f1;
        double T;
    }
}
