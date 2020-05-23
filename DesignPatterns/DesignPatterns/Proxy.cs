using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadProxy()
        {
            ISubject realSubject = new RealSubject();
            ISubject proxy = new Proxy(realSubject);
            proxy.Request();
            proxy.Draw();
            realSubject.SetState(State.Ready);
            proxy.Request();
            proxy.Draw();
            Close();
        }
    }

    public enum State
    {
        Ready,
        Sleeping,
        Proxy
    }

    public interface ISubject
    {
        void Request();
        void SetState(State state);
        State GetState();
        void Draw();
    }

    public class RealSubject : ISubject
    {
        State state = State.Sleeping;
        public void Request()
        {
            Console.WriteLine("Always printed: {0}", state);
        }
        public void SetState(State state)
        {
            this.state = state;
        }
        public State GetState()
        {
            return state;
        }
        public void Draw()
        {
            Console.WriteLine("Only printed when: {0}", state);
        }
    }
    public class Proxy : ISubject
    {
        ISubject realSubject;

        public Proxy(ISubject realSubject)
        {
            this.realSubject = realSubject;
        }
        public void Request()
        {
            realSubject.Request();
        }
        public void SetState(State state) { }
        public State GetState() { return State.Proxy; }
        public void Draw()
        {
            if (realSubject.GetState() == State.Ready)
                realSubject.Draw();
        }
    }
}