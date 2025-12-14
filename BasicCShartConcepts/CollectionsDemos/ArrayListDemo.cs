using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.CollectionsDemos
{
    public class ArrayListDemo
    {
        //ArrayList ar1 = new ArrayList();
        //ArrayList ar2 = new ArrayList();
        public void ShowArrayListDemo()
        {
            // Create an ArrayList
            ArrayList cities = new ArrayList();

            // Add elements
            cities.Add("Pune");
            cities.Add("Mumbai");
            cities.Add("Chennai");
            cities.Add("Chennai");
            cities.Add("Chennai");

            //city.Add(110); // Mixed types allowed
            //city.Add(DateTime.Now);


            Console.WriteLine("\n Initial Elements in ArrayList are :");
            PrintArrayList(cities);


            // AddRange: Add multiple elements
            string[] moreCities = { "Latur", "Ausa","Solapur","Kolhapur"};
            cities.AddRange(moreCities);

            Console.WriteLine("\n After AddRange Cities are:");
            PrintArrayList(cities);

            // Insert: Add at specific index
            cities.Insert(0, "Delhi");
            Console.WriteLine("\n After Insert at index 0:");
            PrintArrayList(cities);

            // InsertRange: Add multiple at index
            ArrayList city2 = new ArrayList() { "Nashik", "Nagar","Sangli" };
            cities.InsertRange(0, city2);

            //Console.WriteLine("\nAfter InsertRange at index 0:");
            //PrintArrayList(cities);

            //// Remove: Remove specific item
            //cities.Remove("Latur");

            //Console.WriteLine("\n After Remove 'Latur':");
            //PrintArrayList(cities);

            //// RemoveAt: Remove by index
            //cities.RemoveAt(0);

            //Console.WriteLine("\nAfter RemoveAt index 0:");
            //PrintArrayList(cities);

            //// RemoveRange: Remove multiple items
            //cities.RemoveRange(2, 2);

            //Console.WriteLine("\nAfter RemoveRange (2 items from index 2):");
            //PrintArrayList(cities);

            // Contains: Check existence
            //Console.WriteLine("\n Contains 'Satara'? " + cities.Contains("Satara"));

            // // IndexOf: Find index
            //// Console.WriteLine("Index of 'Mumbai': " + cities.IndexOf("Mumbai"));

            // // Count: Number of elements
            // Console.WriteLine("Total items: " + cities.Count);

            // // Sort: Sort alphabetically (only if all elements are comparable)
            // cities.Sort();

            // Console.WriteLine("\n After Sort:");
            // PrintArrayList(cities);

            // // Reverse: Reverse order
            // cities.Reverse();

            // Console.WriteLine("\nAfter Reverse:");
            // PrintArrayList(cities);

            //// Clone: Create a shallow copy
            //ArrayList clonedList = (ArrayList) cities.Clone();
            //Console.WriteLine("\n Cloned ArrayList:");
            //PrintArrayList(clonedList);

            //// ToArray: Convert to array
            //object[] arrayVersion = cities.ToArray();
            //Console.WriteLine("\n Array version:");
            //foreach (var item in arrayVersion)
            //{
            //    Console.WriteLine(item);
            //}

            // Clear: Remove all elements
            cities.Clear();
            Console.WriteLine("\n After Clear:");
            Console.WriteLine("Count: " + cities.Count);

            #region Comment Code
            /*
            ar1.Add(10);
            ar1.Add(20);
            ar1.Add(30);
            ar1.Add(30);
            ar1.Add(40);
            ar1.Add(50);
            ar1.Add(60);
            ar1.Add(70);
            ar1.Add(80);
            ar1.Add(90);
            ar1.Add(100);

            Console.WriteLine("Elemements in ArrayList are: ");
            foreach(int i in ar1)
            {
                Console.WriteLine(i);
            }

           int capacity= ar1.Capacity;
           Console.WriteLine("Capacity Of Arraylist is = {0}",capacity);

            int arrCount = ar1.Count;
            Console.WriteLine("Count Of Arraylist is = {0}", arrCount);
           
            bool isFixedSize = ar1.IsFixedSize;
            Console.WriteLine("IsFixed Size Of Arraylist? = {0}", isFixedSize);

            bool isReadOnly = ar1.IsReadOnly;
            Console.WriteLine("IsReadOnly Arraylist? = {0}", isReadOnly);

            //ar1.Clear();
            //Console.WriteLine("After Clear() Elements in ar1:{0}", ar1.Count);

            // Create a read-only wrapper
            ar2 = ArrayList.ReadOnly(ar1);

            Console.WriteLine("Is ReadOnly: " + ar2.IsReadOnly); // True

            // Trying to modify the read-only list will throw an exception
            try
            {
                ar2.Add("Cherry"); // Not allowed
            }
            catch (Exception ex)
            {
                Console.WriteLine("Modification failed: " + ex.Message);
            }
            */
            #endregion Comment code

        }
        static void PrintArrayList(ArrayList cities)
        {
            foreach (var city in cities)
            {
                Console.WriteLine(city);
            }
        }
    }
}
