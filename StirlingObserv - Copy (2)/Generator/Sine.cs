using System;

namespace JH.Applications
{
    public class Sine : IGenerator
    {
        GeneratorAbstraction abstraction;
        uint phi;
        uint delta;

        public Sine()
        {
            phi = 0;
        }

        public GeneratorAbstraction BaseClass
        {
            set
            {
                abstraction = value;
                delta = (uint)((abstraction.sine.Length-1) * abstraction.setup.frequency / abstraction.setup.samplingFrequency*(1<<24));
            }
        }

        public void GenerateNextBuffer()
        {
            for (int i = 0; i < abstraction.buffer.Length; i++)
            {
                uint phi0 = phi >> 24;

                abstraction.buffer[i] = abstraction.setup.level * (abstraction.sine[phi0]  + (abstraction.sine[phi0 + 1] - abstraction.sine[phi0]) * (phi & 0xffffff) / (1<< 24));
                phi += delta;
            }
        }

        public void Init()
        {

        }


        public void Stop()
        {
        }

    }
}
