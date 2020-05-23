using System;
namespace suffolk
{
    public interface ISoundCard
    {
        IntPtr[] Output();
        void Compute();
    }
}
