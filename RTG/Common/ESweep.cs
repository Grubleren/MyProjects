using System;

namespace JH.Applications
{
    public class ESweep : RTGeneratorBase
    {
        double phi;
        double delta;
        double phi0;
        double dPhi;
        public override void Initialize(int fs, double f0, double f1, double T, int nData)
        {
            base.Initialize(fs, f0, f1, T, nData);
            double beta = Math.Log(f1 / f0) / T;
            phi = 0;
            delta = Math.Exp(beta / fs);
            phi0 = -2 * Math.PI * f0 / beta * (1 - delta);
            dPhi = 2 * Math.PI * f0 / beta;
            elapsedTime = 0;
        }

        public override byte[] GenerateNextBuffer()
        {
            for (int n = 0; n < nData; n++)
            {
                short data = (short)(20000 * Math.Sin(phi));
                dPhi *= delta;
                phi = dPhi + phi0;
                ToStereoBuffer(data, n);
                UpdataElapsedTime();
            }


            return buffer;
        }

    }
}