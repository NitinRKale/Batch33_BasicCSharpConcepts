using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class DelegateDemo
    {
        // Step 1: Declare a delegate type
        public delegate void MyDelegate(string message);

        // Step 2: Create methods that match the delegate signature
        public static void ShowMessage(string msg)
        {
            Console.WriteLine("ShowMessage: " + msg);
        }

        public static void PrintUpperCase(string msg)
        {
            Console.WriteLine("PrintUpperCase: " + msg.ToUpper());
        }
    }

    public class MathDeleteDemo
    {
        // Step 1: Declare a delegate type that matches function signature
        public delegate int MathOperation(int x, int y);
        // Step 2: Create functions that match the delegate signature
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }
    }
}
