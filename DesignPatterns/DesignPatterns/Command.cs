using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadCommand()
        {
            IReceiver receiver = new Receiver();
            ICommand command = new Command(receiver);
            Invoke invoke = new Invoke();
            invoke.SetCommand(command);
            invoke.Click();
            Close();
        }
    }

    public interface ICommand
    {
        void Execute();
    }

    public interface IReceiver
    {
        void DoSomething();
    }

    public class Command : ICommand
    {
        IReceiver receiver;

        public Command(IReceiver receiver)
        {
            this.receiver = receiver;
        }

        public void Execute()
        {
            receiver.DoSomething();
        }
    }

    public class Invoke
    {
        ICommand command;

        public void SetCommand(ICommand command)
        {
            this.command = command;
        }

        public void Click()
        {
            command.Execute();
        }
    }

    public class Receiver : IReceiver
    {
        public void DoSomething()
        {
            Console.WriteLine("Action !!!!");
        }
    }
}