using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class AccessModifierDemo
    {
        protected int a, b, sum;

        public void ShowResult()
        {
            Console.WriteLine("Enter Value of a = ");
            a= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Value of b = ");
            b = Convert.ToInt32(Console.ReadLine());

            sum = a + b;
            Console.WriteLine("Sum is  = {0}",sum);
        }
    }
    public class ChildClass : AccessModifierDemo
    {
        int sub;
        public void ShowSubtraction()
        {
            sub = a - b;
            Console.WriteLine("Sub is = {0}", sub);
        }
    }

}
