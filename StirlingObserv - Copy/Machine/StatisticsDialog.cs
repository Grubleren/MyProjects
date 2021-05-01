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
    public partial class StatisticsDialog : Form
    {
        Machine machine;

        public StatisticsDialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
        }

        private void textBox1_textChanged(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                StatisticsSetup setup = (StatisticsSetup)machine.functionBlocks[AnalysisType.Statistics].Settings;
                setup.nClass = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.Statistics].Settings = setup;
                ((GraphHandler)machine.functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;
            }
        }

        private void textBox2_textChanged(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                StatisticsSetup setup = (StatisticsSetup)machine.functionBlocks[AnalysisType.Statistics].Settings;
                setup.range = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.Statistics].Settings = setup;
                ((GraphHandler)machine.functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;

            }
        }

        private void StatisticsDialog_Load(object sender, EventArgs e)
        {
                StatisticsSetup setup = (StatisticsSetup)machine.functionBlocks[AnalysisType.Statistics].Settings;
                textBox1.Text = setup.nClass.ToString();
                textBox2.Text = setup.range.ToString();

        }

    }
}