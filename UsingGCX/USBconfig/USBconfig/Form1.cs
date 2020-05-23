using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace USBconfig
{
    public partial class Form1 : Form
    {
        string[] descriptorType = new string[38];
        string[] interfaceSubType = new string[9];
        public Form1()
        {
            InitializeComponent();
            descriptorType[1] = "Device";
            descriptorType[2] = "Configuration";
            descriptorType[3] = "String";
            descriptorType[4] = "Interface";
            descriptorType[5] = "Endpoint";
            descriptorType[33] = "CS_Device";
            descriptorType[34] = "CS_Configuration";
            descriptorType[35] = "CS_String";
            descriptorType[36] = "CS_Interface";
            descriptorType[37] = "CS_Endpoint";

            interfaceSubType[1] = "Header";
            interfaceSubType[2] = "Input";
            interfaceSubType[3] = "Output";
            interfaceSubType[4] = "Mixer";
            interfaceSubType[5] = "Selector";
            interfaceSubType[6] = "Feature";
            interfaceSubType[7] = "Processing";
            interfaceSubType[8] = "Extension";

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader reader = new StreamReader("c:/users/jhee/ConfigurationDescriptor.txt");
            int state = 0;
            int count = 0;
            int len = 0;
            int descrType = 0;
            int intfSubtype = 0;
            while (!reader.EndOfStream)
            {
                string s = reader.ReadLine();
                string[] split = s.Split(new char[] { ',' });
                s = split[0];
                int val = int.Parse(s);
                switch (state)
                {
                    case 0:
                        state = 1;
                        len = val;
                        Console.Write("{0,5}", val);
                        count++;
                        break;
                    case 1:
                        descrType = val;
                        Console.Write("{0,15}", descriptorType[val]);
                        state = 2;
                        count++;
                        break;
                    case 2:
                        if(descrType==36)
                        {
                            intfSubtype = val;
                            Console.Write("{0,15}", interfaceSubType[intfSubtype]);
                        }
                        else if (descrType == 5)
                        {
                            Console.Write("{0,7}{1,8}", ((val&0x80)== 128)?"In":"Out", val&0x0f);
                        }
                        else
                            Console.Write("{0,15}", val);
                        state = 3;
                        count++;
                        break;
                    case 3:
                        Console.Write("{0,15}", val);
                        count++;
                        if (count == len)
                        {
                            Console.WriteLine();
                            count = 0;
                            state = 0;
                        }
                        break;
                }
            }
        }
    }
}
