using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.GenericDemo
{
    public class DictionaryDemo
    {
        public void ShowDictionaryDemo()
        {
            // Create a Dictionary with string keys and int values
            Dictionary<int, string> cities = new Dictionary<int, string>();

            // Add key-value pairs
            cities.Add(1,"Pune");
            cities.Add(2, "Mumbai");
            cities.Add(3, "Thane");
            cities.Add(4, "Nagar");
            cities.Add(5, "Solapur");
            cities.Add(6, "Satara");

            Console.WriteLine("\nInitial cities in Dictionary:");
            PrintDictionary(cities);

            //// Access value by key
            Console.WriteLine($"\nGet cities by Indexer: {cities[2]}");

            //// Update value
            //cities[5] = "Delhi";
            //Console.WriteLine("\nAfter Modify cities in Dictionary:");
            //PrintDictionary(cities);

            //// Check if key exists
            //bool hasSatara = cities.ContainsKey(6);
            //Console.WriteLine("\n Is Dictionary ContainsKey(6) ? Satara:{0}", hasSatara);


            ////Check if value exists
            //bool hasMumbai = cities.ContainsValue("Mumbaaaaaaaai");
            //Console.WriteLine("\n Is Dictionary ContainsValue() ? Mumbai:{0}", hasMumbai);

            //// Remove by key
            //cities.Remove(6);
            //Console.WriteLine("\nAfter Remove(6) cities in Dictionary:");
            //PrintDictionary(cities);

            //// TryGetValue (safe access)
            //if (cities.TryGetValue(5, out string city))
            //{
            //    Console.WriteLine($"city: {city}");
            //}

            //// Count
            //Console.WriteLine($"Total entries: {cities.Count}");

            //// Keys collection
            //Console.WriteLine("\n All keys in Dictionary:");
            //foreach (int key in cities.Keys)
            //{
            //    Console.WriteLine(key);
            //}

            //// Values collection
            //Console.WriteLine("All values in Dictionary:");
            //foreach (string value in cities.Values)
            //{
            //    Console.WriteLine(value);
            //}

            //// Clear all entries
            //cities.Clear();

            //// Final check
            //Console.WriteLine($"Is dictionary empty? {cities.Count == 0}");
        }

        static void PrintDictionary(Dictionary<int,string> cities)
        {
            foreach (KeyValuePair<int,string> kvp in cities)
            {
                Console.WriteLine($"{kvp.Key} --> {kvp.Value}");
            }
        }

    }
}
