using System;
using System.Windows.Forms;
using Microsoft.Win32;
using System.IO;
using System.Collections;
using System.Drawing.Imaging;

namespace JH.Applications
{
    public partial class BlindRTForm : Form
    {
        const double dBScaling = 30000.0 / 60;

        const string musicItem = "Musik";
        string musicPath;
        string logPath;
        int samplingFrequency;
        public int loggingTime = 5; // ms
        public int minDynamicRange = 0;
        public int rtResolution = 100; // ms
        public int maxRT = 10; // s
        public short startLevel = 5;
        public short range = 20;
        public int minN = 10;
        public int hyst = 5;

        WaveIO musicWaveIO = new WaveIO();
        WaveIO logWaveIO = new WaveIO();
        WaveIO logExpWaveIO = new WaveIO();

        FileStream musicStream;
        BinaryReader musicReader;
        FileStream logStream;
        BinaryWriter logWriter;
        FileStream logExpStream;
        BinaryWriter logExpWriter;
        BinaryReader logReader;

        public BlindRTForm()
        {
            InitializeComponent();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = ReadRegistryEntry(musicItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                musicPath = openFileDialog.FileName;
                WriteRegistryKey(musicItem, musicPath);
                GenerateLog(musicPath);
                MessageBox.Show("Log generated");
            }
            else
                MessageBox.Show("No music selected");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = ReadRegistryEntry(musicItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                logPath = openFileDialog.FileName;
                WriteRegistryKey(musicItem, logPath);
                Calculate(logPath);
                MessageBox.Show("RT calculated");
            }
            else
                MessageBox.Show("No log selected");
        }

        public string GenerateLog(string musicPath)
        {
            string logPath = Path.GetDirectoryName(musicPath) + "\\" + Path.GetFileNameWithoutExtension(musicPath) + "Log.wav";
            string logExpPath = Path.GetDirectoryName(musicPath) + "\\" + Path.GetFileNameWithoutExtension(musicPath) + "LogExp.wav";
            musicStream = new FileStream(musicPath, FileMode.Open);
            musicReader = new BinaryReader(musicStream);
            logStream = new FileStream(logPath, FileMode.Create);
            logWriter = new BinaryWriter(logStream);
            logExpStream = new FileStream(logExpPath, FileMode.Create);
            logExpWriter = new BinaryWriter(logExpStream);

            musicWaveIO.ReadWaveFileInfo(musicReader);
            musicStream.Seek(musicWaveIO.DataStart, SeekOrigin.Begin);
            samplingFrequency = musicWaveIO.SamplingFrequency;


            double samplesPerLogging = samplingFrequency / 1000.0 * loggingTime;
            uint musicSize = musicWaveIO.DataSize / musicWaveIO.BlockAlign;
            int noLogs = (int)(musicSize / samplesPerLogging);
            double[] log = new double[noLogs];
            logWaveIO.SamplingFrequency = (int)(1000.0 / loggingTime);
            logWaveIO.SaveWaveHeader(logWriter, noLogs, 1);
            double beta = 0.008299;
            double alpha = 1 - beta;
            double y;
            double y_1 = 0;


            double[] level = new double[1];
            double sum;
            int lastIndex = 0;
            for (int i = 0; i < noLogs; i++)
            {
                sum = 0;
                int index = (int)Math.Round((i + 1) * samplesPerLogging);
                for (int j = lastIndex; j < index; j++)
                {
                    musicWaveIO.ReadSamples(musicReader, level);
                    level[0] += 0;
                    double l = level[0] * level[0];
                    sum += l;
                    //y = alpha * y_1 + beta * l;
                    //y_1 = y;
                    //logExpWriter.Write(Math.Sqrt(y));
                }
                log[i] = 10 * Math.Log10(sum / (index - lastIndex));
                lastIndex = index;
            }

            double max = double.MinValue;
            double min = double.MaxValue;
            for (int i = 0; i < noLogs; i++)
            {
                if (log[i] > max)
                    max = log[i];

                if (log[i] < min)
                    min = log[i];
            }

            for (int i = 0; i < noLogs; i++)
            {
                if (log[i] < max - 100)
                    log[i] = max - 100;
            }

            for (int i = 0; i < noLogs; i++)
            {
                logWriter.Write((short)((log[i] - max) * dBScaling + 32767));
            }

            musicReader.Close();
            logWriter.Close();
            logExpWriter.Close();

            return logPath;
        }

