using System;
using System.Windows.Forms;
using System.Threading;

namespace dllInjCsharpdll
{
    public class Class1
    {
        public static void MyMethod()
        {
            new Tester();
        }

    }

    public class Tester
    {

        public Tester()
        {
            Thread th = new Thread(new ThreadStart(Start));
            th.Start();

        }

        void Start()
        {
            MessageBox.Show("Hello");
        }

    }

}
