using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class MethodArgumentPassingDemo
    {
        public void ShowCallByValue(int val)
        {
            Console.WriteLine("************* Call By Value Demo  **************");
            val += 1;
            Console.WriteLine("Value after increment Inside method: " + val);
        }

        public void ShowCallByRef(ref int val)
        {
            Console.WriteLine("************* Call By ref Demo  **************");
            val += 1;
            Console.WriteLine("Value after increment Inside method: " + val);
        }

        public void ShowDefaultParam(int val1=10, int val2=20)
        {
            Console.WriteLine("************* Default param Demo  **************");
            Console.WriteLine("Value of val1 Inside method: " + val1);
            Console.WriteLine("Value of val2 Inside method: " + val2);
        }

        public void ShowOutParam(out int val1, out int val2)
        {
            Console.WriteLine("************* Out param Demo  **************");
            val1 = 100;
            val2 = 200;
            Console.WriteLine("Value after assignment Inside method: " + val1);
            Console.WriteLine("Value after assignment Inside method: " + val2);
        }

        public void ShowNamedParam(int empId=1,string firstName = "Nitin", string lastName="Kale")
        {
            Console.WriteLine("************* Named param Demo  **************");
            Console.WriteLine("EmpId Inside NamedParam: " + empId);
            Console.WriteLine("First Name Inside NamedParam: " + firstName);
            Console.WriteLine("Last Name Inside NamedParam: " + lastName);
        }

        public void ShowNamedParam1(int empId, string firstName, string lastName)
        {
            Console.WriteLine("************* Named param Demo  **************");
            Console.WriteLine("EmpId Inside NamedParam: " + empId);
            Console.WriteLine("First Name Inside NamedParam: " + firstName);
            Console.WriteLine("Last Name Inside NamedParam: " + lastName);
        }


        // 1. Value Parameter
        public void ValueParam(int number)
        {
            number += 10;
            Console.WriteLine("Inside ValueParam: " + number);
        }

        // 2. Reference Parameter (ref)
        public void RefParam(ref int number)
        {
            number += 10;
            Console.WriteLine("Inside RefParam: " + number);
        }

        // 3. Output Parameter (out)
        public void OutParam(out int number)
        {
            number = 100; // Must assign before use
            Console.WriteLine("Inside OutParam: " + number);
        }

        // 4. Optional Parameter
        public void OptionalParam(string name = "Guest")
        {
            Console.WriteLine("Hello, " + name);
        }

        // 5. Named Parameter
        public void NamedParam(string name, int age)
        {
            Console.WriteLine($"{name} is {age} years old.");
        }

        // 6. Params Parameter
        public void ParamsParam(params int[] numbers)
        {
            Console.WriteLine("Numbers passed:");
            foreach (int num in numbers)
                Console.Write(num + " ");
            Console.WriteLine();
        }

        // 7. In Parameter (Read-only reference)
        public void InParam(in int number)
        {
            Console.WriteLine("Inside InParam: " + number);
            // number += 10; // ❌ Error: Cannot modify 'in' parameter
        }

    }
}
