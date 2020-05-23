using System;
namespace suffolk
{

    public class LeqDetector
    {

        public IntPtr Input;
        public IntPtr Output;
        private int[] leq;

        public LeqDetector()
        {
            Output = Allocator.Allocate(1);
            leq = new int[1];
        }

        public void Connect(IntPtr input)
        {
            Input = input;
        }

        public void Compute()
        {
            leq[0] = (int)(100 * 10 * Math.Log10(Detectors.Leq(Input)));
            Allocator.Copy(leq, Output);
            //System.out.println(leq[0]);
        }
    }
}