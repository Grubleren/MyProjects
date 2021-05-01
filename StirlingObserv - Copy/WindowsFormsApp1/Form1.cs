using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public unsafe partial class Form1 : Form
    {
        int fs;
        double phi;
        double phi0;
        double delta;
        short[] data;
        byte[] byteBuffer;
        int N;
        double T;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fs  = 48000;
            double f0 = 1000;
            double f1 = 20000;
            T = 10;

            double beta = Math.Log(f1 / f0) / T;
            delta = Math.Exp(beta / fs);
            phi0 = -2 * Math.PI * f0 / beta;
            phi = -phi0;

            N = 9600;
            data = new short[N / 2];
            byteBuffer = new byte[N];

        }

        void Go()
        {
            InitPlayer(1, N * 2, fs);
            Thread thread = new Thread(new ThreadStart(GoGo));
            thread.Start();
        }
        void GoGo()
        { 
            for (int i = 0; i < T*fs*2/N; i++)
            {
                GenerateBuffer(data, byteBuffer);
                fixed (byte* pBuffer = byteBuffer)
                    Console.WriteLine( Play(N, pBuffer));
                Thread.Sleep(1);
            }
            StopPlaying();
        }

        void GenerateBuffer(short[] data, byte[] bytebuffer)
        {
            for (int i=0;i< data.Length;i++)
            {
                data[i] = (short)(20000 * Math.Sin(phi+phi0));
                phi *= delta;
            }
            Buffer.BlockCopy(data, 0, bytebuffer, 0, bytebuffer.Length);
        }

        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool InitPlayer(int nChannels, int bufLen, int fs);
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int Play(int nBuffer, byte* pBuffer);
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool StopPlaying();

        private void button1_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }
    }
}
