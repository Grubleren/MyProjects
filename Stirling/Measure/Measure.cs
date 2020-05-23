using System;
using System.Collections.Generic;

namespace JH.Applications
{
    public enum DataType
    {
        SoundCard,
        FftAdaptor,
        Upsampling,
        Afilter,
        Fft,
        Cpb1,
        Cpb3,
        DetectorBank1,
        DetectorBank3,
        BB,
        CpbA,
        None
    }

    public abstract class SoundCardBase : IFunctionBlock
    {
        public bool dataRequested;
        public SoundCardSetup setup;
        public abstract void Compute();
        public abstract void Reset();
        public abstract void UpdateSettings();
        public abstract void SetInput(FunctionBlockData measureData);
        public abstract FunctionBlockData GetOutput();
    }

    public class SoundCardSetup
    {
        public int bufferSize;
        public String path;
    }

    public class FunctionBlockData : ICloneable
    {
        public FunctionBlockData(DataType dataType)
        {
            this.dataType = dataType;
        }

        public virtual object Clone()
        {
            return null;
        }

        public bool newData;
        public DataType dataType;
    }

    public class BufferData : FunctionBlockData
    {
        public BufferData(DataType dataType) : base(dataType)
        {

        }

        public void Allocate(int length)
        {
            buffer = new double[length];
        }

        public override object Clone()
        {
            BufferData data = new BufferData(dataType);
            data.buffer = (double[])buffer.Clone();
            return data;
        }

        public double[] buffer;
    }

    public class MultiBufferData : FunctionBlockData
    {
        public MultiBufferData(DataType dataType) : base(dataType)
        {

        }

        public void Allocate(int nBuffer, int length)
        {
            buffer = new double[nBuffer][];
            for (int i = 0; i < nBuffer; i++)
                buffer[i] = new double[length];
        }

        public override object Clone()
        {
            MultiBufferData data = new MultiBufferData(dataType);
            data.buffer = (double[][])buffer.Clone();
            return data;
        }

        public double[][] buffer;
    }

    public interface IFunctionBlock
    {
        void Compute();
        void Reset();
        void UpdateSettings();
        void SetInput(FunctionBlockData measureData);
        FunctionBlockData GetOutput();
    }

    public class FunctionBlocks : List<IFunctionBlock>
    {
        public FunctionBlocks()
        {

        }
        public void Compute()
        {
            foreach (IFunctionBlock functionBlock in this)
                functionBlock.Compute();
        }
        public void Reset()
        {
            foreach (IFunctionBlock functionBlock in this)
                functionBlock.Reset();
        }
        public void UpdateSettings()
        {
            foreach (IFunctionBlock functionBlock in this)
                functionBlock.UpdateSettings();
        }
        public bool GetNewData()
        {
            bool newData = false;
            foreach (IFunctionBlock functionBlock in this)
                newData |= functionBlock.GetOutput().newData;

            return newData;
        }
    }

}
