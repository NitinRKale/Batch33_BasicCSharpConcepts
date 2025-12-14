using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Polymorphism
{
    public class ConstructorDemo
    {
        int val1, val2,val3;
        int copyVal1, copyVal2, copyVal3;
        decimal d1, d2;

        static string firstName,lastName;

        public ConstructorDemo()
        {
            Console.WriteLine("\n-------------  public ConstructorDemo() Start ---------------");
            Console.WriteLine("\nEnter value of val1 :");
            val1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\nEnter value of val2 :");
            val2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nValue of variable val1 and is : {0}", val1);
            Console.WriteLine("\nValue of variable val2 and is : {0}", val2);
            Console.WriteLine("\n--------------------  public ConstructorDemo() End ------------------------------");
        }

        public ConstructorDemo(decimal val1,decimal val2)
        {
            Console.WriteLine("\n------------- public ConstructorDemo(decimal val1,decimal val2) Start---------------");
            this.d1 = val1;
            this.d2 = val2;
            Console.WriteLine("Value of variable val1 and is : {0}", d1);
            Console.WriteLine("Value of variable val1 and is : {0}", d2);
            Console.WriteLine("\n------------- ConstructorDemo(decimal val1,decimal val2) End ---------------");
        }
        public ConstructorDemo(int v1,int v2,int v3)
        {
            Console.WriteLine("\n------------- public ConstructorDemo(int val1,int val2,int val3) Start ---------------");

            this.val1 = v1;
            this.val2 = v2;
            this.val3 = v3;

            Console.WriteLine("Value of variable int val1 and is : {0}", val1);
            Console.WriteLine("Value of variable int val2 and is : {0}", val2);
            Console.WriteLine("Value of variable int val3 and is : {0}", val3);
            Console.WriteLine("\n------------- public ConstructorDemo(int val1,int val2,int val3) End ---------------");
        }

        // Copy constructor
        public ConstructorDemo(int a, ConstructorDemo constructorDemo)
        {
            Console.WriteLine("\n------------- public ConstructorDemo(ConstructorDemo constructorDemo) Start ---------------");
            int a1= a;
            this.copyVal1 = constructorDemo.val1;
            this.copyVal2 = constructorDemo.val2;
            this.copyVal3 = constructorDemo.val3;

            Console.WriteLine("Value of variable int val1 and is : {0}", a1);
            Console.WriteLine("Value of variable int val1 and is : {0}", copyVal1);
            Console.WriteLine("Value of variable int val2 and is : {0}", copyVal2);
            Console.WriteLine("Value of variable int val3 and is : {0}", copyVal3);

            Console.WriteLine("\n------------- public ConstructorDemo(ConstructorDemo constructorDemo) End ---------------");
        }

        static ConstructorDemo()
        {
            Console.WriteLine("\n------------- static ConstructorDemo() Start ---------------");
            Console.WriteLine("\nEnter First Name :");
            firstName = Console.ReadLine();
            Console.WriteLine("\nEnter Last Name :");
            lastName = Console.ReadLine();
            Console.WriteLine("\nFirst Name is : {0}", firstName);
            Console.WriteLine("\nLast Name is : {0}", lastName);
            Console.WriteLine("\n------------- static ConstructorDemo() End ---------------");
        }

        //private ConstructorDemo()
        //{
        //    Console.WriteLine("\n------------- private ConstructorDemo() Start ---------------");
        //    Console.WriteLine("\nThis is private constructor.");
        //    Console.WriteLine("\n------------- private ConstructorDemo() End ---------------");
        //}
    }
}
