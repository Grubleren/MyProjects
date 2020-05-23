using System;
using System.Windows.Forms;

namespace DesignPatterns
{
    public partial class DesignPatternForm
    {
        void LoadAdapter()
        {
            ITarget targetClass = new ClassAdaptor();
            targetClass.FromBaseClass();
            int targetClassRequest = targetClass.Request();
            int targetClassRequestA = targetClass.RequestA();
            int targetClassRequestB = targetClass.RequestB();
            AdapteeA adapteeA = new AdapteeA();
            AdapteeB adapteeB = new AdapteeB();
            ITarget targetObject = new ObjectAdaptor(adapteeA, adapteeB);
            targetObject.FromBaseClass();
            int targetObjectRequest = targetObject.Request();
            int targetObjectRequestA = targetObject.RequestA();
            int targetObjectRequestB = targetObject.RequestB();
            Close();
        }
    }

    public interface ITarget
    {
        void FromBaseClass();   // implemented in base, no implementation necessary in ClassAdaptor
        int Request();          
        int RequestA();         
        int RequestB();         
    }

    public class ClassAdaptor : AdapteeA, ITarget
    {
        public int Request()
        {
            return SpecificRequest();
        }
        public int RequestA()
        {
            return SpecificRequestA();
        }
        public int RequestB()
        {
            return 0; // cannot access AdapteeB
        }
    }
    public class ObjectAdaptor : ITarget
    {
        AdapteeA adapteeA;
        AdapteeB adapteeB;

        public ObjectAdaptor(AdapteeA adapteeA, AdapteeB adapteeB)
        {
            this.adapteeA = adapteeA;
            this.adapteeB = adapteeB;
        }

        public void FromBaseClass()
        {
            adapteeA.FromBaseClass();
        }
        public int Request()
        {
            return adapteeA.SpecificRequest();
        }
        public int RequestA()
        {
            return adapteeA.SpecificRequestA();
        }
        public int RequestB()
        {
            return adapteeB.SpecificRequestB();
        }
    }
    public class Adaptee
    {
        public void FromBaseClass()
        {
        }

        public int SpecificRequest()
        {
            return 10;
        }
    }
    public class AdapteeA : Adaptee
    {

        public int SpecificRequestA()
        {
            return 20;
        }
    }
    public class AdapteeB : Adaptee
    {
        public int SpecificRequestB()
        {
            return 30;
        }
    }
}