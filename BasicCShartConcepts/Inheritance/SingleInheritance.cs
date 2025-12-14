using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Inheritance
{
    public class SingleInheritanceParent
    {
        public int a, b;
        public void GetUserInput()
        {
            Console.WriteLine("Enter value for a:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value for b:");
            b = Convert.ToInt32(Console.ReadLine());
        }
    }
    public class SingleInheritanceChild : SingleInheritanceParent
    {
        int add,sub,mul,div;
        public void CalculateAddition()
        {
            add = a + b;
            Console.WriteLine("Addition of two numbsers is : {0}",add);             
        }
        public void CalculateSubtraction()
        {
            sub = a - b;
            Console.WriteLine("Subtraction of two numbsers is : {0}", sub);
        }
        public void CalculateMultiplication()
        {
            mul = a * b;
            Console.WriteLine("Multiplication of two numbsers is : {0}", mul);
        }
        public void CalculateDivision()
        {
            div = a/b;
            Console.WriteLine("Division of two numbsers is : {0}", div);
        }
    }
}
