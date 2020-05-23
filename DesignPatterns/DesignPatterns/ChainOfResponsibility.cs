using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadChainOfResponsibility()
        {
            Button button1 = new Button();
            button1.Text = "Button1";
            Button button2 = new Button();
            button2.Text = "Button2";
            Dialog dialog = new Dialog();
            dialog.Text = "Dialog";
            Background background = new Background();
            background.Text = "Background";
            button1.Successor = dialog;
            button2.Successor = dialog;
            dialog.Successor = background;
            background.Successor = null;
            button1.CanHandleHelp = true;
            button2.CanHandleHelp = false;
            dialog.CanHandleHelp = true;
            background.CanHandleHelp = false;
            button1.Help();
            button2.Help();
            dialog.Help();
            background.Help();
            Close();
        }
    }

    public abstract class AbstractHandler
    {
        private string text;
        private bool canHandleHelp = false;
        private AbstractHandler successor;

        public AbstractHandler Successor
        {
            set { successor = value; }
        }
        public bool CanHandleHelp
        {
            get { return canHandleHelp; }
            set { canHandleHelp = value; }
        }
        public string Text
        {
            get { return text; }
            set { text = value; }
        }
        public void Help()
        {
            if (!canHandleHelp)
            {
                if (successor != null)
                    successor.Help();
                else
                    Console.WriteLine("Sorry no help avaliable");
            }
            else
                HelpHandler();
        }
        private void HelpHandler()
        {
            Console.WriteLine(Text + ":\r\t" + HelpText);
        }
        protected abstract string HelpText {get;}
    }

    public class Background : AbstractHandler
    {
        protected override string HelpText
        {
            get { return "This is background info"; }
        }
    }
    public class Dialog : AbstractHandler
    {
        protected override string HelpText
        {
            get { return "This is dialog info"; }
        }
    }
    public class Button : AbstractHandler
    {
        protected override string HelpText
        {
            get { return "This is button info"; }
        }
    }
}