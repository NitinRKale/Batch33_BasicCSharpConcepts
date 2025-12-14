using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.GenericDemo
{
    public class ListDemo
    {
        public void ShowListDemo()
        {
            // Create a generic list of integers
            List<int> numbersList = new List<int>();

            // Add elements
            numbersList.Add(10);
            numbersList.Add(20);
            numbersList.Add(30);
            numbersList.Add(40);
            numbersList.Add(50);
            numbersList.Add(60);
            numbersList.Add(70);
            numbersList.Add(45);
            numbersList.Add(55);
            numbersList.Add(65);
            numbersList.Add(75);

            Console.WriteLine("\n Initial Elements in List are :");
            PrintList(numbersList);

            //// Add multiple elements
            //numbersList.AddRange(new int[] { 80, 90,100 });
            //Console.WriteLine("\n After AddRange() Elements in List are :");
            //PrintList(numbersList);


            //// Insert element at specific index
            //numbersList.Insert(2, 25); // Insert 25 at index 2
            //Console.WriteLine("\n After Insert(2, 25) Elements in List are :");
            //PrintList(numbersList);


            //// Insert multiple elements at index
            //numbersList.InsertRange(3, new int[] { 26, 27 });
            //Console.WriteLine("\n After InsertRange() Elements in List are :");
            //PrintList(numbersList);

            //// Remove specific element
            //numbersList.Remove(20);
            //Console.WriteLine("\n After Remove(20) Elements in List are :");
            //PrintList(numbersList);

            //// Remove element at index
            //numbersList.RemoveAt(1);
            //Console.WriteLine("\n After RemoveAt(1) Elements in List are :");
            //PrintList(numbersList);


            //// Remove a range of elements
            //numbersList.RemoveRange(2, 2); // Removes 2 elements starting from index 2
            //Console.WriteLine("\n After RemoveRange(2, 2) Elements in List are :");
            //PrintList(numbersList);

            //// Check if element exists
            //bool contains30 = numbersList.Contains(230);
            //Console.WriteLine("\n Is List Contains(30) :{0}", contains30);


            //// Get index of element
            //int indexOf30 = numbersList.IndexOf(30);
            //Console.WriteLine("\n Indexof(30) :{0}", indexOf30);

            //// Sort the list
            //numbersList.Sort();
            //Console.WriteLine("\n After Sort() Elements in List are :");
            //PrintList(numbersList);

            //// Reverse the list
            //numbersList.Reverse();
            //Console.WriteLine("\n After Reverse() Elements in List are :");
            //PrintList(numbersList);


            //// Find first matching element
            //int found = numbersList.Find(x => x == 20);
            //Console.WriteLine("\n After Find() is that Element find? :{0}", found);


            //// Find all matching elements
            //List<int> foundAll = numbersList.FindAll(x => x > 30);
            //Console.WriteLine("\n After FindAll() is that Element find?");
            //foreach (int i in foundAll)
            //{
            //    Console.WriteLine(i);
            //}

            //// Check if any match exists
            //bool exists = numbersList.Exists(x => x == 50);
            //Console.WriteLine("\n After Exists(50) is that Element Exist? {0}", exists);

            //// Apply action to each element
            //numbersList.ForEach(x => Console.WriteLine($"Value: {x}"));

            //// Convert to array
            //int[] array = numbersList.ToArray();
            //Console.WriteLine("\n After ToArray() Elements in List are :");
            //foreach (var item in array)
            //{
            //    Console.WriteLine(item);
            //}


            //// Get count
            //Console.WriteLine($"Total Count Of collection : {numbersList.Count}");

            //// Capacity (optional)
            //Console.WriteLine($"Capacity: {numbersList.Capacity}");

            //// Trim excess capacity
            //numbersList.TrimExcess();

            //// Capacity (optional)
            //Console.WriteLine($"After TrimExcess() Capacity: {numbersList.Capacity}");

            // Clear all elements
            numbersList.Clear();

            // Final check
            Console.WriteLine($"Is list empty? {numbersList.Count == 0}");
        }

        static void PrintList(List<int> numbersList)
        {
            foreach (var item in numbersList)
            {
                Console.WriteLine(item);
            }
        }
    }
}
