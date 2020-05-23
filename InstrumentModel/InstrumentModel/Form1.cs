using System;
using System.Collections;
using System.Drawing;
using System.Reactive.Subjects;
using System.Threading;
using System.Windows.Forms;

namespace InstrumentModel
{
    public partial class Form1 : Form
    {
        int[] Fs = new int[] { 20, 500, 2000 };
        int fs = 20;

        IMyObservable analyzer;
        GraphHandler graph;
        CounterHandler value;
        Random random;
        bool running;

        public Form1()
        {
            InitializeComponent();
            random = new Random();
            analyzer = new Analyzer(label1);

            graph = new GraphHandler(analyzer.CreateIterator(Analyzer.SubscriptionType.T200), pictureBox1);
            value = new CounterHandler(analyzer.CreateIterator(Analyzer.SubscriptionType.T1000), label2);
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(((GraphHandler)graph).Paint);
            Text = "FFT analyzer";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (running)
                return;
            running = true;
            ((Analyzer)analyzer).ClearOutput();
            Thread thread = new Thread(new ThreadStart(Start));
            thread.Start();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            fs = Fs[comboBox1.SelectedIndex];
        }

        private void Start()
        {
            IDisposable cancel_Graph = analyzer.Subscribe(graph);
            IDisposable cancel_Value = analyzer.Subscribe(value);

            int[] spectrum = new int[400];

            for (int i = 0; i < 500; i++)
            {
                for (int j = 0; j < spectrum.Length; j++)
                    spectrum[j] = (int)(100 * random.NextDouble());

                analyzer.OnNext(spectrum);
                Thread.Sleep(fs);
            }
            analyzer.OnCompleted();
            running = false;
        }

        public class Output
        {
            public double[] autoSpectrum;
            public int count;
            public Output()
            {
                autoSpectrum = new double[400];
            }
        }
        public interface IMyObservable : IObservable<Output>, IObserver<int[]>
        {
            IDataBaseIterator CreateIterator(Analyzer.SubscriptionType type);
        }

        public class Analyzer : IMyObservable
        {
            Output output = new Output();
            ArrayList subscribers = new ArrayList();
            Label label;

            public enum SubscriptionType
            {
                T200,
                T1000,
            }
            private class Cancel : IDisposable
            {
                MyObserver observer;
                Analyzer analyzer;
                bool disposed;
                public Cancel(MyObserver observer, Analyzer analyzer)
                {
                    this.observer = observer;
                    this.analyzer = analyzer;
                }

                public void Dispose()
                {
                    if (!disposed)
                    {
                        analyzer.Unsubscribe(observer);
                        disposed = true;
                    }
                }
            }
            public Analyzer(Label label)
            {
                this.label = label;
                ClearOutput();
            }
            public void ClearOutput()
            {
                for (int i = 0; i < output.autoSpectrum.Length; i++)
                    output.autoSpectrum[i] = 0;
                output.count = 0;
            }
            public IDataBaseIterator CreateIterator(SubscriptionType type)
            {
                switch (type)
                {
                    case SubscriptionType.T200:
                        return new Timer200(output);

                    case SubscriptionType.T1000:
                        return new Timer1000(output);
                }
                return null;
            }
            public IDisposable Subscribe(IObserver<Output> observer)
            {
                subscribers.Add(observer);
                return new Cancel((MyObserver)observer, this);
            }
            public void Unsubscribe(MyObserver observer)
            {
                subscribers.Remove(observer);
            }
            public void OnNext(int[] spectrum)
            {
                double beta = 1.0 / (1 + output.count);
                double alpha = 1 - beta;
                for (int i = 0; i < spectrum.Length; i++)
                {
                    int value = spectrum[i];
                    output.autoSpectrum[i] = alpha * output.autoSpectrum[i] + beta * value * value;
                }
                output.count++;
                label.Invoke(new Action(() => label.Text = output.count.ToString()));

                foreach (IObserver<Output> subscriber in subscribers)
                {
                    IDataBaseIterator iterator = ((MyObserver)subscriber).GetIterator();
                    if (iterator.IsDone())
                        subscriber.OnNext(iterator.Next());
                }
            }
            public void OnCompleted()
            {
                foreach (IObserver<Output> subscriber in subscribers)
                {
                    IDataBaseIterator iterator = ((MyObserver)subscriber).GetIterator();
                    subscriber.OnNext(iterator.Next());
                }
            }
            public void OnError(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public abstract class MyObserver
        {
            protected IDataBaseIterator iterator;
            protected Control control;
            public IDataBaseIterator GetIterator()
            {
                return iterator;
            }
            public MyObserver(IDataBaseIterator iterator, Control control)
            {
                this.iterator = iterator;
                this.control = control;
            }
        }
        public class GraphHandler : MyObserver, IObserver<Output>
        {
            PointF[] points;
            public GraphHandler(IDataBaseIterator iterator, Control control)
                : base(iterator, control)
            {
            }
            public void OnNext(Output data)
            {
                points = new PointF[data.autoSpectrum.Length];
                for (int i = 0; i < data.autoSpectrum.Length; i++)
                {
                    points[i].X = i;
                    points[i].Y = (float)(control.Height - data.autoSpectrum[i] / 100 - 50);
                }
                control.Invalidate();
            }
            public void OnCompleted()
            {
                Console.WriteLine("Done: {0}", iterator.Type());
            }
            public void OnError(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            public void Paint(object sender, PaintEventArgs args)
            {
                Graphics graphics = args.Graphics;
                Rectangle rect = ((PictureBox)sender).ClientRectangle;

                if (points != null)
                    graphics.DrawLines(new Pen(Color.Black), points);
                graphics.DrawRectangle(new Pen(Color.Black), rect.Left, rect.Top, rect.Right - 1, rect.Bottom - 1);

            }
        }

        public class CounterHandler : MyObserver, IObserver<Output>
        {
            public CounterHandler(IDataBaseIterator iterator, Control control)
                : base(iterator, control)
            {
            }
            public void OnNext(Output data)
            {
                control.Invoke(new Action(() => control.Text = data.count.ToString()));
            }
            public void OnCompleted()
            {
                Console.WriteLine("Done: {0}", iterator.Type());
            }
            public void OnError(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public abstract class IDataBaseIterator
        {
            public Output data;
            public bool done;
            public System.Threading.Timer timer;
            public abstract string Type();

            public void timer_Tick(object sender)
            {
                lock (this)
                {
                    done = true;
                }
            }
            public Output Next()
            {
                lock (this)
                {
                    done = false;
                    return data;
                }
            }
            public bool IsDone()
            {
                lock (this)
                {
                    return done;
                }
            }
        }

        public class Timer200 : IDataBaseIterator
        {
            public Timer200(Output data)
            {
                this.data = data;
                timer = new System.Threading.Timer(timer_Tick, null, 0, 200);
            }
            public override string Type()
            {
                return "200 ms";
            }
        }
        public class Timer1000 : IDataBaseIterator
        {
            public Timer1000(Output data)
            {
                this.data = data;
                timer = new System.Threading.Timer(timer_Tick, null, 0, 1000);
            }
            public override string Type()
            {
                return "1000 ms";
            }
        }
    }
}

