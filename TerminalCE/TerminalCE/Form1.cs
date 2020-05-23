using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Collections;

namespace TerminalCE
{
    public partial class Form1 : Form
    {
        string text = "";
        string saveBufferGps = "";
        string saveBufferWeather = "";
        StreamWriter writerGps;
        StreamWriter writerWeather;
        SerialPort serialPortGps;
        SerialPort serialPortWeather;
        int flushCounterGps;
        int flushCounterWeather;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            timer1.Interval = 1000;

            flushCounterGps = 0;
            flushCounterWeather = 0;

            writerGps = new StreamWriter("SD Card\\terminalLogGps.txt");
            writerWeather = new StreamWriter("SD Card\\terminalLogWeather.txt");

            serialPortGps = new SerialPort("SER1:");
            serialPortGps.BaudRate = 4800;
            serialPortGps.DataReceived += new SerialDataReceivedEventHandler(SerialPortEventHandlerGps);
            serialPortGps.Open();

            serialPortWeather = new SerialPort("SER2:");
            serialPortWeather.BaudRate = 19200;
            serialPortWeather.DataReceived += new SerialDataReceivedEventHandler(SerialPortEventHandlerWeather);
            serialPortWeather.Open();
        }

        public void SerialPortEventHandlerGps(object sender, SerialDataReceivedEventArgs e)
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

                writerGps.Write(buffer);

                AddToText(buffer, ref saveBufferGps);

                flushCounterGps++;
                if (flushCounterGps > 100)
                {
                    writerGps.Flush();
                    flushCounterGps = 0;
                }
            }
        }

        public void SerialPortEventHandlerWeather(object sender, SerialDataReceivedEventArgs e)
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

                writerWeather.Write(buffer);

                AddToText(buffer, ref saveBufferWeather);

                flushCounterWeather++;
                if (flushCounterWeather > 100)
                {
                    writerWeather.Flush();
                    flushCounterWeather = 0;
                }
            }
        }

        private void AddToText(string buffer, ref string saveBuffer)
        {
            int index = buffer.IndexOf('\n');
            if (index >= 0)
            {
                text += saveBuffer + buffer.Substring(0, index + 1);
                if (index < buffer.Length - 1)
                    saveBuffer = buffer.Substring(index + 1);
                else
                    saveBuffer = "";
            }
            else
                saveBuffer += buffer;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lock (this)
            {
                textBox1.Text = text;
                textBox1.Select(text.Length, 0);
                textBox1.ScrollToCaret();

                ArrayList list = new ArrayList();

                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == '\n')
                        list.Add(i);
                }

                int count = list.Count;

                if (count > 50)
                    text = text.Substring((int)list[count - 1 - 50] + 1);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            writerGps.Close();
            writerWeather.Close();
            serialPortGps.Close();
            serialPortWeather.Close();
        }

    }
}