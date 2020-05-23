using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using BK.Platform.Utility;
using BK.Platform.Data;


namespace WindowsFormsApplication3
{
    public partial class Form1 : Form
    {
        private IParameter p;
        int x;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Handler(object sender, ParameterEventArgs e)
        {
            switch (e.Part)
            {
                case ParameterChange.Undefined:
                    x = p.ValueInt32;
                    break;
                case ParameterChange.UndefinedValue:
                    break;
                case ParameterChange.Value:
                    x = p.ValueInt32;
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            p = ParameterFactory.CreateParameter("P", DataType.Int, 0);
            p.AfterChange += new ParameterEventHandler(Handler);
            p.UndefinedValue = int.MinValue;
            p.Undefined = true;
            x = p.ValueInt32;
            p.ValueInt32 = 27;
            p.Undefined = true;
            p.Undefined = false;
        }
    }
}
