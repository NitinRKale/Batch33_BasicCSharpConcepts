using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Inheritance
{
    public class HierarchicalInheritanceBase
    {
        protected int a, b;

        public void GetUserInputForParentClass()
        {
            Console.WriteLine("Enter value for a:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value for b:");
            b = Convert.ToInt32(Console.ReadLine());
        }
        public void ShowSquare()
        {
            Console.WriteLine("Square of a is : {0}", (a * a));
            Console.WriteLine("Square of b is : {0}", (b * b));
        }
        public void ShowCube()
        {
            Console.WriteLine("Cube of a is : {0}", (a * a * a));
            Console.WriteLine("Cube of b is : {0}", (b * b * b));
        }
    }

    public class CalculateArithmeticalAddition : HierarchicalInheritanceBase
    {
        int addition;
        public void GetUserInputForAddition()
        {
            Console.WriteLine("Enter value for a:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value for b:");
            b = Convert.ToInt32(Console.ReadLine());
        }
        public void CaculateAddition()
        {
            addition = a + b;
            Console.WriteLine("Addition of two numbsers is : {0}", addition);
        }
    }
    public class CaculateArithmeticalSubtraction : HierarchicalInheritanceBase
    {
        int subtraction;
        public void GetUserInputForSubtraction()
        {
            Console.WriteLine("Enter value for a:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value for b:");
            b = Convert.ToInt32(Console.ReadLine());
        }
        public void CaculateSubtractions()
        {
            subtraction = a - b;
            Console.WriteLine("Subtraction of two numbsers is : {0}", subtraction);
        }
    }
    public class CalculateArithmeticalMultiplication : HierarchicalInheritanceBase
    {
        int multiplication;
        public void GetUserInputForMultiplication()
        {
            Console.WriteLine("Enter value for a:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value for b:");
            b = Convert.ToInt32(Console.ReadLine());
        }
        public void CaculateMultiplications()
        {
            multiplication = a * b;
            Console.WriteLine("Multiplication of two numbsers is : {0}", multiplication);
        }
    }
    public class CalculateArithmeticalDivision : HierarchicalInheritanceBase
    {
        int division;
        public void GetUserInputForDivision()
        {
            Console.WriteLine("Enter value for a:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value for b:");
            b = Convert.ToInt32(Console.ReadLine());
        }
        public void CaculateDivisions()
        {
            division = a / b;
            Console.WriteLine("Division of two numbsers is : {0}", division);
        }
    }
}
