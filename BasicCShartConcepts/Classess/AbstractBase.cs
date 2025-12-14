using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Classess
{

    public abstract class ArithmeticalOperationsBase
    {
        public int val1, val2;
        const int aa = 0;

        public string EmployeeName { get; set; }

        public void ShowMessageFromBaseClass()
        {
            Console.WriteLine("\n This is ShowMessageFromBaseClass method of ArithmeticalOperationsBase class.");
        }

        public abstract void GetValuesFromUser();      

        public virtual  void ShowMessageFromBaseClassVirtual()
        {
            Console.WriteLine("\n This is ShowMessageFromBaseClassVirtual method of ArithmeticalOperationsBase class.");
        }
    }
    public class CalculateAddition : ArithmeticalOperationsBase
    {
        int add;
        public override void GetValuesFromUser()
        {
            Console.WriteLine("\n\n This is CalculateAddition Class and we are doing Addition Operation here.");
            Console.WriteLine("\n Enter value of val1 = ");
            val1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter value of val2 = ");
            val2 = Convert.ToInt32(Console.ReadLine());
        }
        public void ShowAddition()
        {
            add = val1 + val2;
            Console.WriteLine("\n Addition of 2 numbers is: {0}", add);
        }

        public override void ShowMessageFromBaseClassVirtual()
        {
            base.ShowMessageFromBaseClassVirtual();
            Console.WriteLine("\n This is ShowMessageFromBaseClassVirtual method of CalculateAddition class.");
        }
    }

    public class CalculateSubtraction : ArithmeticalOperationsBase
    {
        int sub;
        public override void GetValuesFromUser()
        {
            Console.WriteLine("\n\n This is CalculateSubtraction Class and we are doing Subtraction Operation here.");
            Console.WriteLine("\n Enter value of val1 = ");
            val1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter value of val2 = ");
            val2 = Convert.ToInt32(Console.ReadLine());
        }
        public void ShowSubtraction()
        {
            sub = val1 - val2;
            Console.WriteLine("\n Subtraction of 2 numbers is: {0}", sub);
        }
    }

    public class CalculateMultiplication : ArithmeticalOperationsBase
    {
        int mul;
        public override void GetValuesFromUser()
        {
            Console.WriteLine("\n\n This is CalculateMultiplication Class and we are doing Multiplication Operation here.");
            Console.WriteLine("\n Enter value of val1 = ");
            val1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter value of val2 = ");
            val2 = Convert.ToInt32(Console.ReadLine());
        }
        public void ShowMultiplication()
        {
            mul = val1 * val2;
            Console.WriteLine("\nMultiplication of 2 numbers is: {0}", mul);
        }
    }

}
