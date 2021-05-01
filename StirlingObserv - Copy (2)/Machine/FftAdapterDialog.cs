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
    public partial class FftAdapterDialog : Form
    {
        Machine machine;

        public FftAdapterDialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                FftAdapterSetup setup = (FftAdapterSetup)machine.functionBlocks[AnalysisType.FFTAdapter].Settings;
                setup.length = 1 << int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.FFTAdapter].Settings = setup;

            }
            catch { }

        }

        private void textBox2_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyValue == 13)
                {
                    FftAdapterSetup setup = (FftAdapterSetup)machine.functionBlocks[AnalysisType.FFTAdapter].Settings;
                    setup.overlap = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.FFTAdapter].Settings = setup;
                }
            }
            catch { }

        }

        private void FftAdapterDialog_Load(object sender, EventArgs e)
        {
            FftAdapterSetup setup = (FftAdapterSetup)machine.functionBlocks[AnalysisType.FFTAdapter].Settings;
            textBox2.Text = setup.overlap.ToString();
        }
    }
}
