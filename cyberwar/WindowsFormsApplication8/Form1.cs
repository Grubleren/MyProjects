using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            Bitmap bitmapRef = (Bitmap)Bitmap.FromFile(@"C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\imgref.png");

            //Process process = AdbCommand("");
            //StreamReader reader = process.StandardOutput;
            //while (!reader.EndOfStream)
            //{
            //    Console.WriteLine(reader.ReadLine());
            //}

            Process process = AdbCommand("shell");
            while (true)
            {
                ShellCommand(process, "screencap -p sdcard/settings.png");
                Thread.Sleep(1000);
                ShellCommand(process, "input tap 200 2300");
                Thread.Sleep(12000);
                ShellCommand(process, "screencap -p sdcard/img.png");
                Thread.Sleep(1000);
                ShellCommand(process, "exit");
                process = AdbCommand(@"pull sdcard/img.png C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\img.png");
                Thread.Sleep(1000);
                
                Bitmap bitmap = (Bitmap)Bitmap.FromFile(@"C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\img.png");
                for (int i = 200; i < 400; i++)
                    for (int j = 1500; j < 1700; j++)
                        if (bitmapRef.GetPixel(i, j) != bitmap.GetPixel(i, j))
                        {
                            Thread.Sleep(100000);
                            return;
                        }
                bitmap.Dispose();

                process = AdbCommand("shell");
                ShellCommand(process, "input keyevent 4");
                Thread.Sleep(1000);
            }
        }

        void ShellCommand(Process process, string s)
        {
            process.StandardInput.WriteLine(s);
        }

        Process AdbCommand(string s)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo(@"C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\adb.exe", s);
            startInfo.RedirectStandardInput = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.UseShellExecute = false;
            return Process.Start(startInfo);

        }

        void P(int n)
        {
            if (n==1)
            {
                Console.WriteLine(1);
                return;
            }
            P(n - 1);
            Console.WriteLine(n);
            P(n - 1);
 
        }
    }
}
