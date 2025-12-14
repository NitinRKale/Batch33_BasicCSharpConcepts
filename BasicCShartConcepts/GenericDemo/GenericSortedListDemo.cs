using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.GenericDemo
{
    public class GenericSortedListDemo
    {
        public void ShowSortedListDemo()
        {
            // Create a SortedList<int, string>
            SortedList<int, string> students = new SortedList<int, string>();

            // Add elements
            students.Add(103, "Amit");
            students.Add(101, "Sumit");
            students.Add(102, "Ajay");
            students.Add(104, "Sujay");
            students.Add(106, "Pranva");
            students.Add(105, "Amol");
            students.Add(107, "Suhas");

            Console.WriteLine("Initial SortedList:");
            PrintSortedList(students);

            //// Access by key
            //Console.WriteLine($"\nStudent with ID 101: {students[101]}");

            //// Update value
            //students[107] = "Sujay";
            //Console.WriteLine("\nAfter updating ID 102:");
            //PrintSortedList(students);

            //// TryGetValue
            //if (students.TryGetValue(104, out string name))
            //    Console.WriteLine($"\nStudent with ID 104: {name}");
            //else
            //    Console.WriteLine("\nID 104 not found using TryGetValue.");

            //// ContainsKey and ContainsValue
            //Console.WriteLine($"\nContains key 101? {students.ContainsKey(101)}");
            //Console.WriteLine($"Contains value 'Charlie'? {students.ContainsValue("Charlie")}");

            //// IndexOfKey and IndexOfValue
            //Console.WriteLine($"\nIndex of key 102: {students.IndexOfKey(102)}");
            //Console.WriteLine($"Index of value 'Amol': {students.IndexOfValue("Amol")}");

            //// Access by index
            //Console.WriteLine("\nAccessing by index:");
            //for (int i = 0; i < students.Count; i++)
            //{
            //    Console.WriteLine($"Index {i}: ID = {students.Keys[i]}, Name = {students.Values[i]}");
            //}

            //// Remove by key
            //students.Remove(103);
            //Console.WriteLine("\nAfter removing key 103:");
            //PrintSortedList(students);

            //// Remove by index
            //students.RemoveAt(0);
            //Console.WriteLine("\nAfter removing at index 0:");
            //PrintSortedList(students);

            //// Count
            //Console.WriteLine($"\nTotal students: {students.Count}");

            //// Clear
            //students.Clear();
            //Console.WriteLine($"\nAfter Clear(): Count = {students.Count}");
        }
        static void PrintSortedList(SortedList<int, string> list)
        {
            foreach (KeyValuePair<int, string> kvp in list)
            {
                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
            }
        }

    }
}
