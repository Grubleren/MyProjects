using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace suffolk
{
    public partial class Suffolk : Form
    {
        static private MyClass myClass = null;
        private MyBaseClass.Selection selection = MyBaseClass.Selection.Octave;

        public Suffolk()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            selection = myClass.onSwap(selection);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            myClass.onReset();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            myClass.onPC();
        }

        private void spectrum_Click(object sender, MouseEventArgs e)
        {
            SpectrumView spectrumView = (SpectrumView)sender;

            int x = e.X;

            spectrumView.SetCursor(x);
        }

        private void Suffolk_Load(object sender, EventArgs e)
        {
            myClass = MyClass.Instance(this);
        }

        private void Key_Down(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
                myClass.onReset();
            else if (e.KeyCode == Keys.F6)
                myClass.onPC();
            else if (e.KeyCode == Keys.Enter)
                selection = myClass.onSwap(selection);
        }
    }
}
