using System;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadPrototype()
        {
            IPrototype adder = new Add();
            adder.Combine(3.1f, 4.6f);
            float adderValue = adder.GetValue();
            IPrototype adderClone = adder.Clone();
            adder = null;
            float adderValueClone = adderClone.GetValue();
            IPrototype subtractor = new Subtract();
            subtractor.Combine(7.8f, 5.7f);
            float subtractorValue = subtractor.GetValue();
            IPrototype subtractorClone = subtractor.Clone();
            subtractor = null;
            float subtractorValueClone = subtractorClone.GetValue();
            Close();
        }
    }

    public interface IPrototype
    {
        void Combine(float x, float y);
        float GetValue();
        IPrototype Clone();
    }

    public class Add : IPrototype
    {
        private float value;

        public void Combine(float x, float y)
        {
            value = x + y;
        }
        public float GetValue()
        {
            return value;
        }
        public IPrototype Clone()
        {
            Add adder = new Add();
            adder.value = this.value;
            return adder;
        }
    }
    public class Subtract : IPrototype
    {
        private float value;

        public void Combine(float x, float y)
        {
            value = x - y;
        }
        public float GetValue()
        {
            return value;
        }
        public IPrototype Clone()
        {
            Subtract subtractor = new Subtract();
            subtractor.value = this.value;
            return subtractor;
        }
    }
}