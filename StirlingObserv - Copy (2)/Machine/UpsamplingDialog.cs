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
    public partial class UpsamplingDialog : Form
    {
        Machine machine;

        public UpsamplingDialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                UpsamplingSetup setup = (UpsamplingSetup)machine.functionBlocks[AnalysisType.Upsampling].Settings;
                setup.length = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.Upsampling].Settings = setup;
            }
            catch { }

        }

        private void UpsamplingDialog_Load(object sender, EventArgs e)
        {
            
        }
    }
}
