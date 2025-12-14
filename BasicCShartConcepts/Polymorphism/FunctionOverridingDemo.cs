using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Polymorphism
{
    public class FunctionOverridingDemo
    {      
        public virtual void ShowResultToUser(int a, int b)
        {
            Console.WriteLine("------------------- ShowResultToUser() from 'FunctionOverridingDemo' class----------");
            Console.WriteLine("Addition of variable a and b is : {0}", (a + b));
        }
    }

    public class ChildClass1 : FunctionOverridingDemo
    {        
        public override void ShowResultToUser(int val1, int val2)
        {
            Console.WriteLine("------------------- ShowResultToUser() from 'ChildClass1' class-------------");
            Console.WriteLine("Multiplication of variable a and b is : {0}", (val1 * val2));
        }
    }

    public class ChildClass2 : FunctionOverridingDemo
    {        
        public override void ShowResultToUser(int val1, int val2)
        {
            Console.WriteLine("------------------- ShowResultToUser() from 'ChildClass2' class-------------");
            Console.WriteLine("Subtraction of variable a and b is : {0}", (val1 - val2));
        }
    }

    public class ChildClass3 : FunctionOverridingDemo
    {         
        public override void ShowResultToUser(int val1, int val2)
        {
            Console.WriteLine("------------------- ShowResultToUser() from 'ChildClass3' class-------------");
            Console.WriteLine("Division of variable a and b is : {0}", (val1 / val2));
        }
    }
}
