using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml.Linq;
using System.Xml;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Globalization;

namespace RemezGUI
{
    public unsafe partial class Form1 : Form
    {
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
        float[] frequencies;
        float[] spectrum;

        public Form1()
        {
            InitializeComponent();
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            label10.Text = "Calculating";
            Thread thread = new Thread(new ThreadStart(Remez));
            thread.Start();
        }
        void Remez()
        {
            double hz = double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            int nfilt = int.Parse(textBox2.Text);
            int jtype = int.Parse(textBox3.Text);
            int nbands = int.Parse(textBox4.Text);
            int lgrid = int.Parse(textBox5.Text);
            string file_coef = textBox9.Text;
            string file_fft = textBox10.Text;
            string file_output = textBox11.Text;

            double[] edge = new double[2 * nbands + 1];
            double[] fx = new double[nbands + 1];
            double[] wtx = new double[nbands + 1];

            string[] split = textBox6.Text.Split(new char[] { ',', ';' });
            for (int i = 0; i < nbands; i++)
            {
                edge[2 * i + 1] = double.Parse(split[2 * i], CultureInfo.InvariantCulture) / hz;
                edge[2 * i + 1 + 1] = double.Parse(split[2 * i + 1], CultureInfo.InvariantCulture) / hz;
            }
            split = textBox7.Text.Split(new char[] { ';' });
            for (int i = 0; i < nbands; i++)
            {
                fx[i + 1] = double.Parse(split[i], CultureInfo.InvariantCulture);
            }
            split = textBox8.Text.Split(new char[] { ';' });
            for (int i = 0; i < nbands; i++)
            {
                wtx[i + 1] = double.Parse(split[i], CultureInfo.InvariantCulture);
            }

            fixed (double* pedge = edge)
            {
                fixed (double* pfx = fx)
                {
                    fixed (double* pwtx = wtx)
                    {
                        IntPtr deviat;
                        int result = RemezMain(hz, nfilt, jtype, nbands, lgrid, pedge, pfx, pwtx, file_coef, file_fft, file_output, out deviat);
                        string resultString = "Error";
                        switch (result)
                        {
                            case 0:
                                resultString = "Ok";
                                break;
                            case 1:
                                resultString = "Too many sample points or too dense grid";
                                break;
                        }
                        label10.Invoke(new Action(() => { label10.Text = resultString; }));

                        double[] deviations = new double[nbands + 1];
                        Marshal.Copy(deviat, deviations, 0, nbands + 1);

                        string s = "";
                        for (int i = 1; i < nbands + 1; i++)
                            s += (20 * Math.Log10(deviations[i])).ToString("#.#") + "  ";
                        label11.Invoke(new Action(() => { label11.Text = s; }));

                        ShowFft(file_fft);
                    }
                }
            }
        }

        [DllImport("Remez.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int RemezMain(double hz, int nfilt, int jtype, int nbands, int lgrid, double* pedge, double* pfx, double* pwtx, string file_coef, string file_fft, string file_output, out IntPtr deviat);

        private void button2_Click(object sender, EventArgs e)
        {
            saveFileDialog.InitialDirectory = @"C:\My Projects\RemezGUI\RemezGUI\bin\Release";
            saveFileDialog.FileName = "RemezSetup.txt";
            DialogResult result = saveFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                XDocument document = new XDocument(
                    new XElement("RemezSetup",
                    new XElement("SamplingFrequency", textBox1.Text),
                    new XElement("FilterSize", textBox2.Text),
                    new XElement("FilterType", textBox3.Text),
                    new XElement("NumberOfBands", textBox4.Text),
                    new XElement("GridSize", textBox5.Text),
                    new XElement("Frequencies", textBox6.Text),
                    new XElement("Levels", textBox7.Text),
                    new XElement("Weights", textBox8.Text),
                    new XElement("CoefficientsFile", textBox9.Text),
                    new XElement("FftFile", textBox10.Text),
                    new XElement("OutputFile", textBox11.Text)));

                document.Save(saveFileDialog.FileName);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<string> values = new List<string>();
            openFileDialog.InitialDirectory = @"C:\My Projects\RemezGUI\RemezGUI\bin\Release";
            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                XmlDocument document = new XmlDocument();
                document.Load(openFileDialog.FileName);
                XmlNodeList list = document.FirstChild.NextSibling.ChildNodes;
                foreach (XmlNode node in list)
                {
                    if (node.NodeType == XmlNodeType.Element)
                        values.Add( node.FirstChild.Value);
                }
                
                textBox1.Text = values[0];
                textBox2.Text = values[1];
                textBox3.Text = values[2];
                textBox4.Text = values[3];
                textBox5.Text = values[4];
                textBox6.Text = values[5];
                textBox7.Text = values[6];
                textBox8.Text = values[7];
                textBox9.Text = values[8];
                textBox10.Text = values[9];
                textBox11.Text = values[10];

            }
        }

        void ShowFft(string file_fft)
        {
            StreamReader stream = new StreamReader(file_fft);

            List<string> list = new List<string>();
            while (!stream.EndOfStream)
            {
                list.Add(stream.ReadLine());
            }

            stream.Close();

            frequencies = new float[list.Count];
            spectrum = new float[list.Count];

            for (int i = 0; i < list.Count; i++)
            {
                string[] split = list[i].Split(new char[]{','});
                frequencies[i] = float.Parse(split[0], CultureInfo.InvariantCulture);
                spectrum[i] = float.Parse(split[1], CultureInfo.InvariantCulture);
            }

            pictureBox1.Invalidate();

        }

        void OnPaint(object sender, PaintEventArgs e)
        {
            if (frequencies == null)
                return;

            Graphics graphics = e.Graphics;

            RectangleF rect = graphics.VisibleClipBounds;
            float range = 110;
            float buttom = -100;
            float height = rect.Height;
            float width = rect.Width;
            float xScale = width / (frequencies[frequencies.Length - 1] - frequencies[0]);
            float yScale = height / range;
            float yTop = (buttom + range) * yScale;
            float lineWidth1 = (int)xScale - 1;
            float lineWidth2 = (int)xScale - 2;
            float x;
            float y;
            float xLast = 0;
            float yLast = height;

            for (int i = 0; i < frequencies.Length; i++)
            {
                x = frequencies[i] * xScale;

                y = (int)(yTop - spectrum[i] * yScale);
                graphics.DrawLine(new Pen(Color.Black), xLast, yLast, x, y);
                xLast = x;
                yLast = y;
            }

            graphics.DrawRectangle(new Pen(Color.Black), rect.Left, rect.Top + 1, rect.Width - 1, rect.Height - 2);


        }

    }
}
