using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InstrumentObserver
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            IMySubject comboBox1 = new MovieRental(MovieRental.SubscriptionType.All);
            IMySubject comboBox2 = new MovieRental(MovieRental.SubscriptionType.Suspense);
            IMySubject application = new MovieRental(MovieRental.SubscriptionType.All);

            IDisposable cancelJens = application.Subscribe(comboBox1);
            IDisposable cancelJenss = application.Subscribe(comboBox2);

            application.OnAll();
            cancelJens.Dispose();
            cancelJenss.Dispose();
            IDisposable cancelSusanne = comboBox1.Subscribe(application);
            IDisposable cancelSus = comboBox2.Subscribe(application);

            comboBox1.OnAll();
            comboBox2.OnAll();
            comboBox2.OnNext("w");
            Close();
        }

        public interface IMySubject : ISubject<string>
        {
            IDataBaseIterator CreateIterator(MovieRental.SubscriptionType type);
            IDataBaseIterator GetIterator();
            void Unsubscribe(IMySubject observer);
            void OnAll();
        }

        public class MovieRental : IMySubject
        {
            DataBase dataBase = new DataBase();
            ArrayList subscribers = new ArrayList();
            IDataBaseIterator iterator;

            public enum SubscriptionType
            {
                All,
                Suspense,
            }

            public MovieRental(MovieRental.SubscriptionType type)
            {
                switch (type)
                {
                    case SubscriptionType.All:
                        iterator = new Sequential(dataBase.data);
                        break;
                    case SubscriptionType.Suspense:
                        iterator = new Filter(dataBase.data);
                        break;
                }
                Console.WriteLine(iterator.Type());
            }

            private class Cancel : IDisposable
            {
                IMySubject observable;
                IMySubject observer;
                bool disposed;
                public Cancel(IMySubject observable, IMySubject observer)
                {
                    this.observer = observer;
                    this.observable = observable;
                }
                public void Dispose()
                {
                    if (!disposed)
                    {
                        observable.Unsubscribe(observer);
                        disposed = true;
                    }
                }
            }
            public class DataBase
            {
                public string[] data;
                public DataBase()
                {
                    data = new string[4];
                    data[1] = "Far til fire";
                    data[3] = "Busters verden";
                    data[0] = "Ridderfalken";
                    data[2] = "Asfaltjunglen";
                }
            }
            public IDataBaseIterator CreateIterator(SubscriptionType type)
            {
                switch (type)
                {
                    case SubscriptionType.All:
                        return new Sequential(dataBase.data);

                    case SubscriptionType.Suspense:
                        return new Filter(dataBase.data);
                }
                return null;
            }
            public IDataBaseIterator GetIterator()
            {
                return iterator;
            }
            public IDisposable Subscribe(IObserver<string> observer)
            {
                subscribers.Add(observer);
                return new Cancel(this, (IMySubject)observer);
            }
            public void Unsubscribe(IMySubject observer)
            {
                subscribers.Remove(observer);
            }
            public void OnAll()
            {
                foreach (IMySubject subscriber in subscribers)
                {
                    IDataBaseIterator iterator = subscriber.GetIterator();
                    subscriber.OnNext(iterator.First());

                    while (!iterator.IsDone())
                    {
                        subscriber.OnNext(iterator.Next());
                    }
                }
                OnCompleted();
            }
            public void OnNext(string movie)
            {
                Console.WriteLine(movie);
                foreach (IMySubject subscriber in subscribers)
                        subscriber.OnNext(movie);
            }
            public void OnCompleted()
            {
                Console.WriteLine("Done");
                foreach (IMySubject subscriber in subscribers)
                        subscriber.OnCompleted();
            }
            public void OnError(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public interface IDataBaseIterator
        {
            string Type();
            string First();
            string Next();
            bool IsDone();
        }

        public class Sequential : IDataBaseIterator
        {
            string[] data;
            int index;
            public Sequential(string[] data)
            {
                this.data = data;
                index = data.Length;
            }
            public string Type()
            {
                return "All movies";
            }
            public string First()
            {
                index = 1;
                return data[0];
            }
            public string Next()
            {
                index++;
                return data[index - 1];
            }
            public bool IsDone()
            {
                return index >= data.Length;
            }
        }
        public class Filter : IDataBaseIterator
        {
            string[] data;
            int index;
            public Filter(string[] data)
            {
                this.data = data;
                index = data.Length;
            }
            public string Type()
            {
                return "Suspence";
            }
            public string First()
            {
                index = 2;
                return data[0];
            }
            public string Next()
            {
                index += 2;
                return data[index - 2];
            }
            public bool IsDone()
            {
                return index >= data.Length;
            }
        }
    }
}

