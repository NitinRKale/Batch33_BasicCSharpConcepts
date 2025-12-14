using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class AsignmentOperatorDemo
    {
        int a=100,b =120;

        public void ShowArighmeticalAsign()
        {
            a = 120;
            Console.WriteLine("value of a is : {0}", a);
        }
        public void ShowAddAndAssign()
        {
            b += a;
            Console.WriteLine("value of [+=] is : {0}",b);
        }

        public void ShowSubtractAndAsing()
        {
            b -= a;
            Console.WriteLine("value of [-=] is : {0}", b);
        }
        public void ShowMultiplyAndAssign()
        {
            b *= a;
            Console.WriteLine("Value of [*=] is : {0}",b);
        }
        public void ShowDivisionAndAsign()
        {
            b /= a; 
            Console.WriteLine("Value of  [/=] is : {0}",b);
        }

        public void ShowModAndAsign()
        {
            b %= a;
            Console.WriteLine("Value of [%=] is : {0}",b);
        }

        public void ShowTernaryOperator()
        {
            string result = b > a ? "b is greater" : "a is greater";
            Console.WriteLine("Value in variable result is :  {0}",result);
        }
    }
}
