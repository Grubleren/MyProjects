using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Microsoft.Win32;

using JH.Applications;


namespace Sweep_generator
{
    public partial class Form1 : Form
    {
        const string pathItem = "Path";

        const string samplingFrequencyItem =    "SampingFrequency";
        const string sweepTimeItem =            "SweepTime";
        const string startFrequencyItem =       "StartFrequency";
        const string stopFrequencyItem =        "StopFrequency";
        const string betaItem =                 "Beta";
        const string fadeInTimeItem =           "FadeInTime";
        const string fadeOutTimeItem =          "FadeOutTime";
        const string sweepTypeItem =            "SweepType";
        
        const string regKey =                   @"Bruel and Kjaer\Sweep generator";

        string path;

        int samplingFrequency = 48000;
        double sweepTime = 20;
        double startFrequency = 100;
        double stopFrequency = 15000;
        double beta = 0.25;
        double fadeInTime = 1;
        double fadeOutTime = 1;
        string sweepType = WaveIO.SweepTypes.Linear.ToString();
        bool donotUpdate = false;
        WaveIO waveIO;

        public Form1()
        {
            InitializeComponent();
            try
            {
                string s = RegistryEdit.ReadRegistryEntry(samplingFrequencyItem);
                if (s != null && s != "")
                    samplingFrequency = int.Parse(s);
                s = RegistryEdit.ReadRegistryEntry(sweepTimeItem);
                if (s != null && s != "")
                    sweepTime = double.Parse(s);
                s = RegistryEdit.ReadRegistryEntry(startFrequencyItem);
                if (s != null && s != "")
                    startFrequency = double.Parse(s);
                s = RegistryEdit.ReadRegistryEntry(stopFrequencyItem);
                if (s != null && s != "")
                    stopFrequency = double.Parse(s);
                s = RegistryEdit.ReadRegistryEntry(betaItem);
                if (s != null && s != "")
                    beta = double.Parse(s);
                s = RegistryEdit.ReadRegistryEntry(fadeInTimeItem);
                if (s != null && s != "")
                    fadeInTime = double.Parse(s);
                s = RegistryEdit.ReadRegistryEntry(fadeOutTimeItem);
                if (s != null && s != "")
                    fadeOutTime = double.Parse(s);
                sweepType = RegistryEdit.ReadRegistryEntry(sweepTypeItem);
            }
            catch { }
            if (sweepType != WaveIO.SweepTypes.Exponential.ToString())
            {
                radioButton1.Checked = true;
            }
            else
            {
                radioButton2.Checked = true;
            }
            textBox1.Text = samplingFrequency.ToString();
            textBox2.Text = sweepTime.ToString();
            textBox3.Text = startFrequency.ToString();
            textBox4.Text = stopFrequency.ToString();
            textBox5.Text = beta.ToString();
            textBox6.Text = fadeInTime.ToString();
            textBox7.Text = fadeOutTime.ToString();

            path = RegistryEdit.ReadRegistryEntry(pathItem);
        }

        /// <summary>
        /// Event handler for generating and saving the sweep
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void generate_Click(object sender, EventArgs e)
        {
            saveFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(pathItem);
            saveFileDialog.FileName = "";
            saveFileDialog.DefaultExt = "wav";
            DialogResult result = saveFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                path = saveFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(pathItem, path);


                int maxLevel = 30000;

                FileStream stream = new FileStream(path, FileMode.Create);
                BinaryWriter writer = new BinaryWriter(stream);

                if (radioButton1.Checked)
                    GenerateLinearSweep(writer, maxLevel);
                else
                    GenerateExponentialSweep(writer, maxLevel);

                waveIO.AddSweepChunck(writer);
                writer.Close();
            }
        }

        /// <summary>
        /// Generate linear sweep
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="maxLevel"></param>
        private void GenerateLinearSweep(BinaryWriter writer, int maxLevel)
        {
            double deltaT = 1.0 / samplingFrequency;
            int noSamples = (int)Math.Round(sweepTime * samplingFrequency);
            double sweepRate = (stopFrequency - startFrequency) / sweepTime;
            int fadeInSamples = (int)(fadeInTime * samplingFrequency);
            int fadeOutSamples = (int)(fadeOutTime * samplingFrequency);

            waveIO = new WaveIO(samplingFrequency, WaveIO.SweepTypes.Linear, sweepTime, startFrequency, -1, stopFrequency);
            waveIO.SaveWaveHeader(writer, noSamples, 1);

            for (int i = 0; i < noSamples; i++)
            {
                double t = i * deltaT;
                double data = maxLevel * Math.Sin(Math.PI * sweepRate * Math.Pow(t + startFrequency / sweepRate, 2));
                if (i < fadeInSamples)
                    data *= 0.5 * (1 - Math.Cos(Math.PI / fadeInSamples * i));
                if (i >= noSamples - fadeOutSamples)
                    data *= 0.5 * (1 - Math.Cos(Math.PI / fadeOutSamples * (i - noSamples)));
                writer.Write((short)Math.Round(data));
            }
        }

