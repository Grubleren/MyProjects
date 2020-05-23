using System;

namespace JH.Applications
{
    public interface IRTGenerator
    {
        void Initialize(int fs, double f0, double f1, double T, int nData);
        byte[] GenerateNextBuffer();
        bool Running { get; set; }
    }
}
