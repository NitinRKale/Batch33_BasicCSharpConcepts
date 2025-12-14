using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.GenericDemo
{
    public class StackGenericDemo
    {
        public void ShowStackDemo()
        {
            // Create a Stack<string>
            Stack<string> students = new Stack<string>();


            ///LIFO
            // Push items
            students.Push("Nitin");
            students.Push("Nayan");
            students.Push("Sumit");
            students.Push("Amit");
            students.Push("Anil");
            students.Push("Sunil");
            students.Push("Datta");

            Console.WriteLine("\n Initial Stack Elements:");
            PrintStack(students);

            //// Peek - look at top item
            //Console.WriteLine($"\n Peek() Top student: {students.Peek()}");

            //// Pop - remove top item
            //Console.WriteLine($"\n Removing top Student: {students.Pop()}");
            //Console.WriteLine("\n\n Stack after Pop:");
            //PrintStack(students);

            //// Contains
            //Console.WriteLine($"\n Contains 'Nitin'? {students.Contains("Nitin")}");

            //// Count
            //Console.WriteLine($"\n Total students: {students.Count}");

            //// ToArray
            //string[] studentArray = students.ToArray();
            //Console.WriteLine("\n Stack copied to array:");
            //foreach (string student in studentArray)
            //    Console.WriteLine(student);


            //// TrimExcess
            //students.TrimExcess();
            //Console.WriteLine("\n TrimExcess called (no visible effect, but memory optimized)");

            // Clear
            students.Clear();
            Console.WriteLine($"\n After Clear(): Count = {students.Count}");
        }
        static void PrintStack(Stack<string> stack)
        {
            foreach (string item in stack)
            {
                Console.WriteLine(item);
            }
        }
    }
}
