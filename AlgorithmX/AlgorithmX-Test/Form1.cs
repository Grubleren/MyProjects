using System;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AlgorithmX algorithmX = new AlgorithmX();
            Node head = new Node(-1, -1);
            head.name = "head";
            algorithmX.CreateHeaders(head, 6, 9);
            algorithmX.InsertNode(0, 0); algorithmX.InsertNode(0, 1);
            algorithmX.InsertNode(1,2); algorithmX.InsertNode(1,3);
            algorithmX.InsertNode(2, 2); algorithmX.InsertNode(2, 3); algorithmX.InsertNode(2, 4); algorithmX.InsertNode(2, 5); algorithmX.InsertNode(2, 6); algorithmX.InsertNode(2, 7); algorithmX.InsertNode(2, 8);
            algorithmX.InsertNode(3, 4); algorithmX.InsertNode(3, 5); algorithmX.InsertNode(3,6);
            algorithmX.InsertNode(4, 4); algorithmX.InsertNode(4, 5); algorithmX.InsertNode(4,7);
            algorithmX.InsertNode(5, 6); algorithmX.InsertNode(5, 7); algorithmX.InsertNode(5,8);

            algorithmX.Init();

            bool retVal = algorithmX.Search();

            if (retVal)
                Console.WriteLine("Congratulations !");
            else
                Console.WriteLine("No solution");
        }
    }
}
