using System;
using System.Windows.Forms;
using System.IO;

namespace JH.Applications
{
    public partial class CPBFilterBankForm : Form
    {
        bool outputFolderSelected = false;
        string selectedOutputFolder;

        public CPBFilterBankForm()
        {
            InitializeComponent();
            openFileDialog = new OpenFileDialog();
            folderBrowserDialog = new FolderBrowserDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                selectedOutputFolder = folderBrowserDialog.SelectedPath;
                outputFolderSelected = true;
            }
            else
                outputFolderSelected = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!outputFolderSelected)
            {
                MessageBox.Show("No output folder selected");
                return;
            }

            const string musicItem = "Musik";

            openFileDialog.InitialDirectory = RegistryEdit.ReadRegistryEntry(musicItem);
            openFileDialog.FileName = "";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string musicPath = openFileDialog.FileName;
                RegistryEdit.WriteRegistryKey(musicItem, musicPath);
                FileFiltering(musicPath, selectedOutputFolder);
                MessageBox.Show("Filtering OK");
            }
            else
                MessageBox.Show("No music selected");
        }

        private void FileFiltering(string musicPath, string selectedFolder)
        {
            FileStream streamIn;
            BinaryReader reader;
            WaveIO waveIOin;
            WaveIO waveIOout;
            CPBFilterBank filterBank;
            FileStream[] streams;
            BinaryWriter[] writers;

            double[] input = new double[1000];

            streamIn = new FileStream(musicPath, FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(streamIn);
            
            waveIOin = new WaveIO();
            waveIOout = new WaveIO();
            waveIOin.ReadWaveFileInfo(reader);
            waveIOout.SamplingFrequency = waveIOin.SamplingFrequency;

            filterBank = new CPBFilterBank(OctaveFilterType.Octave, 125, 4000, waveIOin.SamplingFrequency);
            filterBank.Init();
            filterBank.Input = input;

            streams = new FileStream[filterBank.filters.Length];
            writers = new BinaryWriter[filterBank.filters.Length];

            for (int i = 0; i < filterBank.filters.Length; i++)
            {
                streams[i] = new FileStream(selectedFolder + @"\" + Path.GetFileNameWithoutExtension(musicPath) + " " + filterBank.CenterFrequency(i).ToString() + ".wav", FileMode.Create, FileAccess.Write);
                writers[i] = new BinaryWriter(streams[i]);
                waveIOout.SaveWaveHeader(writers[i], 0, 32, 1);
            }

            int blockAlign = waveIOin.BlockAlign;
            int maxPosition = (int)(waveIOin.DataStart + waveIOin.DataSize - input.Length * blockAlign);

            streamIn.Seek(waveIOin.DataStart, SeekOrigin.Begin);

            int count = 0;

            while (streamIn.Position < maxPosition)
            {
                waveIOin.ReadSamples(reader, input);

                filterBank.Compute();

                for (int i = 0; i < filterBank.filters.Length; i++)
                {
                    for (int j = 0; j < input.Length; j++)
                        writers[i].Write((int)filterBank.filters[i].Output[j]);
                }

                count += input.Length;
            }

            for (int i = 0; i < filterBank.filters.Length; i++)
            {
                streams[i].Seek(0, SeekOrigin.Begin);
                waveIOin.SaveWaveHeader(writers[i], count, 32, 1);
                streams[i].Close();
            }
        }
    }
}
