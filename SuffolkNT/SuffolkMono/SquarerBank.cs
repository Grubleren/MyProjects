using System;
namespace suffolk
{

    public class SquarerBank
    {

        private Squarer[] squarers;
        public IntPtr[] Output;
        int noSquarers;

        public SquarerBank(int outputLength, int noSquarers)
        {
            this.noSquarers = noSquarers;
            squarers = new Squarer[noSquarers];
            Output = new IntPtr[noSquarers];
            for (int i = 0; i < noSquarers; i++)
            {
                squarers[i] = new Squarer(outputLength);
                Output[i] = squarers[i].Output;
            }
        }

        public void Connect(IntPtr[] input)
        {
            for (int i = 0; i < noSquarers; i++)
            {
                squarers[i].Connect(input[i]);
            }
        }

        public void Compute()
        {
            for (int i = 0; i < noSquarers; i++)
            {
                squarers[i].Compute();
            }
        }
    }
}