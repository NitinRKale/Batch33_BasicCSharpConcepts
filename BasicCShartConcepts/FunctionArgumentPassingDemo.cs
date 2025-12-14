using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class FunctionArgumentPassingDemo
    {
        //by Value
        public void ShowCallByValue(int val1, int val2)
        {
            Console.WriteLine("*********** Call By Value Inside ShowCallByValue Method ***************");
            val1 = val1 + 10;
            val2 = val2 + 20;
            Console.WriteLine("Inside ShowCallByValue Method");
            Console.WriteLine("Value of val1: " + val1);
            Console.WriteLine("Value of val2: " + val2);
        }

        //by Reference
        public void ShowCallByReference(ref int val1, ref int val2)
        {
            Console.WriteLine("*********** Call By Reference Inside ShowCallByReference Method ***************");
            val1 = val1 + 10;
            val2 = val2 + 20;
            Console.WriteLine("Inside ShowCallByReference Method");
            Console.WriteLine("Value of val1: " + val1);
            Console.WriteLine("Value of val2: " + val2);
        }

        //default parameter
        public void ShowDefaultParameter(int val1, int val2,int val3=300, int val4 =100)
        {
            Console.WriteLine("*********** Default Parameter Inside ShowDefaultParameter Method ***************");
            val1 = val1;
            val2 = val2;
            val3 = val3;
            val4 = val4;

            Console.WriteLine("Inside ShowDefaultParameter Method");
            Console.WriteLine("Value of val1: " + val1);
            Console.WriteLine("Value of val2: " + val2);
            Console.WriteLine("Value of val1: " + val3);
            Console.WriteLine("Value of val2: " + val4);
        }

        //out parameter
        public void ShowOutParameter(out int val1, int val2, out int val3, out int val4, out int val5)
        {
            Console.WriteLine("*********** Out Parameter Inside ShowOutParameter Method ***************");
            val1 = 500;
           // val2 = 600;
            val3 = 700;
            val4 = 800;
            val5 = 900;

            Console.WriteLine("Inside ShowOutParameter Method");
            Console.WriteLine("Value of val1: " + val1);
            Console.WriteLine("Value of val2: " + val2);
            Console.WriteLine("Value of val3: " + val3);
            Console.WriteLine("Value of val4: " + val4);
            Console.WriteLine("Value of val5: " + val5);
        }


        //Named parameter
        public void ShowNamedParameter(int empid, string firstname, string lastname, string address)
        {
            Console.WriteLine("*********** Named Parameter Inside ShowNamedParameter Method ***************");
             
            Console.WriteLine("Inside ShowNamedParameter Method");
            Console.WriteLine("Value of val1: " + empid);
            Console.WriteLine("Value of val2: " + firstname);
            Console.WriteLine("Value of val3: " + lastname);
            Console.WriteLine("Value of val4: " + address);
        }

    }
}
