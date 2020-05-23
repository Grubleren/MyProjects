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
            Node[,] tableau = new Node[6, 9];

            tableau[0, 0] = new Node(0, 0); tableau[0, 1] = new Node(0, 1);
            tableau[1, 2] = new Node(1, 2); tableau[1, 3] = new Node(1, 3);
            tableau[2, 2] = new Node(2, 2); tableau[2, 3] = new Node(2, 3); tableau[2, 4] = new Node(2, 4); tableau[2, 5] = new Node(2, 5); tableau[2, 6] = new Node(2, 6); tableau[2, 7] = new Node(2, 7); tableau[2, 8] = new Node(2, 8);
            tableau[3, 4] = new Node(3, 4); tableau[3, 5] = new Node(3, 5); tableau[3, 6] = new Node(3, 6);
            tableau[4, 4] = new Node(4, 4); tableau[4, 5] = new Node(4, 5); tableau[4, 7] = new Node(4, 7);
            tableau[5, 6] = new Node(5, 6); tableau[5, 7] = new Node(5, 7); tableau[5, 8] = new Node(5, 8);
            //tableau[5, 3] = new Node(5, 3);

            algorithmX.Init(tableau);

            bool retVal = algorithmX.Search();

            if (retVal)
                Console.WriteLine("Congratulations !");
            else
                Console.WriteLine("No solution");
        }
    }
}
