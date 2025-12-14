using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Inheritance
{
    public abstract class CalculateAddition
    {
        public abstract void funGetValueForAddition();
        public abstract void funCalculateAddition();
    }

    public interface ICalculateSubtraction
    {
        void funGetValueForSubtraction();
        void funCalculateSubtraction();
    }

    public interface ICalculateMultiplication
    {
        void funGetValueForMultiplication();
        void funCalculateMultiplication();
    }

    public interface ICalculateDivision
    {
        void funGetValueForDivision();
        void funCalculateDivision();
    }

    public class ImplementMultipleInheritance : CalculateAddition, ICalculateSubtraction, ICalculateMultiplication, ICalculateDivision
    {
        int value1, value2, additionResult, subtractionResult, multiplicationResult, divisionResult;

        public override void funGetValueForAddition()
        {
            Console.WriteLine("Enter First Value for Addition = ");
            value1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter Second Value for Addition");
            value2 = Convert.ToInt32(Console.ReadLine());           
        }
        public override void funCalculateAddition()
        {
            additionResult = value1 + value2;
            Console.WriteLine("\n Addition Result is : " + additionResult);
        }


        public void funGetValueForSubtraction()
        {
            Console.WriteLine("Enter First Value for Subtraction = ");
            value1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter Second Value for Subtraction");
            value2 = Convert.ToInt32(Console.ReadLine());
        }
        public void funCalculateSubtraction()
        {
            subtractionResult = value1 - value2;
            Console.WriteLine("\n Subtractoin Result is : " + subtractionResult);
        }


        public void funGetValueForMultiplication()
        {
            Console.WriteLine("Enter First Value for Multiplication = ");
            value1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter Second Value for Multiplication");
            value2 = Convert.ToInt32(Console.ReadLine());
        }
        public void funCalculateMultiplication()
        {
            multiplicationResult = value1 * value2;
            Console.WriteLine("\n Multiplication Result is : " + multiplicationResult);
        }


        public void funGetValueForDivision()
        {
            Console.WriteLine("Enter First Value for Division = ");
            value1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter Second Value for Division");
            value2 = Convert.ToInt32(Console.ReadLine());
        }
        public void funCalculateDivision()
        {
            divisionResult = value1 / value2;
            Console.WriteLine("\n Division Result is : " + divisionResult);
        }
    }
}
