using System;
using System.Collections;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadObserver()
        {
            Substance substance = new Substance();
            AbstractObserver obsever1 = new Observer1(substance);
            AbstractObserver obsever2 = new Observer2(substance);
            substance.AttachObserver(obsever1);
            substance.AttachObserver(obsever2);
            substance.SetState(3);
            Close();
        }
    }

    public abstract class AbstractObserver
    {
        protected AbstractObserver(ISubstance substance)
        {
            this.substance = substance;
        }
        protected int state;
        protected ISubstance substance;
        public abstract void Update();
    }

    public class Observer1 : AbstractObserver
    {
        public Observer1(ISubstance substance) : base(substance)
        {
        }
        public override void Update()
        {
            int x = substance.GetState();
            state = x * x;
        }
    }

    public class Observer2 : AbstractObserver
    {
        public Observer2(ISubstance substance) : base(substance)
        {
        }
        public override void Update()
        {
            int x = substance.GetState();
            state = x * x * x;
        }
    }

    public interface ISubstance
    {
        int GetState();
    }

    public class Substance : ISubstance
    {
        private int state;
        private ArrayList observers = new ArrayList();

        public void AttachObserver(AbstractObserver observer)
        {
            observers.Add(observer);
        }
        public int GetState()
        {
            return state;
        }
        public void SetState(int state)
        {
            this.state = state;
            Notify();
        }
        private void Notify()
        {
            foreach (AbstractObserver observer in observers)
                observer.Update();
        }

    }
}