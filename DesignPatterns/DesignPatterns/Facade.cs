using System;
using System.Collections;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadFacade()
        {
            IFacade facade = new Facade();
            facade.AssemblyLine();
            Close();
        }
    }

    public interface IFacade
    {
        void AssemblyLine();
    }
    public class Facade : IFacade
    {
        PreProcess preProcess = new PreProcess();
        Process process = new Process();
        PostProcess postProcess = new PostProcess();

        public void AssemblyLine()
        {
            preProcess.MakeBitsAndPieces();
            process.Construct();
            postProcess.Paint();
        }
    }
    public class PreProcess
    {
        public void MakeBitsAndPieces()
        {
        }
    }
    public class Process
    {
        public void Construct()
        {
        }
    }
    public class PostProcess
    {
        public void Paint()
        {
        }
    }
}