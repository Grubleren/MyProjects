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
        Bitmap bitmapRef;
        Bitmap bitmap;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            bitmapRef = (Bitmap)Bitmap.FromFile(@"C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\imgref.png");

            //Process process = AdbCommand("");
            //StreamReader reader = process.StandardOutput;
            //while (!reader.EndOfStream)
            //{
            //    Console.WriteLine(reader.ReadLine());
            //}

            Process process = AdbCommand("shell");
            for (int c = 3280; c < 4096; c++)
            {
                ShellCommand(process, "screencap -p sdcard/settings.png");
                Thread.Sleep(2000);
                ShellCommand(process, "exit");
                process = AdbCommand(@"pull sdcard/settings.png C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\settings.png");
                Thread.Sleep(2000);
                using (FileStream stream = new FileStream(@"C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\settings.png", FileMode.Open, FileAccess.Read))
                {
                    bitmap = (Bitmap)Bitmap.FromStream(stream);
                }
                
                process = ResetSettings();

                for (int i = 0; i < 12; i++)
                {
                    int b = c >> i;
                    if ((b & 1) == 1)
                        ShellCommand(process, "input tap 200 " + (1060 + 110 * i).ToString());
                }
                ShellCommand(process, "input tap 200 2300");
                Thread.Sleep(20000);
                ShellCommand(process, "screencap -p sdcard/img.png");
                Thread.Sleep(1000);
                ShellCommand(process, "exit");
                process = AdbCommand(@"pull sdcard/img.png C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\img.png");
                Thread.Sleep(1000);

                using (FileStream stream = new FileStream(@"C:\Users\JHee\AppData\Local\Android\sdk\platform-tools\img.png", FileMode.Open, FileAccess.Read))
                {
                    bitmap = (Bitmap)Bitmap.FromStream(stream);
                }
                for (int i = 200; i < 400; i++)
                    for (int j = 1500; j < 1600; j++)
                        if (bitmapRef.GetPixel(i, j) != bitmap.GetPixel(i, j))
                        {
                            Thread.Sleep(100000);
                            return;
                        }

                process = AdbCommand("shell");
                ShellCommand(process, "input keyevent 4");
                Thread.Sleep(1000);
            }
        }

        Process ResetSettings()
        {
            Process process = AdbCommand("shell");
            for (int i = 0; i < 12; i++)
            {
                int y = 1050 + 108 * i;
                int sumR = 0;
                int sumG = 0;
                int sumB = 0;
                for (int j = 0; j < 5; j++)
                    for (int k = 0; k < 5; k++)
                    {
                        Color color = bitmap.GetPixel(1345 + j, y + k);
                        sumR += color.R;
                        sumG += color.G;
                        sumB += color.B;
                    }

                if (sumR > 5000 && sumG < 1000 && sumB < 3000)
                    ShellCommand(process, "input tap 200 " + (y).ToString());

            }
            bitmap.Dispose();
            return process;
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

        //void P(int n)
        //{
        //    if (n == 1)
        //    {
        //        Step(1);
        //        return;
        //    }
        //    P(n - 1);
        //    Step(n);
        //    P(n - 1);

        //}
    }
}
