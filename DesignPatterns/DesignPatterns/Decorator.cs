using System;
using System.Collections;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadDecorator()
        {

            IComponent component = new Component();
            IComponent decorator = new DecoratorASCII(new DecoratorHex(component));

            int z;
            component.Multiplication(71, 23, out z);
            ArrayList list = decorator.Multiplication(71, 23, out z);
            Close();
        }
    }

    public interface IComponent
    {
        ArrayList Multiplication(int x, int y, out int z);
    }
    public class Component : IComponent
    {
        ArrayList list = new ArrayList();

        public ArrayList Multiplication(int x, int y, out int z)
        {
            z = x * y;
            list.Add(z);
            return list;
        }
    }

    public abstract class Decorator : IComponent
    {
        protected IComponent component;

        public Decorator(IComponent component)
        {
            this.component = component;
        }

        public virtual ArrayList Multiplication(int x, int y, out int z)
        {
            return component.Multiplication(x, y, out z);
        }
    }
    public class DecoratorHex : Decorator
    {
        public DecoratorHex(IComponent component) : base(component) { }

        public override ArrayList Multiplication(int x, int y, out int z)
        {
            ArrayList list = base.Multiplication(x, y, out z);
            list.Add(Hex(z));
            return list;
        }
        private string Hex(int z)
        {
            return string.Format("0x{0:x}", z);
        }
    }
    public class DecoratorASCII : Decorator
    {
        public DecoratorASCII(IComponent component) : base(component) { }

        public override ArrayList Multiplication(int x, int y, out int z)
        {
            ArrayList list = base.Multiplication(x, y, out z);
            list.Add(Ascii(z));
            return list;
        }
        public string Ascii(int z)
        {
            return string.Format("{0:0}", z);
        }
    }
}