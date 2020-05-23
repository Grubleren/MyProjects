using System.Collections.Generic;
using System;
namespace suffolk
{

    public interface ILANCom
    {
        void Connect(IntPtr[] input, int i);
        void Compute();
        bool ReadyForConnection();
        void WaitForConnection();
        bool Connected();
        Queue<short[]> GetQueue();
    }
}