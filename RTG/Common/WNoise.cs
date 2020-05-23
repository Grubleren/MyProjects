using System;

namespace JH.Applications
{
    public class WNoise : RTGeneratorBase
    {
        public override void Initialize(int fs, double f0, double f1, double T, int nData)
        {
            base.Initialize(fs, f0, f1, T, nData);
            elapsedTime = 0;
        }

        public override byte[] GenerateNextBuffer()
        {
            for (int n = 0; n < nData; n++)
            {
                short data = (short)(5000 * random.RandomGauss());
                ToStereoBuffer(data, n);
                UpdataElapsedTime();
            }

            return buffer;
        }
    }
}
