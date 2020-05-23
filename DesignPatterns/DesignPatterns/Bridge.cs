using System;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadBridge()
        {
            IBridge abstraction = new MyBridge();
            abstraction.Switch(ProductType.multiplier);
            float resultMul = abstraction.Operation(3, 4);
            abstraction.Switch(ProductType.divider);
            float resultDiv = abstraction.Operation(3, 4);
            Close();
        }
    }

    public interface IBridge
    {
        void Switch(ProductType type);
        float Operation(float x, float y);
    }
    public class MyBridge : IBridge
    {
        IImplementor multiplier = new ImplementorMul();
        IImplementor divider = new ImplementorDiv();
        IImplementor implementor;

        public MyBridge()
        {
            implementor = multiplier;
        }
        public void Switch(ProductType type)
        {
            switch (type)
            {
                case ProductType.multiplier:
                    implementor = multiplier;
                    break;
                case ProductType.divider:
                    implementor = divider;
                    break;
            }
        }
        public float Operation(float x, float y)
        {
            return implementor.OperationImp(x, y);
        }
    }
    
    public interface IImplementor
    {
        float OperationImp(float x, float y);
    }
    public class ImplementorMul : IImplementor
    {
        public float OperationImp(float x, float y)
        {
            return x * y;
        }
    }
    public class ImplementorDiv : IImplementor
    {
        public float OperationImp(float x, float y)
        {
            return x / y;
        }
    }
}