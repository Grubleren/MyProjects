using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace JH.Applications
{
    public class OutputAdapter : IFunctionBlock
    {
        public OutputAdapterSetup setup;

        private MeasurementData input;
        private MeasurementData output;

        public OutputAdapter(DataType dataType)
        {
            output = new MeasurementData(dataType);
            input = new MeasurementData(dataType);
        }

        public void Compute()
        {
            output.Update(input);
        }

        public void Reset()
        {

        }

        public void UpdateSettings()
        {
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input.data.Add(measureData.dataType, measureData);
        }

        public void SetDisplayType(int displayType)
        {
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }
    }

    public class MeasurementData : FunctionBlockData
    {
        public MeasurementData(DataType dataType) : base(dataType)
        {
            data = new Hashtable();
        }

        public void Update(MeasurementData source)
        {
            newData = false;
            ICollection keys = source.data.Keys;
            foreach (object key in keys)
            {
                newData |= ((FunctionBlockData)source.data[key]).newData;
                data[key] = ((FunctionBlockData)source.data[key]).Clone();
            }

        }

        public override object Clone()
        {
            return null;
        }

        public Hashtable data; 
    }

    public class OutputAdapterSetup
    {
    }

}

