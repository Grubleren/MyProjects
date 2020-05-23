using System;
using System.Collections;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadIterator()
        {
            IObserverable netflix = new MovieRental();
            IObserver_ lillePeter = new SubscriberA(netflix);
            IObserver_ jens = new SubscriberB(netflix);
            IDisposable cancelLillePeter = netflix.Subscribe(lillePeter);
            IDisposable cancelJens = netflix.Subscribe(jens);

            Console.WriteLine();
            netflix.NewMovie(true);
            Console.WriteLine();

            cancelLillePeter.Dispose();
            netflix.NewMovie(false);
            cancelJens.Dispose();
            cancelLillePeter = netflix.Subscribe(lillePeter);
            netflix.NewMovie(true);

            Console.WriteLine();

            Close();
        }

        public interface IObserverable
        {
            IDisposable Subscribe(IObserver_ subscriber);
            void NewMovie(bool newMovie);
            IDataBase GetMovie();
        }

        public class MovieRental : IObserverable
        {
            private class Cancel : IDisposable
            {
                IObserver_ observer;
                MovieRental movieRental;
                public Cancel(IObserver_ observer, MovieRental movieRental)
                {
                    this.observer = observer;
                    this.movieRental = movieRental;
                }

                public void Dispose()
                {
                    movieRental.Unsubscribe(observer);
                }
            }

            IDataBase dataBase;
            private bool newMovie;
            private ArrayList subscribers = new ArrayList();

            public IDisposable Subscribe(IObserver_ observer)
            {
                subscribers.Add(observer);
                return new Cancel(observer, this);
            }
            public void Unsubscribe(IObserver_ observer)
            {
                subscribers.Remove(observer);
            }
            public IDataBase GetMovie()
            {
                return dataBase;
            }
            public void NewMovie(bool newMovie)
            {
                this.newMovie = newMovie;
                if (!newMovie)
                    dataBase = null;
                else
                    dataBase = new DataBase();

                Notify();
            }
            private void Notify()
            {
                foreach (IObserver_ subscriber in subscribers)
                    subscriber.Notify();
            }

        }

        public abstract class IObserver_
        {
            protected IObserver_(IObserverable supplier)
            {
                this.supplier = supplier;
            }
            protected int state;
            protected IObserverable supplier;
            public abstract void Notify();
        }

        public class SubscriberA : IObserver_
        {
            public SubscriberA(IObserverable supplier)
                : base(supplier)
            {
            }
            public override void Notify()
            {
                IDataBase dataBase = supplier.GetMovie();
                if (dataBase == null)
                {
                    Console.WriteLine("No new movie");
                }
                else
                {
                    IDataBaseIterator sequential = dataBase.CreateIterator(0);
                    Console.WriteLine("All movies:");
                    Console.WriteLine(sequential.First());
                    while (!sequential.IsDone())
                    {
                        Console.WriteLine(sequential.Next());
                    }

                }
            }
        }

        public class SubscriberB : IObserver_
        {
            public SubscriberB(IObserverable supplier)
                : base(supplier)
            {
            }
            public override void Notify()
            {
                IDataBase dataBase = supplier.GetMovie();
                if (dataBase == null)
                {
                    Console.WriteLine("          No new movie");
                }
                else
                {
                    IDataBaseIterator filter = dataBase.CreateIterator(1);
                    Console.WriteLine("          Suspence:");
                    Console.WriteLine("          {0}", filter.First());
                    while (!filter.IsDone())
                    {
                        Console.WriteLine("          {0}", filter.Next());
                    }

                }
            }
        }

        public interface IDataBase
        {
            IDataBaseIterator CreateIterator(int type);
        }

        public class DataBase : IDataBase
        {
            string[] data;
            public DataBase()
            {
                data = new string[4];
                data[1] = "Far til fire";
                data[3] = "Busters verden";
                data[0] = "Ridderfalken";
                data[2] = "Asfaltjunglen";
            }
            public IDataBaseIterator CreateIterator(int type)
            {
                switch (type)
                {
                    case 0:
                        return new Sequential(data);

                    case 1:
                        return new Filter(data);
                }
                return null;
            }
        }

        public interface IDataBaseIterator
        {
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
