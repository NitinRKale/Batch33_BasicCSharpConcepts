using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.CollectionsDemos
{
    internal class QueueDemo
    {
        public void ShowQueueDemo()
        {
            // Create a Queue
            Queue student = new Queue();

            // Enqueue: Add elements to the end
            student.Enqueue("Jay");
            student.Enqueue("Vijay");
            student.Enqueue("Ajay");
            student.Enqueue("Vikas");
            student.Enqueue("Amit");
            student.Enqueue("Sumit");
            student.Enqueue("Pooja");
            student.Enqueue("Jaymala");

            Console.WriteLine("Initial Queue:");
            PrintQueue(student);

            //// Peek: View the front element without removing
            //Console.WriteLine("\nPeek: " + student.Peek());

            //// Dequeue: Remove and return the front element
            //Console.WriteLine("Dequeue: " + student.Dequeue());
            //Console.WriteLine("\nQueue after Dequeue:");
            //PrintQueue(student);

            //// Contains: Check if an element exists
            //Console.WriteLine("\nContains 'Jay'? " + student.Contains("Jay"));
            //Console.WriteLine("\nContains 'JayRAm'? " + student.Contains("JayRAm"));

            //// Count: Number of elements
            //Console.WriteLine("\n Total Students: " + student.Count);

            //// Clone: Create a shallow copy
            //Queue student2 = (Queue)student.Clone();
            //Console.WriteLine("\nCloned Queue:");
            //PrintQueue(student2);

            //// ToArray: Convert to array
            //object[] taskArray = student.ToArray();

            //Console.WriteLine("\nQueue as Array:");
            //foreach (var item in taskArray)
            //{
            //    Console.WriteLine(item);
            //}

            // Clear: Remove all elements
            student.Clear();
            Console.WriteLine("\nAfter Clear:");
            Console.WriteLine("Count: " + student.Count);
        }
        static void PrintQueue(Queue queue)
        {
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
        }
    }
}
