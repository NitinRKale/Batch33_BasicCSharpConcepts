using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.CollectionsDemos
{
    internal class HashTableDemo
    {
        public void ShowHashTable()
        {
            // Create a Hashtable
            Hashtable students = new Hashtable();

            students.Add("1", "Nitin");
            students.Add("2", "Pankaj");
            students.Add("3", "Pravin");
            students.Add("4", "Sujeet");
            students.Add("5", "Priyanshu");
            students.Add("6", "Vijay");
            students.Add("7", "Vijay");

            Console.WriteLine("Initial students in Hashtable:");
            PrintHashtable(students);

            //// Access elements using key
            //Console.WriteLine("\nName of student[3]: " + students["3"]);

            //// Modify value
            //students["3"] = "Prashant";
            //Console.WriteLine("After Updated student[3]: " + students["3"]);

            //// ContainsKey
            //Console.WriteLine("\n Contains key '4'? " + students.ContainsKey("4"));

            //// ContainsValue
            //Console.WriteLine("Contains value 'Vijay123'? " + students.ContainsValue("Vijay123"));

            //// Remove an entry
            //students.Remove("7");
            //Console.WriteLine("\nAfter removing key '7':");
            //PrintHashtable(students);

            //// Count
            //Console.WriteLine("\nTotal entries: " + students.Count);

            //// Keys and Values
            //Console.WriteLine("\nAll Keys in Hashtable are:");
            //foreach (var key in students.Keys)
            //{
            //    Console.WriteLine(key);
            //}

            //Console.WriteLine("\nAll Values in Hashtable are:");
            //foreach (var value in students.Values)
            //{
            //    Console.WriteLine(value);
            //}

            //// Clone
            //Hashtable student2 = (Hashtable)students.Clone();
            //Console.WriteLine("\n After Cloned elements in student2:");
            //PrintHashtable(student2);

            //// Clear
            //students.Clear();
            //Console.WriteLine("\nAfter Clear:");
            //Console.WriteLine("Count: " + students.Count);
        }
        static void PrintHashtable(Hashtable table)
        {
            foreach (DictionaryEntry entry in table)
            {
                Console.WriteLine($"{entry.Key} --> {entry.Value}");
            }
        }

    }
}
