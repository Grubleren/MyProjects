using System;
using System.Windows.Forms;

using Random = User.Random_Generator;

namespace User.Variance
{
    public partial class Form1 : Form
    {
        int numberOfSamples;
        double factor1;
        double factor2;
        double[] samples;
        User.Random_Generator.Random random;
        double varianceSum;
        int count;

        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 200;
            timer1.Enabled = false;
            random = new Random.Random();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                numberOfSamples = int.Parse(textBox1.Text);
                factor2 = 1.0 / (numberOfSamples - 1);
                factor1 = 1.0 / numberOfSamples;
            }
            catch
            {
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            samples = new double[numberOfSamples];
            varianceSum = 0;
            count = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < numberOfSamples; i++)
                samples[i] = random.RandomDouble();

            varianceSum += CalculateSum(samples);
            count++;

            label1.Text = (varianceSum / count * factor1).ToString();
            label2.Text = (varianceSum / count * factor2).ToString();

        }

        private double CalculateSum(double[] samples)
        {
            double sum = 0;
            double sum2 = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                sum += samples[i];
                sum2 += samples[i] * samples[i];
            }

            return sum2 - sum * sum / samples.Length;
        }
    }
}
