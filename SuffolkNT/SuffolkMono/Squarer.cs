using System;
namespace suffolk
{

    public class Squarer
    {

        public IntPtr Input;
        public IntPtr Output;

        public Squarer(int outputLength)
        {
            Output = Allocator.Allocate(outputLength);
        }

        public void Connect(IntPtr input)
        {
            Input = input;
        }

        public void Compute()
        {
            Detectors.Square(Input, Output);
        }
    }
}