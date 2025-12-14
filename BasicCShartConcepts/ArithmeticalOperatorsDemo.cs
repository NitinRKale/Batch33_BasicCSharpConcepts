using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class ArithmeticalOperatorsDemo
    {
        /// <summary>
        /// +  -    *   /   %
        /// </summary>

        int a = 100, b = 30, addition,subtraction,multiplication,division;
        int mod;
        public void ShowAddition()
        {
            addition = a + b;
            Console.WriteLine("Result of Arithmetic '+' operation is {0}", addition);
        }
        public void ShowSubtraction()
        {
            subtraction = a - b;
            Console.WriteLine("Result of Arithmetic '-' operation is {0}", subtraction);
        }
        public void ShowMultiplication()
        {
            multiplication = a * b;
            Console.WriteLine("Result of Arithmetic '*' operation is {0}", multiplication);
        }
        public void ShowDivision()
        {
            division = a / b;
            mod = a % b;
            Console.WriteLine("Result of Arithmetic '+' operation is {0}", division);
            Console.WriteLine("Result of Arithmetic '%' operation is {0}", mod);
        }

    }
}
