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
    public partial class AfilterDialog : Form
    {
        Machine machine;

        public AfilterDialog(Machine machine)
        {
            this.machine = machine;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, KeyEventArgs e)
        {
            try
            {
                AfilterSetup setup = (AfilterSetup)machine.functionBlocks[AnalysisType.AWeighting].Settings;
                setup.length = int.Parse(((TextBox)sender).Text, CultureInfo.InvariantCulture);
                machine.functionBlocks[AnalysisType.AWeighting].Settings = setup;
            }
            catch { }

        }

        private void AfilterDialog_Load(object sender, EventArgs e)
        {
            
        }
    }
}
