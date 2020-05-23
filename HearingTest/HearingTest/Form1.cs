using System;
using System.Collections.Generic;
using System.Windows.Forms;
using JH.Applications;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Threading;

namespace HearingTest
{
    public partial class Form1 : Form
    {
        List<Label> labels = new List<Label>();
        List<NumericUpDown> numerics = new List<NumericUpDown>();
        List<Button> buttons = new List<Button>();
        MediaPlayer player = new MediaPlayer();
        CPBFilterBank filterBank = new CPBFilterBank(OctaveFilterType.ThirdOctave, 100, 8000, 48000);
        IRTGenerator generator = new Sine();
        int currentIndex;
        string[] frequencies = new string[] { "100 Hz", "125 Hz", "160 Hz", "200 Hz", "250 Hz", "315 Hz", "400 Hz", "500 Hz", "630 Hz", "800 Hz", "1 kHz", "1.25 kHz", "1.60 kHz", "2 kHz", "2.5 kHz", "3.15 kHz", "4 kHz", "5 kHz", "6.3 kHz", "8 kHz", "10 kHz" };

        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < 21; i++)
            {
                Label l = new Label();
                labels.Add(l);
                l.Text = frequencies[i];
                l.Size = new Size(50, 15);
                l.Name = i.ToString();

                NumericUpDown n = new NumericUpDown();
                numerics.Add(n);
                n.Size = new Size(120, 20);
                n.Name = i.ToString();
                n.Value = 25;
                n.ValueChanged += new EventHandler(numericUpDown_ValueChanged);
                Button b = new Button();
                buttons.Add(b);
                b.Size = new Size(20, 20);
                b.Name = i.ToString();
                b.Click += new EventHandler(button_Click);
                b.Image = global::HearingTest.Properties.Resources.red;
                if (i < 10)
                {
                    l.Location = new Point(30, 130 + 30 * i);
                    n.Location = new Point(80, 130 + 30 * i);
                    b.Location = new Point(205, 130 + 30 * i);
                }
                else
                {
                    l.Location = new Point(295, 130 + 30 * (i - 10));
                    n.Location = new Point(345, 130 + 30 * (i - 10));
                    b.Location = new Point(470, 130 + 30 * (i - 10));
                }
                Controls.Add(l);
                Controls.Add(n);
                Controls.Add(b);
            }


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button_Click(object sender, EventArgs e)
        {
            int index = int.Parse((sender as Button).Name);

            for (int i = 0; i < buttons.Count; i++)
                buttons[i].Image = global::HearingTest.Properties.Resources.red;

            if (generator.Running && index == currentIndex)
            {
                buttons[index].Image = global::HearingTest.Properties.Resources.red;
                player.StopPlayer();
            }
            else
            {
                player.StopPlayer();
                generator.SetLevel(decimal.ToDouble(numerics[index].Value));
                buttons[index].Image = global::HearingTest.Properties.Resources.green;
                generator.SetFrequency(100 * Math.Pow(10, index * 0.1));
                generator.Play();
                currentIndex = index;
            }
        }

        private void numericUpDown_ValueChanged(object sender, EventArgs e)
        {
            int index = int.Parse((sender as NumericUpDown).Name);

            if (index == currentIndex)
                generator.SetLevel(decimal.ToDouble(numerics[index].Value));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
                generator.SetNChannels(2);
            else
                generator.SetNChannels(1);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
                generator.SetLeft(false);
            else
                generator.SetLeft(true);
        }

    }

}
