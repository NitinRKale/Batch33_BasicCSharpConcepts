using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class RelationalOperatorDemo
    {
        int a, b;

        //Less than <
        // Less than Equal <=
        // Greater >
        // Greater than Equal >=
        // Not Equal !=
        public void CheckLessThan()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());
            if (a < b)
            {
                Console.WriteLine("[CheckLessThan] [TRUE] a is Less than b value of a={0} AND value of b={1}", a, b);
            }
            else
            {
                Console.WriteLine("[CheckLessThan] [FALSE] b is Less than a value of a={0} AND value of b={1}", a, b);
            }
        }
        public void CheckLessThanEqual()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());
            if (a <= b)
            {
                Console.WriteLine("[CheckLessThan] [TRUE] a is Less than or Equal to b value of a={0} AND value of b={1}", a, b);
            }
            else
            {
                Console.WriteLine("[CheckLessThan] [FALSE] b is Less than or Equal a value of a={0} AND value of b={1}", a, b);
            }

        }
        public void CheckGreaterThan()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());
            if (a > b)
            {
                Console.WriteLine("[CheckLessThan] [TRUE] a is greater than b value of a={0} AND value of b={1}", a, b);
            }
            else
            {
                Console.WriteLine("[CheckLessThan] [FALSE] b is greater than a value of a={0} AND value of b={1}", a, b);
            }
        }
        public void CheckGreaterThanEqual()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());
            if (a >= b)
            {
                Console.WriteLine("[CheckLessThan] [TRUE] a is greater or Equal to b value of a={0} AND value of b={1}", a, b);
            }
            else
            {
                Console.WriteLine("[CheckLessThan] [FALSE] b is greater or Equal to a value of a={0} AND value of b={1}", a, b);
            }

        }

        public void CheckEqualToEqual()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());
            if (a == b)
            {
                Console.WriteLine("[CheckLessThan] [TRUE] a is Equal to b --> value of a={0} AND value of b={1}", a, b);
            }
            else
            {
                Console.WriteLine("[CheckLessThan] [FALSE] a is not Equal to b ---> value of a={0} AND value of b={1}", a, b);
            }
        }

        public void CheckNotEqual()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());
            if (a != b)
            {
                Console.WriteLine("[CheckLessThan] [TRUE] a NOT Equal to b --> value of a={0} AND value of b={1}", a, b);
            }
            else
            {
                Console.WriteLine("[CheckLessThan] [FALSE] a is Equal to b ---> value of a={0} AND value of b={1}", a, b);
            }
        }
    }
}
