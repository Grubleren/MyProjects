using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

namespace JH.Applications
{
    public partial class PlayBackDialog : Form
    {
        Machine machine;
        OpenFileDialog fileDialog;

        public PlayBackDialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
            fileDialog = new OpenFileDialog();
        }

        private void textBox1_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Playback].Settings;
                    setup.length = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Playback].Settings = setup;
                }
            }
            catch { }

        }

        private void textBox2_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Playback].Settings;
                    setup.delay = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Playback].Settings = setup;

                }
            }
            catch { }

        }

        private void textBox5_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Playback].Settings;
                    setup.nChannels = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Playback].Settings = setup;
                }
            }
            catch { }

        }

        private void textBox3_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Playback].Settings;
                    setup.sesitivity = double.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Playback].Settings = setup;
                }
            }
            catch { }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = fileDialog.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string path = fileDialog.FileName;

                    ((FunctionBlockHandler)machine.functionBlocks[AnalysisType.FBHandler]).StopPlay();

                    SoundCardSetup setup = machine.functionBlocks[AnalysisType.Playback].Settings as SoundCardSetup;
                    setup.path = path;
                    machine.functionBlocks[AnalysisType.Playback].Settings = setup;

                    machine.functionBlocks[AnalysisType.FFTAnalysis].Reset();
                    ((FunctionBlockHandler)machine.functionBlocks[AnalysisType.FBHandler]).StartPlay();
                }
            }
            catch { }

        }

        private void PlayBackDialog_Load(object sender, EventArgs e)
        {
            SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Playback].Settings;
            textBox2.Text = setup.delay.ToString();
            textBox3.Text = setup.sesitivity.ToString();
            textBox5.Text = setup.nChannels.ToString();
        }

    }
}
