using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadMediator()
        {
            IMediator mediator = new Mediator();
            // Click colleague1
            // Click colleague2
            Close();
        }
    }

    public interface IMediator
    {
        void Handler(object sender, string message);
    }

    public abstract class AbstractColleague
    {
        protected IMediator mediator;
        public abstract void ReceivedMessage();
    }

    public class Mediator : IMediator
    {
        AbstractColleague colleague1;
        AbstractColleague colleague2;

        public Mediator()
        {
            colleague1 = new Colleague1(this);
            colleague2 = new Colleague2(this);
        }
        public void Handler(object sender, string message)
        {
            AbstractColleague colleague = sender as AbstractColleague;
            colleague.ReceivedMessage();
            if (message.Contains("colleague1"))
                ((Colleague2)colleague2).DoColleague2Special();
            if (message.Contains("colleague2"))
                ((Colleague1)colleague1).DoColleague1Special();
        }
    }
    public class Colleague1 : AbstractColleague
    {
        public Colleague1(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public void Click()
        {
            mediator.Handler(this, "I am colleague1"); 
        }
        public override void ReceivedMessage()
        {
        }
        public void DoColleague1Special()
        {
        }

    }
    public class Colleague2 : AbstractColleague
    {
        public Colleague2(IMediator mediator)
        {
            this.mediator = mediator;
        }
        public void Click()
        {
            mediator.Handler(this, "I am colleague2");
        }
        public override void ReceivedMessage()
        {
        }
        public void DoColleague2Special()
        {
        }
    }
}