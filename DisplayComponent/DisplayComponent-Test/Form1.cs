using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{

    public partial class Form1 : Form
    {
        DisplayComponent display;
        double[,] graphData;

        public Form1()
        {
            InitializeComponent();

            Location = new Point(100, 100);
            Size = new Size(700, 600);

            BackColor = Color.White;
            display = new DisplayComponent();
            Controls.Add(display);

            graphData = new double[27, 2];
            Random random = new Random();
            for (int i = 0; i < graphData.GetLength(0); i++)
            {
                graphData[i, 0] = i + 14;
                graphData[i, 1] = i * i / 10.0;
            }

            display.axisType = DisplayComponent.AxisType.Cpb3;
            double min_x = graphData[0, 0];
            double max_x = graphData[graphData.GetLength(0) - 1, 0];
            double min_y = graphData[0, 1];
            double max_y = graphData[graphData.GetLength(0) - 1, 1];
            double min_tic_x;
            double tic_intv_x;
            double tic_ratio_x;
            int nDecades_x;
            double min_tic_y;
            double tic_intv_y;
            double tic_ratio_y;
            int nDecades_y;

            display.min_x = min_x;
            display.max_x = max_x;
            display.min_y = min_y;
            display.max_y = max_y;

            display.FindDisplayRange(display.axisType, min_x, max_x, out min_tic_x, out tic_intv_x, out tic_ratio_x, out nDecades_x);
            display.FindDisplayRange(DisplayComponent.AxisType.Lin, min_y, max_y, out min_tic_y, out tic_intv_y, out tic_ratio_y, out nDecades_y);

            display.min_tic_x = min_tic_x;
            display.tic_intv_x = tic_intv_x;
            display.min_tic_y = min_tic_y;
            display.tic_intv_y = tic_intv_y;
            display.cursorColor = Color.Transparent;
            display.frame = 100;
            display.graphData = graphData;
            display.Location = new Point(10, 10);
            display.Size = new Size(663, 544);

        }

         void Form1_Load(object sender, EventArgs e)
        {
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

         void Go()
        {
            //while (true)
            //{
            //    for (int i = 0; i < graphData.GetLength(0); i++)
            //        graphData[i, 1] += 1;
            //    display.graphGraphics.Clear(Color.White);
            //    display.DrawGraph();
            //    Thread.Sleep(20);
            //}
        }
    }

}

