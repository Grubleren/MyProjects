using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadFlyweight()
        {
            FlyweightFactory factory = new FlyweightFactory();
            Flyweight f1 = factory.GetFlyweight('J');
            Flyweight f2 = factory.GetFlyweight('e');
            Flyweight f3 = factory.GetFlyweight('n');
            Flyweight f4 = factory.GetFlyweight('s');
            Flyweight f5 = factory.GetFlyweight(' ');
            Flyweight f6 = factory.GetFlyweight('H');
            Flyweight f7 = factory.GetFlyweight('e');
            Flyweight f8 = factory.GetFlyweight('e');
            f1.Draw(new Point(1, 1));
            f2.Draw(new Point(1, 2));
            f3.Draw(new Point(1, 3));
            f4.Draw(new Point(1, 4));
            f5.Draw(new Point(1, 5));
            f6.Draw(new Point(1, 6));
            f7.Draw(new Point(1, 7));
            f8.Draw(new Point(1, 8));
            UnsharedFlyweight uf1 = new UnsharedFlyweight(new Point(2, 1), 'H');
            UnsharedFlyweight uf2 = new UnsharedFlyweight(new Point(2, 2), 'e');
            UnsharedFlyweight uf3 = new UnsharedFlyweight(new Point(2, 3), 'e');
            UnsharedFlyweight uf4 = new UnsharedFlyweight(new Point(2, 4), ',');
            UnsharedFlyweight uf5 = new UnsharedFlyweight(new Point(2, 5), 'J');
            UnsharedFlyweight uf6 = new UnsharedFlyweight(new Point(2, 6), 'e');
            UnsharedFlyweight uf7 = new UnsharedFlyweight(new Point(2, 7), 'n');
            UnsharedFlyweight uf8 = new UnsharedFlyweight(new Point(2, 8), 's');
            uf1.Draw();
            uf2.Draw();
            uf3.Draw();
            uf4.Draw();
            uf5.Draw();
            uf6.Draw();
            uf7.Draw();
            uf8.Draw();
            Close();
        }
    }

    public abstract class AbstractFlyweight
    {
        protected char c;
        public virtual void Draw(Point location) { }
    }

    public class FlyweightFactory
    {
        Hashtable pool = new Hashtable();

        public Flyweight GetFlyweight(char key)
        {
            if (pool[key] != null)
                return (Flyweight)pool[key];
            else
            {
                Flyweight flyweight = new Flyweight(key);
                pool.Add(key, flyweight);

                return flyweight;
            }
        }
    }

    public class Flyweight : AbstractFlyweight
    {
        public Flyweight(char c)
        {
            this.c = c;
        }

        public override void Draw(Point location)
        {
            Console.WriteLine("Location: (x,y) = ({0},{1}), Character: {2}", location.X, location.Y, c);
        }
    }
    public class UnsharedFlyweight : AbstractFlyweight
    {
        Point location;

        public UnsharedFlyweight(Point location, char c)
        {
            this.location = location;
            this.c = c;
        }
        
        public override void Draw(Point location){}
 
        public void Draw()
        {
            Console.WriteLine("Location: (x,y) = ({0},{1}), Character: {2}", location.X, location.Y, c);
        }
    }
}