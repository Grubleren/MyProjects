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
    public partial class FftDialog : Form
    {
        Machine machine;

        public FftDialog(Machine machine)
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
                    ((FunctionBlockHandler)machine.functionBlocks[AnalysisType.FBHandler]).PauseSound();
                    ((FunctionBlockHandler)machine.functionBlocks[AnalysisType.FBHandler]).PausePlay();
                    Thread.Sleep(100);

                    int M = int.Parse(((TextBox)sender).Text);

                    FftAdapterSetup setup1 = (FftAdapterSetup)machine.functionBlocks[AnalysisType.FFTAdapter].Settings;
                    setup1.length = 1 << M;
                    machine.functionBlocks[AnalysisType.FFTAdapter].Settings = setup1;

                    FftSetup setup2 = (FftSetup)machine.functionBlocks[AnalysisType.FFTAnalysis].Settings;
                    setup2.M = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.FFTAnalysis].Settings = setup2;

                    ((GraphHandler)machine.functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;

                    ((FunctionBlockHandler)machine.functionBlocks[AnalysisType.FBHandler]).ContinueSound();
                    ((FunctionBlockHandler)machine.functionBlocks[AnalysisType.FBHandler]).ContinuePlay();
                }
            }
            catch { }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                FftSetup setup = (FftSetup)machine.functionBlocks[AnalysisType.FFTAnalysis].Settings;
                setup.averagingType = (FftAnalysis.AveragingType)((ComboBox)sender).SelectedIndex;
                machine.functionBlocks[AnalysisType.FFTAnalysis].Settings = setup;

            }
            catch { }

        }

        private void textBox2_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    FftSetup setup = (FftSetup)machine.functionBlocks[AnalysisType.FFTAnalysis].Settings;
                    setup.numberOfAverages = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.FFTAnalysis].Settings = setup;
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
                    FftSetup setup = (FftSetup)machine.functionBlocks[AnalysisType.FFTAnalysis].Settings;
                    setup.type = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.FFTAnalysis].Settings = setup;
                }
            }
            catch { }

        }

        private void FftDialog_Load(object sender, EventArgs e)
        {
                    FftSetup setup = (FftSetup)machine.functionBlocks[AnalysisType.FFTAnalysis].Settings;
                    textBox1.Text = setup.M.ToString();
                    textBox2.Text = setup.numberOfAverages.ToString();
                    textBox3.Text = setup.type.ToString();
                    comboBox1.Text = setup.averagingType.ToString();
        }
    }
}