        public void Calculate(string logPath)
        {
            logStream = new FileStream(logPath, FileMode.Open);
            logReader = new BinaryReader(logStream);
            logWaveIO.ReadWaveFileInfo(logReader);
            logStream.Seek(logWaveIO.DataStart, SeekOrigin.Begin);
            loggingTime = (int)(1000.0 / logWaveIO.SamplingFrequency);
            double[] savedLog = new double[logWaveIO.DataSize / logWaveIO.BlockAlign];
            double[] input = new double[1];
            for (int i = 0 ; i < savedLog.Length; i++)
            {
                logWaveIO.ReadSamples(logReader, input);
                savedLog[i] = input[0] * Math.Pow(2, -16);
            }

            double[] backDecay = new double[savedLog.Length];
            //BackwardIntegration(reducedLog, backDecay, 14000);
            //for (int i = 0; i < reducedLog.Length; i++)
            //    reducedLog[i] = backDecay[i];
            //backDecay = new double[savedLog.Length];
            //BackwardIntegration(savedLog, backDecay, 14000);
            //for (int i = 0; i < savedLog.Length; i++)
            //    savedLog[i] = backDecay[i];
            string fileDirectory = Path.GetDirectoryName(logPath);
            string fileName = Path.GetFileNameWithoutExtension(logPath);
            fileName = fileName.Substring(0, fileName.Length - 3);


            StreamWriter rtWriter = new StreamWriter(fileDirectory + "\\" + fileName + "RT.txt");
            StreamWriter histWriter = new StreamWriter(fileDirectory + "\\" + fileName + "Hist.txt");

            rtWriter.WriteLine("Max time  Max level  Dynamic range  Length    Xi    RT");

            int overrangeCount = 0;
            int[] histogram = new int[(int)Math.Round(maxRT / (rtResolution / 1000.0))];
            int countRT = 0;
            double sumRT = 0;
            ArrayList decay;
            double rt;
            double xi;
            double alpha;
            double beta;

            try
            {
                int index = 0;
                double level = double.MinValue;
                int maxIndex = -1;
                int minIndex;

                while (true)
                {
                    if (!FindDecay(savedLog, ref maxIndex, out minIndex, ref index, ref level))
                        break;

                    decay = new ArrayList();
                    for (int i = maxIndex; i <= minIndex; i++)
                        decay.Add(savedLog[i]);

                    int startIndex = 0;
                    int stopIndex = 0;
                    double maxLevel = (double)decay[0] / dBScaling;
                    for (int i = 0; i < decay.Count; i++)
                    {
                        level = (double)decay[i] / dBScaling;
                        if (level <= maxLevel - startLevel)
                        {
                            startIndex = i;
                            break;
                        }
                    }
                    for (int i = startIndex; i < decay.Count; i++)
                    {
                        level = (double)decay[i] / dBScaling;
                        if (level <= maxLevel - startLevel - range)
                        {
                            stopIndex = i;
                            break;
                        }
                    }
                    if (stopIndex - startIndex >= 2)
                    {
                        LinearRegression(decay, startIndex, stopIndex, out alpha, out beta, out xi);
                        rt = -60 / (alpha / dBScaling / (loggingTime / 1000.0));
                    }
                    else
                    {
                        rt = 0;
                        xi = 0;
                    }

                    maxLevel = (double)decay[0] / dBScaling;
                    double minLevel = (double)decay[decay.Count - 1] / dBScaling;
                    double dynamicRange = maxLevel - minLevel;

                    if (rt > 0 && dynamicRange > minDynamicRange && xi < 1000 && decay.Count >= minN)
                    {
                        if (rt >= maxRT)
                            overrangeCount++;
                        else
                        {
                            rtWriter.WriteLine(string.Format("{0,8:0.0}{1,11:0.0}{2,15:0.0}{3,8}{4,6:0.0}{5,6:0.00}", maxIndex * loggingTime / 1000.0, maxLevel, dynamicRange, decay.Count, xi, rt));
                            sumRT += rt;
                            countRT++;
                            int index1 = (int)(rt / (rtResolution / 1000.0));
                            histogram[index1]++;
                        }
                    }

                    maxIndex = minIndex + 1;
                }
            }
            catch
            {
            }
            finally
            {
                if (countRT > 0)
                    rtWriter.WriteLine("Average RT: {0,6:0.00}", sumRT / countRT);

                for (int i = 0; i < histogram.Length; i++)
                {
                    histWriter.WriteLine(string.Format("{0,4:0.0}{1,6}", i * rtResolution / 1000.0, histogram[i]));
                }

                histWriter.WriteLine("Overrange count: {0}", overrangeCount);
                histWriter.Close();
                logReader.Close();
                rtWriter.Close();
            }
        }

