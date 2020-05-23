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
    public partial class GeneratorDialog : Form
    {
        Machine machine;

        public GeneratorDialog(Machine machine)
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
                    GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
                    setup.samplingFrequency = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Generator].Settings = setup;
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
                    GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
                    setup.frequency = double.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Generator].Settings = setup;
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
                    GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
                    setup.level = double.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Generator].Settings = setup;
                }
            }
            catch { }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
                setup.generatorType = (GeneratorType)((ComboBox)sender).SelectedIndex;
                machine.functionBlocks[AnalysisType.Generator].Settings = setup;
            }
            catch { }

        }

        private void textBox5_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
                    setup.length = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Generator].Settings = setup;
                }
            }
            catch { }

        }

        private void textBox6_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
                    setup.delay = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.Generator].Settings = setup;
                }
            }
            catch { }

        }

        private void GeneratorDialog_Load(object sender, EventArgs e)
        {
            GeneratorSetup setup = (GeneratorSetup)machine.functionBlocks[AnalysisType.Generator].Settings;
            textBox2.Text = setup.frequency.ToString();
            textBox3.Text = setup.level.ToString();
            textBox6.Text = setup.delay.ToString();
            comboBox1.Text = setup.generatorType.ToString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
