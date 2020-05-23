using System;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        const string wavItem = "wav";
        string wavPath;
        FileStream wavStream;
        BinaryReader wavReader;
        WaveIO waveIO;
        bool success;

        public Form1()
        {
            openFileDialog = new OpenFileDialog();
            waveIO = new WaveIO();
            InitializeComponent();
            ClearGUI();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(wavItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                wavPath = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(wavItem, wavPath);
                wavStream = new FileStream(wavPath, FileMode.Open, FileAccess.Read);
                wavReader = new BinaryReader(wavStream);
                success = waveIO.ReadWaveFileInfo(wavReader);

                UpdateGUI();

                wavStream.Close();
            }
        }

        private void ClearGUI()
        {
            label1.Text = "";
            label2a.Text = "";
            label3a.Text = "";
            label4a.Text = "";
            label5a.Text = "";
            label6a.Text = "";
            label7a.Text = "";
            label8a.Text = "";
            label9a.Text = "";
            label10a.Text = "";
            label11a.Text = "";
            label12a.Text = "";
            label13a.Text = "";
            label14a.Text = "";
            label15a.Text = "";
            label16a.Text = "";
            label17a.Text = "";
            label18a.Text = "";
            label19a.Text = "";
            label20a.Text = "";
            label21a.Text = "";
            label22a.Text = "";
            label23a.Text = "";
            label24a.Text = "";
            label25a.Text = "";
            label26a.Text = "";
            label27a.Text = "";
            label28a.Text = "";
            label29a.Text = "";
            label30a.Text = "";
            label31a.Text = "";
            label32a.Text = "";
        }

        private void UpdateGUI()
        {
            label1.Text = success ? "OK" : "Corrupted";
            label2a.Text = string.Format("0x{0:X8}", waveIO.Length);
            string s = "";
            for (int i = 0; i < waveIO.Chuncks.Count; i++)
            {
                s += ((WaveIO.ChunckInfo)waveIO.Chuncks[i]).name + ", ";
            }
            label3a.Text = s;
            label4a.Text = string.Format("0x{0:X8}", waveIO.DataSize);
            label5a.Text = string.Format("0x{0:X8}", waveIO.DataStart);
            label24a.Text = waveIO.Format.ToString();
            label25a.Text = waveIO.NumberOfChannels.ToString();
            label26a.Text = waveIO.SamplingFrequency.ToString();
            label27a.Text = waveIO.BytesPerSecond.ToString();
            label28a.Text = waveIO.BlockAlign.ToString();
            label29a.Text = waveIO.BitsPerSample.ToString();
            label30a.Text = string.Format("{0:0.00000}",((double)waveIO.DataSize / waveIO.SamplingFrequency / waveIO.BlockAlign));
            label6a.Text = waveIO.FileFormatVersion;
            label7a.Text = waveIO.CreationDateTime;
            label8a.Text = waveIO.TransducerName;
            label9a.Text = waveIO.TransducerSensitivity;
            label10a.Text = waveIO.ConditioningAmplifierGain;
            label11a.Text = waveIO.DatRecorderGain;
            label12a.Text = waveIO.CalibrationFactor;
            label13a.Text = waveIO.NormalizationFactor;
            label14a.Text = waveIO.FullScaleLevel;
            label15a.Text = waveIO.Mode;
            label16a.Text = waveIO.RecordingEquipment;
            label17a.Text = waveIO.Unit.Substring(waveIO.Unit.IndexOf("=") + 1);
            CultureInfo cultureInfo = new CultureInfo("en-US");
            label18a.Text = string.Format(cultureInfo.NumberFormat, "{0:E6}", waveIO.ScalingFactor);
            label19a.Text = waveIO.SweepType.ToString();
            label20a.Text = string.Format(cultureInfo.NumberFormat, "{0:0.000}", waveIO.SweepTime);
            label21a.Text = string.Format(cultureInfo.NumberFormat, "{0:0.000}", waveIO.SweepStart);
            label22a.Text = string.Format(cultureInfo.NumberFormat, "{0:0.000}", waveIO.SweepStop);
            label23a.Text = string.Format(cultureInfo.NumberFormat, "{0:0.000}", waveIO.Beta);
            label31a.Text = waveIO.NoChannels.Substring(waveIO.NoChannels.IndexOf("=") + 1);
            label32a.Text = waveIO.ChannelName.Substring(waveIO.ChannelName.IndexOf("=") + 1);
        }
    }
}