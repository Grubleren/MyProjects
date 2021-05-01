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

namespace JH.Applications
{
    public partial class SoundCardDialog : Form
    {
        Machine machine;

        public SoundCardDialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Soundcard].Settings;
                    setup.length = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Soundcard].Settings = setup;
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
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Soundcard].Settings;
                    setup.samplingFrequency = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Soundcard].Settings = setup;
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
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Soundcard].Settings;
                    setup.sesitivity = double.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Soundcard].Settings = setup;
                }
            }
            catch { }

        }

        private void textBox4_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Soundcard].Settings;
                    setup.nChannels = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Soundcard].Settings = setup;
                }
            }
            catch { }

        }

        private void SoundCardDialog_Load(object sender, EventArgs e)
        {
            SoundCardSetup setup = (SoundCardSetup)machine.functionBlocks[AnalysisType.Soundcard].Settings;
            textBox3.Text = setup.sesitivity.ToString();
            textBox4.Text = setup.nChannels.ToString();
        }

    }
}
