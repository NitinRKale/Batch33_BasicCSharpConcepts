using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.CollectionsDemos
{
    public class SortedListDemo
    {
        public void ShowSortedListDemo()
        {

            // Create a SortedList
            SortedList<int, string> students = new SortedList<int, string>();

            // Add elements using Add()
            students.Add(102, "Nitin");
            students.Add(101, "Rahul");
            students.Add(104, "Pooja");
            students.Add(103, "Sagar");
            students.Add(107, "Vinayak");
            students.Add(105, "Kiran");
            students.Add(106, "Rohit");
            students.Add(108, "Rohit");

            Console.WriteLine("Initial Itesms in SortedList collection:");
            PrintSortedList(students);

            ////Access elements using indexer
            //Console.WriteLine($"\nStudent with ID 105: {students[105]}");

            //// Update value using indexer
            //students[101] = "Sumit";
            //Console.WriteLine("\nAfter updating ID 101:");
            //PrintSortedList(students);

            // ContainsKey()
            //Console.WriteLine($"\nContains key 1004? {students.ContainsKey(1004)}");

            // ContainsValue()
            //Console.WriteLine($"\n Contains value 'Amit'? {students.ContainsValue("Amit")}");

            //// Remove by key
            //students.Remove(102);
            //Console.WriteLine("\nAfter removing key 102:");
            //PrintSortedList(students);

            //// RemoveAt(index)
            //students.RemoveAt(0);
            //Console.WriteLine("\nAfter removing at index 0:");
            //PrintSortedList(students);

            //// TryGetValue()
            //if (students.TryGetValue(103, out string name))
            //{
            //    Console.WriteLine($"\nTryGetValue for key 103: {name}");
            //}

            //// Keys and Values collections
            //Console.WriteLine("\nAll Keys:");
            //foreach (var key in students.Keys)
            //{
            //    Console.WriteLine(key);
            //}

            //Console.WriteLine("\nAll Values:");
            //foreach (var value in students.Values)
            //{
            //    Console.WriteLine(value);
            //}                

            //// IndexOfKey()
            //int index = students.IndexOfKey(104);
            //Console.WriteLine($"\nIndex of key 104: {index}");

            //// IndexOfValue()
            //int index = students.IndexOfValue("Kiran");
            //Console.WriteLine($"Index of value 'Kiran': {index}");

            // Count
            Console.WriteLine($"\nTotal elements: {students.Count}");

            
            // Clear()
            students.Clear();
            Console.WriteLine("\nAfter clearing:");
            Console.WriteLine($"Count: {students.Count}");
        }

        static void PrintSortedList(SortedList<int, string> list)
        {
            foreach (var kvp in list)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }

    }
}