        private bool FindDecay(double[] reducedLog, ref int maxIndex, out int minIndex, ref int index, ref double level)
        {
            minIndex = 0;
            double lastLevel;
            double[] input = new double[1];

            if (index >= reducedLog.Length)
                return false;

            do
            {
                lastLevel = level;
                maxIndex++;
                level = reducedLog[index];
                index++;
            }
            while (level >= lastLevel && index < reducedLog.Length);

            if (index >= reducedLog.Length)
                return false;

            maxIndex--;
            minIndex = maxIndex + 1;
            double levelCompare = level;
                do
                {
                    lastLevel = levelCompare;
                    minIndex++;
                    level = reducedLog[index];
                    index++;
                    if (level > lastLevel && level <= lastLevel + hyst * dBScaling)
                        levelCompare = lastLevel;
                    else
                        levelCompare = level;
                }
                while (levelCompare <= lastLevel && index < reducedLog.Length);
            minIndex--;

            return true;
        }

        private void LinearRegression(ArrayList decay, int startIndex, int stopIndex, out double alpha, out double beta, out double xi)
        {
            double sumX = 0;
            double sumX2 = 0;
            double sumY = 0;
            double sumY2 = 0;
            double sumXY = 0;
            int count = 0;
            double maxLevel = (double)decay[0];

            for (int i = startIndex; i < stopIndex; i++)
            {
                double level = (double)decay[i];
                sumX += i;
                sumY += level;
                sumX2 += i * i;
                sumY2 += level * level;
                sumXY += i * level;
                count++;
            }

            if (count < 2)
            {
                alpha = 0;
                beta = 0;
                xi = 0;
                return;
            }

            alpha = (count * sumXY - sumX * sumY) / (count * sumX2 - sumX * sumX);
            beta = sumY / count - alpha * sumX / count;
            xi = 1000 * (1 - (Math.Pow((count * sumXY - sumX * sumY), 2) / ((count * sumX2 - sumX * sumX) * (count * sumY2 - sumY * sumY))));
        }

        private void BackwardIntegration(double[] decay, double[] backDecay, double endLevel)
        {
            int len = decay.Length;
            backDecay[len - 1] = Math.Pow(10, endLevel / dBScaling / 10);
            for (int i = len - 2; i >= 0; i--)
            {
                backDecay[i] = (double)backDecay[i + 1] + Math.Pow(10, (double)decay[i] / dBScaling / 10); 
            }
            for (int i = 0; i < len; i++)
                backDecay[i] = 10 * Math.Log10((double)backDecay[i]) * dBScaling;
        }

        private string ReadRegistryEntry(string item)
        {
            RegistryKey rk = Registry.CurrentUser;
            RegistryKey rk1;

            rk1 = rk.OpenSubKey(@"Software\Bruel and Kjaer\IR from esweep");

            if (rk1 == null)
                return "";

            // Get the data from a specified item in the key.
            return (String)rk1.GetValue(item);
        }

        private void WriteRegistryKey(string item, string data)
        {
            RegistryKey rk = Registry.CurrentUser;
            RegistryKey rk1;

            rk1 = rk.OpenSubKey(@"Software\Bruel and Kjaer\IR from esweep", true);

            if (rk1 == null)
            {
                //Key is null so the software has never run on this PC
                rk1 = rk.OpenSubKey(@"Software", true);
                rk1 = rk1.CreateSubKey(@"Bruel and Kjaer\IR from esweep");
            }

            rk1.SetValue(item, data);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = loggingTime.ToString();
            textBox2.Text = minDynamicRange.ToString();
            textBox3.Text = rtResolution.ToString();
            textBox4.Text = maxRT.ToString();
            textBox5.Text = startLevel.ToString();
            textBox6.Text = range.ToString();
            textBox7.Text = minN.ToString();
            textBox8.Text = hyst.ToString();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            loggingTime = int.Parse(textBox1.Text);


            //Bitmap b = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            //Graphics g = Graphics.FromImage(b);
            //g.Clear(Color.White);
            //Pen p = new Pen(Color.Black);
            //g.DrawLine(p, 0, 0, 50, 50);
            //pictureBox1.Image = b;
            //pictureBox1.Image.Save("C:/image.bmp", ImageFormat.Bmp);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            minDynamicRange = int.Parse(textBox2.Text);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            rtResolution = int.Parse(textBox3.Text);
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            maxRT = int.Parse(textBox4.Text);
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            startLevel = short.Parse(textBox5.Text);
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            range = short.Parse(textBox6.Text);
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            minN = int.Parse(textBox7.Text);
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            hyst = int.Parse(textBox8.Text);
        }

    }
}