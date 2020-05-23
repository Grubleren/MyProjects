using System;
namespace suffolk
{
    public class PeakDetector
    {

        public IntPtr Input;
        public IntPtr Output;
        int[] peak;
        int max;

        public PeakDetector()
        {
            Output = Allocator.Allocate(1);
            peak = new int[1];
        }

        public void Connect(IntPtr input)
        {
            Input = input;
        }

        public void Compute()
        {
            max = Detectors.Peak(Input, 0);
            peak[0] = (int)(100 * 20 * Math.Log10(max));
            Allocator.Copy(peak, Output);
            //System.out.println(peak[0]);
        }
    }
}