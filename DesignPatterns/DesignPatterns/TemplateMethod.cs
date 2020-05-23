using System;
using System.Collections;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadTemplateMethod()
        {
            // Looks like an abstract class.
            // Where the abstract class has some public methods
            // and some protected abstract methods 

            AbstractClass myClass1 = new ConcreteClass1();
            myClass1.OpenDocument();
            myClass1.CloseDocument();
            AbstractClass myClass2 = new ConcreteClass1();
            myClass2.OpenDocument();
            myClass2.CloseDocument();
            Close();
        }

        public abstract class AbstractClass
        {
            protected abstract void Open();
            protected abstract void Close();
            protected abstract void DoSomething();
            protected abstract void DoSomethingElse();
            public void OpenDocument()
            {
                Open();
                DoSomething();
            }
            public void CloseDocument()
            {
                Close();
                DoSomethingElse();
            }
        }

        public class ConcreteClass1 : AbstractClass
        {
            protected override void Open()
            {
            }
            protected override void Close()
            {
            }
            protected override void DoSomething()
            {
            }
            protected override void DoSomethingElse()
            {
            }
        }
        public class ConcreteClass2 : AbstractClass
        {
            protected override void Open()
            {
            }
            protected override void Close()
            {
            }
            protected override void DoSomething()
            {
            }
            protected override void DoSomethingElse()
            {
            }
        }
    }

}