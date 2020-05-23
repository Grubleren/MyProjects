using System;
using System.IO;

using TechTalk.SpecFlow;
using NUnit.Framework;

using Wave_IO; 

namespace WaveIO_Test
{
    [Binding]
    public class StepDefinition
    {
        FileStream stream;
        BinaryReader reader;
        WaveIO waveIO;

        [Given("a file (.*)")]
        public void GivenAFile(string fileName)
        {
            waveIO = new WaveIO();
            stream = new FileStream(@"..\SpecFlowTest\WaveIO-Test\" + fileName, FileMode.Open, FileAccess.Read);
            reader = new BinaryReader(stream);
        }

        [Then("the file should be readable")]
        public void ThenTheFileShouldBeReadable()
        {
            bool success;

            success = waveIO.ReadSweepInfo(reader);

            if (success)
                Console.WriteLine("File successfully read");
            else
                Assert.Fail("Could not read the file");
        }

        [Then("the file should have the sampling frequency (.*) Hz")]
        public void TheFileShouldHaveTheSamplingFrequency(int samplingFrequency)
        {
            int fileSamplingFrequency = waveIO.SamplingFrequency;

            if (fileSamplingFrequency == samplingFrequency)
                Console.WriteLine("The sampling frequency is correct");
            else
            {
                Console.WriteLine("Expected sampling frequency {0}, Found sampling frequency {1}", samplingFrequency, fileSamplingFrequency);
                Assert.Fail("Incorrect sampling frequency");
            }
        }

        [Then(@"the file should have the sweep time (.*) s")]
        public void ThenTheFileShouldHaveTheSweepTime(double sweepTime)
        {
            double fileSweepTime = waveIO.SweepTime;

            if (fileSweepTime == sweepTime)
                Console.WriteLine("The sweep time is correct");
            else
            {
                Console.WriteLine("Expected sweep time {0}, Found sweep time {1}", sweepTime, fileSweepTime);
                Assert.Fail("Incorrect sweeptime");
            }
        }

        [Then("close the file")]
        public void CloseTheFile()
        {
            try
            {
                stream.Close();
                Console.WriteLine("File sucessfully closed");
            }
            catch
            {
                Assert.Fail("Could not close the file");
            }
        }
    }
}
