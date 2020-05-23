using System;
using System.Collections;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadComposite()
        {
            IComposite composite = new Composite();
            composite.Add(new Leaf(0));
            composite.Add(new Leaf(1));
            composite.Add(new Leaf(2));
            IComposite x = composite.GetSibling(1);
            x.AddChild(new Leaf(10));
            IComposite z = composite.GetSibling(0).GetChild();
            IComposite z1 = composite.GetSibling(1).GetChild();
            z1.Add(x);
            Close();
        }
    }

    public interface IComposite
    {
        void Operation();
        void Add(IComposite composite);
        void AddChild(IComposite composite);
        void Remove(int index);
        IComposite GetSibling(int index);
        IComposite GetChild();
    }
    public class Composite : IComposite
    {
        IComposite composite;
        IComposite sibling;
        IComposite child;
        int length;

        public Composite()
        {
        }
        public Composite(IComposite composite)
        {
            this.composite = composite;
        }
        public void Operation()
        {
        }
        public void Add(IComposite composite)
        {
            if (sibling == null)
                sibling = new Composite(composite);
            else
                sibling.Add(composite);
            length++;
        }
        public void AddChild(IComposite composite)
        {
            if (length == 0 || child != null)
                return;

            child = new Composite();
            child.Add(composite);
        }
        public void Remove(int index)
        {
        }
        public IComposite GetSibling(int index)
        {
            if (index < 0 || sibling == null)
                return null;

            if (index == 0)
                return sibling;
            else
                return sibling.GetSibling(--index);
        }
        public IComposite GetChild()
        {
            return child;
        }
    }
    public class Leaf : IComposite
    {
        int index;

        public Leaf(int index)
        {
            this.index = index;
        }
        public void Operation()
        {
        }
        public void Add(IComposite composite) { }
        public void AddChild(IComposite composite) { }
        public void Remove(int index) { }
        public IComposite GetSibling(int index) { return null; }
        public IComposite GetChild() { return null; }
    }
}