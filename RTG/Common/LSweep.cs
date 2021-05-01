using System;

namespace JH.Applications
{
    public class LSweep : RTGeneratorBase
    {
        double phi;
        double delta;
        double delta0;

        public override void Initialize(int fs, double f0, double f1, double T, int nData)
        {
            base.Initialize(fs, f0, f1, T, nData);
 
        double S = (f1 - f0) / T;
            phi = 0;
            delta0 = 2 * Math.PI * S / fs / fs;
            delta = -Math.PI * S / fs / fs + 2 * Math.PI * f0 / fs;
            elapsedTime = 0;
        }

        public override byte[] GenerateNextBuffer()
        {
            for (int n = 0; n < nData; n++)
            {
                short data = (short)(20000 * Math.Sin(phi));
                delta += delta0;
                phi += delta;
                ToStereoBuffer(data, n);
                UpdataElapsedTime();
            }


            return buffer;
        }

    }
}
