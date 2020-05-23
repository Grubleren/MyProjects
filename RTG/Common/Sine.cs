using System;

namespace JH.Applications
{
    public class Sine : RTGeneratorBase
    {
        double phi;
        double phi0;

        public override void Initialize(int fs, double f0, double f1, double T, int nData)
        {
            base.Initialize(fs, f0, f1, T, nData);
            phi = 0;
            phi0 = 2 * Math.PI / fs * f0;
            elapsedTime = 0;
        }

        public override byte[] GenerateNextBuffer()
        {
            for (int n = 0; n < nData; n++)
            {
                phi += phi0;
                short data = (short)(20000 * Math.Sin(phi));
                ToStereoBuffer(data, n);
                UpdataElapsedTime();

            }
            return buffer;
        }

    }
}
