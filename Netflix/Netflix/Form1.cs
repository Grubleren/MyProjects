using System;
using System.Collections;
using System.Windows.Forms;

namespace Netflix
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            IMyObservable netflix = new MovieRental();

            IMyObserver susanne = new Subscriber(netflix.CreateIterator(MovieRental.SubscriptionType.All));
            IMyObserver jens = new Subscriber(netflix.CreateIterator(MovieRental.SubscriptionType.Suspense));

            IDisposable cancelSusanne = netflix.Subscribe(susanne);
            IDisposable cancelJens = netflix.Subscribe(jens);

            Console.WriteLine();
            netflix.FirstMovie();
            netflix.NextMovie();
            netflix.NextMovie();
            netflix.NextMovie();
            Console.WriteLine();
            
            cancelSusanne.Dispose();
            cancelSusanne.Dispose();
            netflix.FirstMovie();
            netflix.NextMovie();
            netflix.NextMovie();
            netflix.NextMovie();
            
            cancelJens.Dispose();
            cancelSusanne = netflix.Subscribe(susanne);
            netflix.FirstMovie();
            netflix.NextMovie();
            netflix.NextMovie();
            netflix.NextMovie();

            Console.WriteLine();

            Close();
        }

        public interface IMyObservable : IObservable<string>
        {
            IDataBaseIterator CreateIterator(MovieRental.SubscriptionType type);

            void FirstMovie();
            void NextMovie();
        }

        public class MovieRental : IMyObservable
        {
            DataBase dataBase = new DataBase();
            ArrayList subscribers = new ArrayList();

            public enum SubscriptionType
            {
                All,
                Suspense,
            }
            private class Cancel : IDisposable
            {
                IMyObserver observer;
                MovieRental movieRental;
                bool disposed;
                public Cancel(IMyObserver observer, MovieRental movieRental)
                {
                    this.observer = observer;
                    this.movieRental = movieRental;
                }

                public void Dispose()
                {
                    if (!disposed)
                    {
                        movieRental.Unsubscribe(observer);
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
            public IDisposable Subscribe(IObserver<string> observer)
            {
                subscribers.Add(observer);
                return new Cancel((IMyObserver)observer, this);
            }
            public void Unsubscribe(IMyObserver observer)
            {
                subscribers.Remove(observer);
            }
            public void FirstMovie()
            {
                foreach (IMyObserver subscriber in subscribers)
                {
                    IDataBaseIterator iterator = subscriber.GetIterator();
                    subscriber.OnNext(iterator.First());
                }
            }
            public void NextMovie()
            {
                foreach (IMyObserver subscriber in subscribers)
                {
                    IDataBaseIterator iterator = subscriber.GetIterator();
                    if (iterator.IsDone())
                        subscriber.OnCompleted();
                    else
                        subscriber.OnNext(iterator.Next());
                }
            }
        }

        public interface IMyObserver : IObserver<string>
        {
            IDataBaseIterator GetIterator();
        }
        public class Subscriber : IMyObserver
        {
            public IDataBaseIterator iterator;
            public Subscriber(IDataBaseIterator iterator)
            {
                this.iterator = iterator;
                Console.WriteLine(iterator.Type());
            }
            public IDataBaseIterator GetIterator()
            {
                return iterator;
            }
            public void OnNext(string movie)
            {
                Console.WriteLine("{0}   {1}", iterator.Type(), movie);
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

