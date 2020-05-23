using JH.Applications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RTmin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FileStream streamIn = new FileStream(@"C:\Users\Jens Hee\Desktop\new folder\Beethoven 1Log.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(streamIn);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            streamIn.Seek(waveIO.DataStart, SeekOrigin.Begin);

            int N = 200;
            int delayStart = 0;
            short[] delayLine = new short[N];
            int[] delayLine1 = new int[N];
            short y = 0;
            short y1;
            int yy1;
            double sumxy = 0;
            double sumy = 0;
            double sumyy = 0;
            double sumx = N * (N + 1) / 2;
            double sumxx = N * (N + 1) * (2 * N + 1) / 6;
            double beta = 0;
            double xi=0;
            int i = 0;
            double[] data = new double[waveIO.DataSize / 2 - N];

            for (i = 0; i < N; i++)
            {
                y = reader.ReadInt16();
                delayLine[i] = y;
                delayLine1[i] = y * y;
                sumxy += y * (i + 1);
                sumy += y;
                sumyy += y * y;
                Console.WriteLine(y);
            }
            
            while (i < waveIO.DataSize / 2)
            {
                y1 = reader.ReadInt16();
                yy1 = y1 * y1;
                sumxy += N * y1 - sumy;
                sumy += y1 - delayLine[delayStart];
                sumyy += yy1 - delayLine1[delayStart];
                delayLine[delayStart] = y1;
                delayLine1[delayStart] = yy1;
                beta = -(sumxy * N - sumy * sumx) / (sumxx * N - sumx * sumx);
                xi = 1000 * (1 - (Math.Pow((N * sumxy - sumx * sumy), 2) / ((N * sumxx - sumx * sumx) * (N * sumyy - sumy * sumy)))); 
                beta = beta > 0 && xi < 10000000 ? beta : 0;
                data[i - N] = beta;  // ganges med 1/500 * 1/5ms = 200 / 500
                delayStart++;
                delayStart = delayStart == N ? 0 : delayStart;
                i++;
            }
            Console.WriteLine(beta+xi);

            double range = 60;
            double width = 5;
            double[] statistics = new double[(int)(range / width)];
            int count = 0;
            for (i = 0; i < data.Length; i++)
            {
                double y2 = data[i] >= range ? range - 1: data[i];
                if (y2 > 0)
                {
                    statistics[(int)(y2 / width)]++;
                    count++;
                }
            }

            waveIO.SaveRealData(@"C:\rt.wav", data, 100);
            Close();


        }
    }
}
