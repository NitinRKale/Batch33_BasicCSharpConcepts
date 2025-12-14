using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.GenericDemo
{
    public class QueueGenericDemo
    {
        public void ShowQueueDemo()
        {
            // Create a Queue<string> FIFO
            Queue<string> students = new Queue<string>();

            // Enqueue items
            students.Enqueue("Vijay");
            students.Enqueue("Ajay");
            students.Enqueue("Sanjay");
            students.Enqueue("Amit");
            students.Enqueue("Ravi");
            students.Enqueue("Raghav");
            students.Enqueue("Rishabh");
            students.Enqueue("Raghu");
            students.Enqueue("Vijay");
            students.Enqueue("Ajay");
            students.Enqueue("Sanjay");
            students.Enqueue("Amit");
            students.Enqueue("Ravi");
            students.Enqueue("Raghav");
            students.Enqueue("Rishabh");
            students.Enqueue("Raghu");

            Console.WriteLine("\n Initial Elements Queue:");
            PrintQueue(students);

            //// Peek - look at front item
            //Console.WriteLine($"\nAfter Peek() top element is: {students.Peek()}");

            //// Dequeue - remove front item
            //Console.WriteLine($"\n After Dequeue() top element removed: {students.Dequeue()}");
            //Console.WriteLine("\n Elements in Queue after Dequeue:");
            //PrintQueue(students);

            //// Contains
            //Console.WriteLine($"\nContains() 'Amit'? {students.Contains("Amit")}");
            //Console.WriteLine($"\nContains() 'AAAAAAA'? {students.Contains("AAAAAAA")}");

            //// Count
            //Console.WriteLine($"\n Total students Count: {students.Count}");

            //// ToArray
            //string[] studArray = students.ToArray();
            //Console.WriteLine("\n Queue copied to array:");
            //foreach (string student in studArray)
            //    Console.WriteLine(student);

            //// TrimExcess
            //students.TrimExcess();
            //Console.WriteLine("\n TrimExcess called (memory optimized)");

            // Clear
            students.Clear();
            Console.WriteLine($"\n After Clear(): Count = {students.Count}");
        }

        static void PrintQueue(Queue<string> queue)
        {
            foreach (string item in queue)
            {
                Console.WriteLine(item);
            }
        }

    }
}
