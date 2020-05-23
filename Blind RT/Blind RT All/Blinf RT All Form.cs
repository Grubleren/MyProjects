using System;
using System.Windows.Forms;
using System.IO;

namespace JH.Applications
{
    public partial class BlindRTAllForm : Form
    {
        BlindRTForm form1 = new BlindRTForm();

        public BlindRTAllForm()
        {
            InitializeComponent();
            folderBrowserDialog = new FolderBrowserDialog();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string selectedFolder = folderBrowserDialog.SelectedPath;
                string[] files = Directory.GetFiles(selectedFolder);
                foreach (string file in files)
                {
                    if (!file.Contains("Log.wav") && !file.Contains("Hist.txt") && !file.Contains("RT.txt") && !file.Contains("spectrum.txt"))
                        form1.Calculate(form1.GenerateLog(file));
                }
                MessageBox.Show("RT calculated");
            }
            else
                MessageBox.Show("No folder selected");
        }
    }
}
