using System;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadFactoryMethod()
        {
            IFactory factory = new MyFactory();
            IProduct multiply = factory.Create(ProductType.multiplier); // static factory is common
            int multiplication = multiply.Combine(2, 3);
            ProductType typeMultiply = multiply.GetProductType();
            IProduct divide = factory.Create(ProductType.divider);
            int division = divide.Combine(10, 4);
            ProductType typeDivide = divide.GetProductType();
            IProduct unknown = factory.Create(ProductType.unknown);
            Close();
        }
    }

    public enum ProductType
    {
        multiplier,
        divider,
        unknown
    }

    public interface IFactory
    {
        IProduct Create(ProductType type);
    }
    public class MyFactory : IFactory
    {
        public IProduct Create(ProductType type)
        {
            switch (type)
            {
                case ProductType.multiplier:
                    return new Multiply(type);

                case ProductType.divider:
                    return new Divide(type);

                default:
                    return null;
            }
        }
    }

    public interface IProduct
    {
        ProductType GetProductType();
        int Combine(int x, int y);
    }
    public class Multiply : IProduct
    {
        private ProductType type;
        public Multiply(ProductType type)
        {
            this.type = type;
        }
        public ProductType GetProductType()
        {
            return type;
        }
        public int Combine(int x, int y)
        {
            return x * y;
        }
    }
    public class Divide : IProduct
    {
        private ProductType type;
        public Divide(ProductType type)
        {
            this.type = type;
        }
        public ProductType GetProductType()
        {
            return type;
        }
        public int Combine(int x, int y)
        {
            return x / y;
        }
    }
}