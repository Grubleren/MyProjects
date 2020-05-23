using System;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadMemento()
        {
            Originator originator = new Originator();
            originator.SetBit(7);
            originator.SetBit(9);
            IMemento memento = originator.CreateMemento();
            originator.SetBit(13);
            originator.SetBit(24);
            originator.SetMemento(memento);
            bool ok = originator.GetBit(7) & originator.GetBit(9);
            Close();
        }
    }

    public struct OriginatorState
    {
        public int bitPattern;
    }

    public interface IMemento
    {
    }

    public class Memento : IMemento
    {
        private OriginatorState state;

        public void SetState(OriginatorState state)
        {
            this.state = state;
        }
        public OriginatorState GetState()
        {
            return state;
        }
    }

    public class Originator
    {
        private OriginatorState state = new OriginatorState();

        public void SetBit(int bit)
        {
            state.bitPattern |= 1 << bit;
        }
        public bool GetBit(int bit)
        {
            return (state.bitPattern & (1 << bit)) != 0;
        }
        public IMemento CreateMemento()
        {
            Memento memento = new Memento();
            memento.SetState(state);
            return (IMemento)memento;
        }
        public void SetMemento(IMemento memento)
        {
            state = ((Memento)memento).GetState();
        }
    }
}