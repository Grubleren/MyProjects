using System;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadSingleton()
        {
            View viewHorizontal = new View();
            viewHorizontal.Set(10);
            int horizontalValue = viewHorizontal.Get();
            View viewVertical = new View();
            int verticalValue = viewVertical.Get();
            Close();
        }
    }

    public class MyApp
    {
        static private MyApp staticThis = null;
        private int x;

        private MyApp()
        {
        }
        static public MyApp Instance()
        {
            if (staticThis == null)
                staticThis = new MyApp();
            return staticThis;
        }
        public void Set(int x)
        {
            this.x = x;
        }
        public int Get()
        {
            return x;
        }
    }

    public class View
    {
        private MyApp singleton = MyApp.Instance();

        public void Set(int x)
        {
            singleton.Set(x);
        }
        public int Get()
        {
            return singleton.Get();
        }
    }
}