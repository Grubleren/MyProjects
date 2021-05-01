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
    public partial class BBDialog : Form
    {
        Machine machine;

        public BBDialog(Machine machine)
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
                    BBDetectorSetup setup = (BBDetectorSetup)machine.functionBlocks[AnalysisType.BroadbandDetector].Settings;
                    setup.N = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                    machine.functionBlocks[AnalysisType.BroadbandDetector].Settings = setup;
                }
            }
            catch { }

        }

        private void BBDialog_Load(object sender, EventArgs e)
        {
            BBDetectorSetup setup = (BBDetectorSetup)machine.functionBlocks[AnalysisType.BroadbandDetector].Settings;
            textBox1.Text = setup.N.ToString();
        }
    }
}
