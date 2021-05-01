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
    public partial class Cpb3Dialog : Form
    {
        Machine machine;

        public Cpb3Dialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                CpbSetup setup = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
                setup.length = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings = setup;

            }
            catch { }

        }

        private void textBox2_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                CpbSetup setup = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
                setup.samplingFrequency = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings = setup;

            }
            catch { }

        }

        private void textBox3_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    CpbSetup setup1 = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
                    setup1.lowFrequency = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings = setup1;

                    setup1 = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
                    DetectorBankSetup setup2 = (DetectorBankSetup)machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings;
                    setup2.nDetectors = setup1.nFilters;
                    machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings = setup2;

                    machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].DataType = "All";

                    ((GraphHandler)machine.functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;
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
                    CpbSetup setup1 = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
                    setup1.highFrequency = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings = setup1;

                    setup1 = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
                    DetectorBankSetup setup2 = (DetectorBankSetup)machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings;
                    setup2.nDetectors = setup1.nFilters;
                    machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings = setup2;

                    machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].DataType = "All";

                    ((GraphHandler)machine.functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;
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
                    DetectorBankSetup setup = (DetectorBankSetup)machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings;
                    setup.N = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings = setup;
                }
            }
            catch { }

        }

        private void Cpb3Dialog_Load(object sender, EventArgs e)
        {
            CpbSetup setup = (CpbSetup)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis].Settings;
            textBox3.Text = setup.lowFrequency.ToString();
            textBox4.Text = setup.highFrequency.ToString();
            DetectorBankSetup setup1 = (DetectorBankSetup)machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank].Settings;
            textBox5.Text = setup1.N.ToString();
        }

    }
}
