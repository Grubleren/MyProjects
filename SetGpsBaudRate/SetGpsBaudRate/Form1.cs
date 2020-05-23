using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Globalization;
using System.Runtime.InteropServices;


namespace Test
{
    public partial class Form1 : Form
    {
        string text;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Interval = 500;

            SerialPort serialPortGps = new SerialPort("COM5");
            serialPortGps.BaudRate = 4800;
            serialPortGps.DataReceived += new SerialDataReceivedEventHandler(SerialPortEventHandler);
            serialPortGps.Open();
            //serialPortGps.WriteLine(AddCheckSumToGpsSentence("$PGRMC,,,,,,,,,,6*") + "\r");
            serialPortGps.WriteLine(AddCheckSumToGpsSentence("$PGRMO,,2*") + "\r");
            serialPortGps.WriteLine(AddCheckSumToGpsSentence("$PGRMO,GPGGA,1*") + "\r");
            serialPortGps.WriteLine(AddCheckSumToGpsSentence("$PGRMO,PGRME,1*") + "\r");
        }

        private string AddCheckSumToGpsSentence(string s)
        {
            byte b = 0;
            for (int i = 1; i < s.Length - 1; i++)
                b ^= (byte)s[i];
            return s + String.Format("{0:X00}", b);
        }

        public void SerialPortEventHandler(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort serialPort = (SerialPort)sender;

            int bytesToRead = serialPort.BytesToRead;

            lock (this)
            {
                for (int i = 0; i < bytesToRead; i++)
                {
                    text +=(char)serialPort.ReadByte();
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lock (this)
            {
                textBox1.Text = text;
            }
        }

    }
}
