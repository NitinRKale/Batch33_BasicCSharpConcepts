using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class LogicalOperators
    {
        int a, b, c, d, e;


        public void GetVariableData()
        {
            Console.WriteLine("Enter value of a = ");
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value of b = ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of c = ");
            c = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of d = ");
            d = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of e = ");
            e = Convert.ToInt32(Console.ReadLine());
        }

        public void UseLogicalANDOperator()
        {
            if(a==b && a==c && a==d && a==e)
            {
                Console.WriteLine("All are equal");
            }
            else
            {
                Console.WriteLine("Something went wrong... someone is not equal..... try again.");
            }
        }

        public void UseLogicalOROperator()
        {
            if(a==b || a==c ||  a==d || a==e)
            {
                Console.WriteLine("[Logical OR] Condition TRUE");
            }
            else
            {
                Console.WriteLine("[Logical OR] Condition FALSE");
            }
        }
       
    }
}
