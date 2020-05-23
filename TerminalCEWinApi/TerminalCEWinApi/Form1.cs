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

using BKWin32 = BK.Platform.Utility.Win32;

namespace TerminalCEWinApi
{
    public unsafe partial class Form1 : Form
    {
        StreamWriter writer;
        byte[] buffer = new byte[1000];
        IntPtr hPort;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            writer = new StreamWriter("SD Card\\terminalLog.txt");

            hPort = IntPtr.Zero;
            BKWin32.IO.WIN32_DCB dCB;
                     
            hPort = BKWin32.File.CreateFile("SER2:", BKWin32.File.GENERIC_READ | BKWin32.File.GENERIC_WRITE, 0, null, BKWin32.File.OPEN_EXISTING, 0, (IntPtr)null);

            BKWin32.IO.GetCommState(hPort, out dCB);

            dCB.dCBLength = Marshal.SizeOf(typeof(BKWin32.IO.WIN32_DCB));
            dCB.baudRate = (int)BKWin32.IO.BAUD_RATES.CBR_19200;
            dCB.byteSize = 8;
            dCB.parity = (int)BKWin32.IO.PARITY.NOPARITY;
            dCB.stopBits = (int)BKWin32.IO.STOPBITS.ONESTOPBIT;
            dCB.fBitFields = (int)0;
            dCB.fBitFields |= BKWin32.IO.MODE_BINARY;
            dCB.fBitFields |= BKWin32.IO.DTR_CONTROL_DISABLE;
            dCB.xOnLimit = 1;
            dCB.xOffLimit = 1;
            dCB.xOffChar = (byte)' ';
            dCB.xOnChar = (byte)' ';
            dCB.errorChar = (byte)' ';
            dCB.eofChar = (byte)' ';
            dCB.evtChar = (byte)' ';
            BKWin32.IO.SetCommState(hPort, ref dCB);

            WriteLine("0XZ"); Thread.Sleep(100);
            WriteLine("0XU,M=P"); Thread.Sleep(100);
            WriteLine("0SU,R=1010000000000000"); Thread.Sleep(100);
            WriteLine("0SU,I=1,S=Y,H=Y"); Thread.Sleep(100);
            WriteLine("0WU,R=0100100000000000"); Thread.Sleep(100);
            WriteLine("0WU,I=1,A=1,U=M,D=0,N=W"); Thread.Sleep(100);
            WriteLine("0TU,R=1101000000000000"); Thread.Sleep(100);
            WriteLine("0TU,I=1,P=H,T=C"); Thread.Sleep(100);
            WriteLine("0RU,R=1000000000000000"); Thread.Sleep(100);
            WriteLine("0RU,I=60,U=M,S=M,M=T,Z=A"); Thread.Sleep(100);
            WriteLine("0XU"); Thread.Sleep(100);
            WriteLine("0XU,M=a"); Thread.Sleep(100);
            WriteLine("0XZ"); Thread.Sleep(100);

            timer1.Enabled = true;
            timer1.Interval = 500;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lock (this)
            {
                int bytesRead;

                ReadBytes(buffer, out bytesRead);

                if (bytesRead > 0)
                {

                    string s = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    writer.WriteLine(bytesRead);
                    writer.Write(s);

                    textBox1.Text = bytesRead.ToString() + s;
                }
            }
        }

        void ReadBytes(byte[] buffer, out int dwNumBytesReadTotal)
        {
            unsafe
            {
                fixed (byte* pByte = &buffer[0])
                {
                    BKWin32.File.ReadFile(hPort, (IntPtr)pByte, buffer.Length, out dwNumBytesReadTotal, IntPtr.Zero);
                }
            }
        }

        public unsafe int WriteBytes(byte[] buffer, int bytesToWrite)
        {
            int bytesWritten;

            fixed (byte* pByte = &buffer[0])
            {
                BKWin32.File.WriteFile(hPort, (IntPtr)pByte, bytesToWrite, out bytesWritten, IntPtr.Zero);
            }

            int error = BKWin32.Error.GetLastError();

            return bytesWritten;
        }

        public unsafe int WriteBytes(byte[] buffer)
        {
            return WriteBytes(buffer, buffer.Length);
        }

        public int Write(string stringData)
        {
            return WriteBytes(Encoding.ASCII.GetBytes(stringData));
        }

        public int WriteLine(string stringData)
        {
            return WriteBytes(Encoding.ASCII.GetBytes(stringData + "\r\n"));
        }


        private void button1_Click(object sender, EventArgs e)
        {
            lock (this)
            {
                BKWin32.File.CloseHandle(hPort);
                timer1.Enabled = false;
                writer.Close();
            }
        }

    }
}