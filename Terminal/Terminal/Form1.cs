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

namespace Terminal
{
    public partial class Form1 : Form
    {
        string text;
        StreamWriter writer;
        SerialPort serialPort;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Interval = 500;

            writer = new StreamWriter("C:\\terminalLog.txt");

            serialPort = new SerialPort("COM1");
            serialPort.BaudRate = 19200;
            serialPort.DataReceived += new SerialDataReceivedEventHandler(SerialPortEventHandler);
            serialPort.Open();
            //serialPort.WriteLine("0XU,B=19200\r");
            //serialPort.WriteLine("0XZ\r");
        }

        public void SerialPortEventHandler(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort serialPort = (SerialPort)sender;

            int bytesToRead = serialPort.BytesToRead;

            string buffer = "";

            lock (this)
            {
                for (int i = 0; i < bytesToRead; i++)
                {
                    buffer += (char)serialPort.ReadByte();
                }

                writer.Write(buffer);

                text += buffer;
                if (text.Length > 1000)
                {
                    writer.Flush();
                    text = "";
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

        private void button1_Click(object sender, EventArgs e)
        {
            writer.Close();
            serialPort.Close();
        }


    }
}
