using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.CollectionsDemos
{
    public class StackDemo
    {
        public void ShowStackDemo()
        {
            // Create a Stack
            Stack student = new Stack();

            // Push elements onto the stack
            student.Push("Nitin");
            student.Push("Nayan");
            student.Push("Kiran");
            student.Push("Vinay");
            student.Push("Vinayak");
            student.Push("Kumar1");
            student.Push("Vinay1");
            student.Push("Vinayak1");
            student.Push("Kumar2");
            student.Push("Kumar3");

            Console.WriteLine("Stack after initial pushing elements:");
            PrintStack(student);

            //// Peek at the top element
            //Console.WriteLine("\nPeek: " + student.Peek()); // Kiran

            //// Pop the top element
            //Console.WriteLine("Pop: " + student.Pop()); // Kumar

            //Console.WriteLine("\nStack after popping one element:");
            //PrintStack(student);

            //// Pop the top element
            //Console.WriteLine("Pop: " + student.Pop()); // Kumar

            //Console.WriteLine("\nStack after popping one element:");
            //PrintStack(student);

            //// Check if an element exists
            //Console.WriteLine("\nContains 'Vijay'? " + student.Contains("Vijay")); // FALSE
            //Console.WriteLine("Contains 'Kiran'? " + student.Contains("Kiran")); // TRUE

            //// Convert to array
            //object[] stackArray = student.ToArray();
            //Console.WriteLine("\nStack as array:");
            //foreach (var item in stackArray)
            //{
            //    Console.WriteLine(item);
            //}

            //// Count elements
            //Console.WriteLine("\nCount: " + student.Count);

            //// Clear the stack
            //student.Clear();
            //Console.WriteLine("\nStack after Clear():");
            //Console.WriteLine("Count: " + student.Count); // 0

            Console.WriteLine("\n\n Pop Operation");

            while(student.Count>0)
            {
                Console.WriteLine("Element removed from stack {0}", student.Pop());
            }
            Console.WriteLine("\n\n After Pop() total count is {0}", student.Count);
        }
        static void PrintStack(Stack stack)
        {
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
        }
    }
}
