using System;
using System.Windows.Forms;
using System.IO;
using System.Collections;

namespace JH.Applications

{
    public partial class RTSpectrumForm : Form
    {
        public RTSpectrumForm()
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
                RTList lines = new RTList();
                string[] split;
                foreach (string file in files)
                {
                    if (file.Contains("RT.txt"))
                    {
                        StreamReader reader = new StreamReader(file);
                        split = file.Split(new char[] { ' ' });
                        double[] data = new double[2];
                        data[0] = double.Parse(split[split.Length - 1].Replace("RT.txt", ""));
                        string line = "";
                        while (!reader.EndOfStream)
                        {
                            line = reader.ReadLine();
                        }
                        data[1] = 0;
                        if (line.Contains("Average RT:"))
                        {
                            line = line.Replace("Average RT:", "");
                            data[1] = double.Parse(line);
                        }
                        lines.Add(data);
                        reader.Close();
                    }
                }
                lines.Sort(lines);
                split = selectedFolder.Split(new char[] { '\\' }); 
                StreamWriter writer = new StreamWriter(selectedFolder + @"\" + split[split.Length-2] + " RT spectrum.txt");
                foreach (object line in lines)
                    writer.WriteLine("{0,5:#####} {1,5:0.#}", ((double[])line)[0], ((double[])line)[1]);
                writer.Close();
                MessageBox.Show("RT calculated");
            }
            else
                MessageBox.Show("No folder selected");
        }

        private class RTList : ArrayList, IComparer
        {
            public int Compare(object a, object b)
            {
                return ((double[])a)[0].CompareTo(((double[])b)[0]);
            }
        }
    }
}
