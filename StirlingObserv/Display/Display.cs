using System;
using System.Collections;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using AxGCXLib;
using BKDATALIBLib;
using GCXLib;

namespace JH.Applications
{
    public class CursorHandler : FunctionBlock, IObserver<DataObject>
    {
        double[,] input;
        DisplaySetup setup;

        public CursorHandler()
        {
            setup = new DisplaySetup();
        }

        public void OnNext(DataObject data)
        {

            if (!error)
            {
                try
                {
                    input = data.dataElements[dataSelector].data as double[,];
                    if (input == null)
                        return;

                    UpdateLabel();

                }
                catch
                {
                    error = true;
                    TraverseError();
                }
            }
        }

        public void OnCompleted()
        {
            Console.WriteLine("Done");
        }

        public void OnError(Exception e)
        {
            error = true;
            Console.WriteLine(e.Message);
        }
        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                DisplaySetup s = value as DisplaySetup;

                if (setup != null)
                {
                    //s.pictureBox.MouseDown -= new MouseEventHandler(OnMouseDown);
                    //s.pictureBox.MouseDown += new MouseEventHandler(OnMouseDown);
                }

                setup.Copy(s);
            }
        }
    
        void OnMouseDown(object sender, MouseEventArgs e)
        {
            UpdateLabel();
        }

        public void UpdateLabel()
        {
            //if (setup.pictureBox.graphData != null)
            //{
            //    if (setup.pictureBox.cursor < 0)
            //        setup.pictureBox.cursor = 0;
            //    else if (setup.pictureBox.cursor >= setup.pictureBox.graphData.GetLength(0))
            //        setup.pictureBox.cursor = setup.pictureBox.graphData.GetLength(0) -1;
            //    else
            //    {
            //        switch (setup.pictureBox.axisType)
            //        {
            //            case DisplayComponent.AxisType.Cpb1:
            //                setup.pictureBox.cursorText = DisplayComponent.cpb1Freq[int.Parse(setup.pictureBox.graphData[setup.pictureBox.cursor, 0].ToString("0"))] + "     " + setup.pictureBox.graphData[setup.pictureBox.cursor, 1].ToString("0.00");
            //                break;
            //            case DisplayComponent.AxisType.Cpb3:
            //                setup.pictureBox.cursorText = DisplayComponent.cpb3Freq[int.Parse(setup.pictureBox.graphData[setup.pictureBox.cursor, 0].ToString("0"))] + "     " + setup.pictureBox.graphData[setup.pictureBox.cursor, 1].ToString("0.00");
            //                break;
            //            case DisplayComponent.AxisType.Lin:
            //                setup.pictureBox.cursorText = setup.pictureBox.graphData[setup.pictureBox.cursor, 0].ToString("0") + "     " + setup.pictureBox.graphData[setup.pictureBox.cursor, 1].ToString("0.00");
            //                break;
            //        }
            //    }
            //}

            //setup.pictureBox.DrawGraph();
        }

    }
    public class GraphHandler : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        public bool axisDescriptorDirty = true;
        public bool axisDirty;
        double[] input;
        Complex[] inputC;
        float[] graphData;
        AxisDescriptor axisDescriptor;
        ScaleDescriptor scaleDescriptor;
        DisplaySetup setup;
        BKData data;
        int nLines;

        public GraphHandler()
        {
            setup = new DisplaySetup();
            output = new DataObject();
            output.dataElements = new DataObjectElement[1];
            output.dataElements[0] = new DataObjectElement("", 0);
            data = new BKData();
            const string buffers = "Buffers";
            const string bkBuffersAttributeGroup = "BKBuffersAttributeGroup";
            const string bkFunctionAttributeGroup = "BKFunctionAttributeGroup";
            const string bkInndexAttributeGroup = "BKInndexAttributeGroup";
            const string bkFunction = "Function";

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "title", "Stirling");

            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "name", "Stirling");
            data.set_AttributeValue(buffers, bkBuffersAttributeGroup, "IdName", "Stirling");


            data.set_AttributeValue(bkFunction, bkFunctionAttributeGroup, "slice", false);
  
            data.set_IndexAttributeValue(DataDirectionType.DataDirectionZ, 1, "Status", bkInndexAttributeGroup, "dateTime", 0);

        }

        public override IIterator CreateIterator()
        {
            return new IteratorTime(this);
        }

        public void OnNext(DataObject data)
        {

            if (!error)
            {
                try
                {
                    input = data.dataElements[0].data as double[];
                    if (input == null)
                    {
                        inputC = data.dataElements[0].data as Complex[];
                        if (inputC == null)
                            return;
                    }
                    axisDescriptor = (AxisDescriptor)data.dataElements[0].descriptors[0];
                    if (data.dataElements[0].descriptors.Count > 1 && data.dataElements[0].descriptors[1] is ScaleDescriptor)
                        scaleDescriptor = (ScaleDescriptor)data.dataElements[0].descriptors[1];

                    UpdateGraph();

                    output.dataElements[0].data = graphData;

                    TraverseSubscribers();

                }
                catch
                {
                    error = true;
                    TraverseError();
                }
            }
        }

        public void OnCompleted()
        {
            Console.WriteLine("Done");
        }

        public void OnError(Exception e)
        {
            error = true;
            Console.WriteLine(e.Message);
        }
        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                DisplaySetup s = value as DisplaySetup;

                if (setup != null)
                {
                }

                setup.Copy(s);
            }
        }

        public void UpdateGraph()
        {

            if (axisDescriptorDirty)
            {
                axisDescriptorDirty = false;

                nLines = (int)((axisDescriptor.max - axisDescriptor.min) / axisDescriptor.step + 1);

                if (axisDescriptor.complex)
                    data.Initialize(nLines, 1, NumericFormat.NumericFormatSingleComplex);
                else
                    data.Initialize(nLines, 1, NumericFormat.NumericFormatSingle);

                if (axisDescriptor.axisType == DisplayComponent.AxisType.Lin)
                    data.XAxis.InitializeAsLinear(nLines, 0, axisDescriptor.step, axisDescriptor.unit);
                else
                    data.XAxis.InitializeAsOctave((int)(axisDescriptor.max - axisDescriptor.min + 1), (int)axisDescriptor.min, axisDescriptor.axisType == DisplayComponent.AxisType.Cpb1 ? 1 : axisDescriptor.axisType == DisplayComponent.AxisType.Cpb3 ? 3 :12, axisDescriptor.unit);

                const string buffers = "Buffers";
                const string buffersAttributeGroup = "BKBuffersAttributeGroup";
                const string function = "Function";
                const string functionAttributeGroup = "BKFunctionAttributeGroup";

                data.set_AttributeValue(buffers, buffersAttributeGroup, "function", axisDescriptor.function);

                data.set_AttributeValue(function, functionAttributeGroup, "power", (axisDescriptor.squared));
                data.set_AttributeValue(function, functionAttributeGroup, "domain", axisDescriptor.domain);
                data.set_AttributeValue(function, functionAttributeGroup, "unit", (axisDescriptor.squared ? "V²" : "V"));
                data.set_AttributeValue(function, functionAttributeGroup, "dBReference", 1e-12);

                data.set_AttributeValue("Input 1", "BKSignalAttributeGroup", "nbw", 1.5);

                axisDirty = true;
            }

            if (axisDirty)
            {
                setup.gcx.detachAllData();
                setup.gcx.attachData(data);
                setup.gcx.BeginInvoke(new Action(() =>
                {
                    IGcxAxisY yaxis = (setup.gcx.GetOcx() as IGcxCtrl2).FindNamedElement("YAXIS") as IGcxAxisY;
                    tagDynamicRange range = new tagDynamicRange();
                    if (axisDescriptor.squared || axisDescriptor.complex) 
                    {
                        yaxis.AxisType = GcxAxisType.AxisdB;
                        range.max = 180;
                        range.range = 100;
                        range.flags = DYNAMIC_RANGE_FLAG.DR_RANGE;
                        yaxis.range = range;
                        range.flags = DYNAMIC_RANGE_FLAG.DR_MAX;
                        yaxis.range = range;
                    }
                    else
                    {
                        double min = -33000;
                        double max = 33000;
                        if (scaleDescriptor!=null)
                        {
                            min = scaleDescriptor.min;
                            max = scaleDescriptor.max;
                        }
                        yaxis.AxisType = GcxAxisType.AxisLinear;
                        range.max = max;
                        range.min = min;
                        range.flags = DYNAMIC_RANGE_FLAG.DR_MINMAX;
                        yaxis.range = range;
                    }
                }));
                axisDirty = false;
                if (axisDescriptor.complex)
                    graphData = new float[2 * nLines];
                else
                    graphData = new float[nLines];
            }
            try
            {
                if (!axisDescriptor.complex)
                {
                    for (int i = 0; i < graphData.Length; i++)
                    {
                        double v = 0;
                        v = input[i];
                        graphData[i] = (float)v;
                    }
                }
                else
                {
                    for (int i = 0; i < graphData.Length / 2; i++)
                    {
                        double v = 0;
                        v = inputC[i].re;
                        graphData[2 * i] = (float)v;
                        v = inputC[i].im;
                        graphData[2 * i + 1] = (float)v;
                    }
                }

                setup.gcx.Invoke(new Action(() => data.SetVector(DataDirectionType.DataDirectionZ, 1, graphData)));
                setup.gcx.Invalidate();
                Thread.Sleep(100);
            }
            catch 
            { 
            }
        }
    }

    public class ValueHandler : FunctionBlock, IObserver<DataObject>
    {
        double input;
        DisplaySetup setup;

        public ValueHandler()
        {
            setup = new DisplaySetup();
            output = new DataObject();
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    input = (double)data.dataElements[0].data;

                    UpdateLabel();

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    error = true;
                    TraverseError();
                }
            }
        }

        public void OnCompleted()
        {
            Console.WriteLine("Done");
        }

        public void OnError(Exception e)
        {
            error = true;
            Console.WriteLine(e.Message);
        }

        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                DisplaySetup s = value as DisplaySetup;

                if (s == null ||
                    s.label != setup.label)
                {
                    
                }

                setup.Copy(s);
            }
        }

        public void UpdateLabel()
        {
            setup.label.BeginInvoke(new Action(() => setup.label.Text = (10 * Math.Log10(input)+120).ToString("0.0")));
        }
    }

    public class GraphAdapter : FunctionBlock, IObservable<DataObject>, IObserver<DataObject>
    {
        DefaultSetup setup;

        public GraphAdapter()
        {
            setup = new DefaultSetup();
            output = new DataObject();
            output.dataElements = new DataObjectElement[2];
            output.dataElements[0] = new DataObjectElement("200", 200);
            output.dataElements[1] = new DataObjectElement("1000", 1000);
        }

        public override IIterator CreateIterator()
        {
            return new IteratorTime(this);
        }

        public void OnNext(DataObject data)
        {
            if (!error)
            {
                try
                {
                    output.dataElements[0].data = data.dataElements[dataSelector].data;
                    ApplyDescriptors(data);
                    TraverseSubscribers();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    error = true;
                    TraverseError();
                }
            }
        }

        public void OnCompleted()
        {
            Console.WriteLine("Done");
            //for (int i = 0; i < output.dataSingle.Length && Thread.CurrentThread !=null; i++)
            //    Console.WriteLine(10 * Math.Log10(output.dataSingle[i]));
        }

        public void OnError(Exception e)
        {
            Console.WriteLine(e.Message);
        }

        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                DefaultSetup s = value as DefaultSetup;

                if (setup == null)
                {
                
                }

                setup.Copy(s);
            }
        }
    }


    public class DisplaySetup : ISetup
    {
        public AxGCXLib.AxgcxCtrl gcx;
        public Label label;
        

        public void Copy(DisplaySetup setup)
        {
            gcx = setup.gcx;
            label = setup.label;
        }

        public object Clone()
        {
            DisplaySetup s = new DisplaySetup();
            s.Copy(this);
            return s;
        }
    }
}

