using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class AsignmentOperator
    {

        int a=10,b=20,c=30,d=40,e=50;

        public void CalculateAsignment()
        {
            a += a;
            Console.WriteLine(" [+=] Result is {0}",a);

            b -= b;
            Console.WriteLine(" [-=] Result is {0}", b);

            c *= c;
            Console.WriteLine(" [*=] Result is {0}", c);

            d /= d;
            Console.WriteLine(" [/=] Result is {0}", d);

            e %= e;
            Console.WriteLine(" [%=] Result is {0}", e);
        }
    }
}