        /// <summary>
        /// Generate exponential sweep
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="maxLevel"></param>
        private void GenerateExponentialSweep(BinaryWriter writer, int maxLevel)
        {
            sweepTime = Math.Log(stopFrequency / startFrequency) / beta;
            double deltaT = 1.0 / samplingFrequency;
            int noSamples = (int)Math.Round(sweepTime * samplingFrequency);
            int fadeInSamples = (int)Math.Round(fadeInTime * samplingFrequency);
            int fadeOutSamples = (int)Math.Round(fadeOutTime * samplingFrequency);

            waveIO = new WaveIO(samplingFrequency, WaveIO.SweepTypes.Exponential, sweepTime, startFrequency, beta, -1);
            waveIO.SaveWaveHeader(writer, noSamples, 1);

            for (int i = 0; i < noSamples; i++)
            {
                double t = i * deltaT;
                double data = maxLevel * Math.Sin(2 * Math.PI * startFrequency * 1 / beta * (Math.Exp(beta * t) - 1));
                if (i < fadeInSamples)
                    data *= 0.5 * (1 - Math.Cos(Math.PI / fadeInSamples * i));
                if (i >= noSamples - fadeOutSamples)
                    data *= 0.5 * (1 - Math.Cos(Math.PI / fadeOutSamples * (i - noSamples)));
                writer.Write((short)Math.Round(data));
            }
        }

        /// <summary>
        /// Event handler for sampling frequency
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox1.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(samplingFrequencyItem, s);
                samplingFrequency = int.Parse(s);
                textBox5_TextChanged(textBox5, EventArgs.Empty);    // Update beta
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        /// <summary>
        /// Event handler for sweep time
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox2.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(sweepTimeItem, s);
                sweepTime = double.Parse(s);
                if (donotUpdate)
                    donotUpdate = false;
                else
                    UpdateSweepStop();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        /// <summary>
        /// Event handler for sweep start frequency
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox3.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(startFrequencyItem, s);
                startFrequency = double.Parse(s);
                UpdateSweepTime();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        /// <summary>
        /// Event handler for sweep stop frequency
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox4.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(stopFrequencyItem, s);
                stopFrequency = double.Parse(s);
                if (donotUpdate)
                    donotUpdate = false;
                else
                    UpdateSweepTime();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        /// <summary>
        /// Event handler for beta
        /// The text box and registry contains: beta / fs * 65536
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox5.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(betaItem, s);
                beta = double.Parse(s);
                UpdateSweepTime();
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox6.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(fadeInTimeItem, s);
                fadeInTime = double.Parse(s);
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string s = textBox7.Text;
                if (s == "")
                    return;
                RegistryEdit.WriteRegistryKey(fadeOutTimeItem, s);
                fadeOutTime = double.Parse(s);
            }
            catch
            {
                MessageBox.Show("Incorrect number format");
            }
        }

        private void UpdateSweepTime()
        {
            if (radioButton2.Checked)
            {
                donotUpdate = true;
                textBox2.Text = "";
                textBox2.Text = (Math.Log(stopFrequency / startFrequency) / beta).ToString("0.00");
            }
        }

        private void UpdateSweepStop()
        {
            if (radioButton2.Checked)
            {
                donotUpdate = true;
                textBox4.Text = "";
                textBox4.Text = (startFrequency * Math.Exp(beta * sweepTime)).ToString("#");
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                radioButton2.Checked = false;
                sweepType = WaveIO.SweepTypes.Linear.ToString();
                textBox5.Text = "";
                RegistryEdit.WriteRegistryKey(sweepTypeItem, WaveIO.SweepTypes.Linear.ToString());
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                radioButton1.Checked = false;
                sweepType = WaveIO.SweepTypes.Exponential.ToString();
                textBox5.Text = beta.ToString();
                UpdateSweepTime();
                RegistryEdit.WriteRegistryKey(sweepTypeItem, WaveIO.SweepTypes.Exponential.ToString());
            }
        }

    }
}