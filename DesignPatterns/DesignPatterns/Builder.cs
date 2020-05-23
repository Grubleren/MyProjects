using System;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadBuilder()
        {
            IBuilder builder = new BuildABear();
            Director director = new Director(builder);
            director.Construct();
            Bear bear = builder.GetBear();
            Close();
        }
    }

    public class Director
    {
        IBuilder builder;

        public Director(IBuilder builder)
        {
            this.builder = builder;
        }
        public void Construct()
        {
            builder.BuildHead(Size.large);
            builder.BuildBody(Size.medium);
            builder.BuildArm(Size.small, Side.left);
            builder.BuildArm(Size.large, Side.right);
            builder.BuildLeg(Size.large, Side.left);
            builder.BuildLeg(Size.xLarge, Side.right);
        }
    }

    public interface IBuilder
    {
        void BuildHead(Size size);
        void BuildBody(Size size);
        void BuildArm(Size size, Side side);
        void BuildLeg(Size size, Side side);
        Bear GetBear();
    }

    public class BuildABear : IBuilder
    {
        Bear bear = new Bear();

        public void BuildHead(Size size)
        {
            bear.AddHead(size);
        }
        public void BuildBody(Size size)
        {
            bear.AddBody(size);
        }
        public void BuildArm(Size size, Side side)
        {
            bear.AddArm(size, side);
        }
        public void BuildLeg(Size size, Side side)
        {
            bear.AddLeg(size, side);
        }
        public Bear GetBear()
        { 
            return bear; 
        }
    }

    public enum Size
    {
        small,
        medium,
        large,
        xLarge
    }
    public enum Side
    {
        left,
        right
    }

    public class Bear // product
    {
        private Size head;
        private Size body;
        private Size leftArm;
        private Size rightArm;
        private Size leftLeg;
        private Size rightLeg;

        public void AddHead(Size size)
        {
            head = size;
        }
        public void AddBody(Size size)
        {
            body = size;
        }
        public void AddArm(Size size, Side side)
        {
            switch (side)
            {
                case Side.left:
                    leftArm = size;
                    break;
                case Side.right:
                    rightArm = size;
                    break;
            }
        }
        public void AddLeg(Size size, Side side)
        {
            switch (side)
            {
                case Side.left:
                    leftLeg = size;
                    break;
                case Side.right:
                    rightLeg = size;
                    break;
            }
        }
    }

}
