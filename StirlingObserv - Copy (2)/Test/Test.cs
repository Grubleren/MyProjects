using System;
using System.Reflection;
using System.Threading;

namespace JH.Applications
{
    public class Test
    {
        Machine machine;

        public Test(Machine machine)
        {
            this.machine = machine;
        }

        /// <summary>
        /// 1. Switch to generator for FFT
        /// 2. Set generator to white noise
        /// 3. Set nAvg to 100 for FFT
        /// 4. Start generator
        /// 5. Measure for 5 seconds
        /// 6. Print test result
        /// 7. Set nAvg to 10 for FFT
        /// 8. Measure for 5 seconds
        /// 9. Print test result
        /// 10. Stop generator
        /// 11. Change to pink noise
        /// 12. Change to 1/3 octave linear avg, A-weighted
        /// 13. Reset
        /// 14. Start generator
        /// 15. Measure for 5 seconds
        /// 16. Print test result
        /// </summary>
        public void run()
        {
            Afilter aFilter = (Afilter)machine.functionBlocks[AnalysisType.AWeighting];
            Upsampling upsampling = (Upsampling)machine.functionBlocks[AnalysisType.Upsampling];
            FftAnalysis fft = (FftAnalysis)machine.functionBlocks[AnalysisType.FFTAnalysis];
            Generator generator = (Generator)machine.functionBlocks[AnalysisType.Generator];
            GraphAdapter graphAdapter = (GraphAdapter)machine.functionBlocks[AnalysisType.GraphAdapter];
            CpbAnalysis thirdOctave = (CpbAnalysis)machine.functionBlocks[AnalysisType.ThirdOctaveAnalysis];
            DetectorBank thirdOctaveBank = (DetectorBank)machine.functionBlocks[AnalysisType.ThirdOctaveDetectorBank];

            upsampling.Publisher = AnalysisType.Generator;

            GeneratorSetup generatorSetup = (GeneratorSetup)generator.Settings;
            generatorSetup.generatorType = GeneratorType.WhiteNoise;
            generator.Settings = generatorSetup;

            FftSetup fftSetup = (FftSetup)fft.Settings;
            fftSetup.numberOfAverages = 100;
            fft.Settings = fftSetup;

            Console.WriteLine("Test result\n");

            ButtonClick("StartGenerator_Click", machine);

            Thread.Sleep(5000);

            double[] auto = fft.output.dataElements[2].data as double[];
            Console.WriteLine("10 averages {0:0.###}",10 * Math.Log10(auto[100]) + 120);

            fftSetup.numberOfAverages = 10;
            fft.Settings = fftSetup;

            Thread.Sleep(5000);

            auto = fft.output.dataElements[2].data as double[];
            Console.WriteLine("1000 averages {0:0.###}", 10 * Math.Log10(auto[100]) + 120);

            ButtonClick("StopGenerator_Click", machine);
            Thread.Sleep(1000);
            generatorSetup.generatorType = GeneratorType.PinkNoise;
            generator.Settings = generatorSetup;
            aFilter.Publisher = AnalysisType.Generator;
            thirdOctave.Publisher = AnalysisType.AWeighting;
            graphAdapter.Publisher = AnalysisType.ThirdOctaveDetectorBank;
            graphAdapter.DataType = "Linear";
            ((GraphHandler)machine.functionBlocks[AnalysisType.Graph]).axisDescriptorDirty = true;
            machine.Invoke(new Action(() =>
            {
                machine.Refresh();
            }));

            ButtonClick("Reset_Click", machine);

            ButtonClick("StartGenerator_Click", machine);

            Thread.Sleep(5000);

            auto = thirdOctaveBank.output.dataElements[1].data as double[];
            Console.WriteLine("Linear 1 kHz {0:0.###}", 10 * Math.Log10(auto[16]) + 120);

        }

        private void ButtonClick(string button, Machine machine)
        {
            typeof(Machine).GetMethod(button, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(machine, new object[] { null, null });
        }
    }
}
