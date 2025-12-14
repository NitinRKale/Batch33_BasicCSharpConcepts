using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Classess
{
    public static class UserDefinedStaticClass
    {
        static int a,b;

        static UserDefinedStaticClass()
        {
            Console.WriteLine("This message print from Static Constructor");
        }

        public static int ValA { get; set; }

        public static int ValB { get; set; }

        public static void GetValueFromUser()
        {
            Console.WriteLine("Enter value of a =");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter value of b =");
            b = Convert.ToInt32(Console.ReadLine());

            if (a!= 0 && b!=0)
            {
                ValA = a;
                ValB = b;
            }
        }

        public static void ShowSquare()
        {
            Console.WriteLine("\n Square of 2 numbers is: {0}",(ValA*ValB));
        }
        public static void ShowValuesToUser()
        {
            Console.WriteLine("Value of a is ={0}", ValA);
            Console.WriteLine("Value of b is ={0}", ValB);
        }
    }
}
