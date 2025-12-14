using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class UserDefinedFunction
    {
        int val1, val2, val3, val4, val5, val6;       

        public void GetDataFromUser()
        {
            Console.WriteLine("\n Enter value of var1 = ");
            val1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter value of var2 = ");
            val2 = Convert.ToInt32(Console.ReadLine());
            
        }
        public void CalculateAddition()
        {
            val3 = val1 + val2;
            Console.WriteLine("\n Addition of 2 numbers is : {0}", val3);
        }

        public int CalculateSubtraction()
        {
            val4 = val1 - val2;
           // Console.WriteLine("\n Subtraction of 2 numbers is : {0}", val4);
           return val4;
        }
        public void CalculateMultiplication(int a, int b)
        {
            val5 = a * b;
            Console.WriteLine("\n Multiplication of 2 numbers is : {0}", val5);
        }
        public int CalculateDivision(int a, int b)
        {
            val6 = a / b;
           // Console.WriteLine("\n Division of 2 numbers is : {0}", val6);
            return val6;
        }
    }
}

//static void main()-----> ShowOutput()
//ShowOutput() ---> ShowCalculateResult1();
//ShowCalculateResult1() ---> ShowCalculateResult2()


// Caller function ---> Called function

//1. Function with No Argument/Parameter and No Return Type --> GetDataFromUser(),CalculateAddition()
//2. Function with No Argument/Parameter but With Return Type
//3. Function with Argument/Parameter but No Return type-->  CalculateMultiplication()
//4. Function with Argument and With Return Type --> CalculateDivision()