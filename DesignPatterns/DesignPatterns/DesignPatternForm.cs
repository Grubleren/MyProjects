using System;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm : Form
    {
        public DesignPatternForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Creational patterns
            LoadAbstractFactory();
            LoadBuilder();
            LoadFactoryMethod();
            LoadPrototype();
            LoadSingleton();

            // Structural patterns
            LoadAdapter();
            LoadBridge();
            LoadComposite();
            LoadDecorator();
            LoadFacade();
            LoadFlyweight();
            LoadProxy();

            // Behavioral patterns
            LoadChainOfResponsibility();
            LoadCommand();
            LoadInterpreter(); // not implemented
            LoadIterator(); // not implemented
            LoadMediator();
            LoadMemento();
            LoadObserver();
            LoadState();
            LoadStrategy();
            LoadTemplateMethod();
            LoadVisitor();
        }
    }
}
