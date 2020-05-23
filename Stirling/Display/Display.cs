using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace JH.Applications
{
    public class Display : IFunctionBlock
    {
        public DisplaySetup setup;

        private FunctionBlockData input;
        private FunctionBlockData output;
        private PictureBox pictureBox;
        private Label label;
        private System.Threading.Timer timer1;
        private System.Threading.Timer timer2;

        private double[] data;
        private double bb;
        private bool bipolar;
        private bool fftLike;
        private DataType displayType;
        private int bottom;
        private int range;

        public Display(DataType dataType)
        {
            output = new FunctionBlockData(DataType.None);
        }

        public void OnPaint(object sender, PaintEventArgs e)
        {
            if (data == null)
                return;

            Graphics graphics = e.Graphics;
            Rectangle rect = ((PictureBox)sender).ClientRectangle;

            int height = rect.Height;
            int width = rect.Width;
            double xScale = (double)width / data.Length;
            double yScale = (double)height / range;
            double yTop = (bottom + range) * yScale;
            int baseline = bipolar ? height / 2 : height;

            lock (this)
            {
                for (int i = 0; i < data.Length; i++)
                {
                    double value = data[i];
                    float x = (float)((i * xScale) + 1);
                    float y = (float)(yTop - value * yScale);
                    float x1, y1;
                    if (fftLike)
                    {
                        x1 = x;
                        y1 = baseline;
                    }
                    else
                    {
                        x1 = (float)(x+xScale);
                        y1 = y;
                    }


                    if (y > -100000 && y < 100000)
                        graphics.DrawLine(new Pen(Color.Black), x, y, x1, y1);
                }
            }

            graphics.DrawRectangle(new Pen(Color.Black), rect.Left, rect.Top, rect.Right - 1, rect.Bottom - 1);
        }

        public void GoSpectrum(object state)
        {
            pictureBox.Invoke(new Action(() => { pictureBox.Invalidate(); }));
        }

        public void GoBB(object state)
        {
            label.Invoke(new Action(() => { label.Text = bb.ToString("#.00"); }));
        }

        public void Compute()
        {
            lock (this)
            {
                output.newData = false;
                if (input.newData)
                {
                    FunctionBlockData fbd = (FunctionBlockData)((MeasurementData)input).data[displayType];
                    FunctionBlockData fbdbb = (FunctionBlockData)((MeasurementData)input).data[DataType.BB];
                    switch (displayType)
                    {
                        case DataType.Fft:
                            data = new double[((FftData)fbd).autoSpectrum.Length];
                            for (int i = 0; i < data.Length; i++)
                                data[i] = 10*Math.Log10(((FftData)fbd).autoSpectrum[i]);
                            bb = ((FftData)fbd).count;
                            bipolar = false;
                            fftLike = true;
                            bottom = -60;
                            range = 80;
                            break;
                        case DataType.BB:
                            break;
                        case DataType.DetectorBank1:
                        case DataType.DetectorBank3:
                            data = new double[((DetectorBankData)fbd).leqTotal.Length];
                            for (int i = 0; i < data.Length; i++)
                                data[i] = 10 * Math.Log10(((DetectorBankData)fbd).leqTotal[i])+40;
                            bb = 10 * Math.Log10(((DetectorData)fbdbb).rms[0]);
                            bipolar = false;
                            fftLike = false;
                            bottom = 30;
                            range = 60;
                            break;
                        case DataType.SoundCard:
                        case DataType.Afilter:
                        case DataType.FftAdaptor:
                        case DataType.Upsampling:
                            data = new double[((BufferData)fbd).buffer.Length];
                            for (int i = 0; i < data.Length; i++)
                                data[i] = ((BufferData)fbd).buffer[i];
                            bb = 10 * Math.Log10( ((DetectorData)fbdbb).rms[0]);
                            bipolar = true;
                            fftLike = true;
                            bottom = -10000;
                            range = 20000;
                            break;
                        case DataType.Cpb3:
                            data = new double[((MultiBufferData)fbd).buffer[16].Length];
                            for (int i = 0; i < data.Length; i++)
                                data[i] = ((MultiBufferData)fbd).buffer[16][i];
                            bb = 10 * Math.Log10(((DetectorData)fbdbb).rms[0]);
                            bipolar = true;
                            fftLike = true;
                            bottom = -2000;
                            range = 4000;
                            break;
                        case DataType.Cpb1:
                            data = new double[((MultiBufferData)fbd).buffer[5].Length];
                            for (int i = 0; i < data.Length; i++)
                                data[i] = ((MultiBufferData)fbd).buffer[5][i];
                            bb = 10 * Math.Log10(((DetectorData)fbdbb).rms[0]);
                            bipolar = true;
                            fftLike = true;
                            bottom = -2000;
                            range = 4000;
                            break;
                    }
                }
            }
        }

        public void Reset()
        {
            if (timer1 == null)
                timer1 = new System.Threading.Timer(GoSpectrum, null, 0, 200);
            if (timer2 == null)
                timer2 = new System.Threading.Timer(GoBB, null, 0, 200);
        }

        public void UpdateSettings()
        {
            pictureBox = setup.pictureBox;
            pictureBox.Paint += new PaintEventHandler(OnPaint);
            label = setup.label;
        }

        public object GetSetup()
        {
            return setup;
        }

        public void SetDisplayType(DataType displayType)
        {
            this.displayType = displayType;
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input = measureData;
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }

    }

    public class DisplaySetup
    {
        public PictureBox pictureBox;
        public Label label;
    }
}

