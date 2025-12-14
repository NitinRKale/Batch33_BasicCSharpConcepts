using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.GenericDemo
{
    public class HashsetGenericDemo
    {
        public void ShowHashsetDemo()
        {
            // Create a HashSet<string>
            HashSet<string> students = new HashSet<string>();

            // Add elements
            students.Add("Nitin");
            students.Add("Nayan");
            students.Add("Ravi");
            students.Add("Raghu");
            students.Add("Amar");
            students.Add("Rohit");
            students.Add("Shubham");
            students.Add("Raju");
            students.Add("Rohit"); // Duplicate, will be ignored
            students.Add("Raju"); // Duplicate, will be ignored

            Console.WriteLine("\n Initial elements in HashSet are:");
            PrintHashSet(students);

            //// Contains
            //Console.WriteLine($"\n Contains 'Shubham'? {students.Contains("Shubham")}");
            //Console.WriteLine($"\n Contains 'Santosh'? {students.Contains("Santosh")}");

            //// Remove
            //students.Remove("Raju");
            //Console.WriteLine("\n After removing 'Raju':");
            //PrintHashSet(students);

            //// Count
            //Console.WriteLine($"\n Total students: {students.Count}");

            //// CopyTo
            //string[] studArray = new string[students.Count];
            //students.CopyTo(studArray);
            //Console.WriteLine("\n Copied to array:");
            //foreach (string stud in studArray)
            //    Console.WriteLine(stud);

            //// TrimExcess
            //students.TrimExcess();
            //Console.WriteLine("\n TrimExcess called for memory optimization purpose");

            ////// Set operations
            //HashSet<string> student2 = new HashSet<string>();
            //student2.Add("Ram");
            //student2.Add("Shyam");
            //student2.Add("Gopal");

            //students.UnionWith(student2);
            //Console.WriteLine("\n After UnionWith stud2:");
            //PrintHashSet(students);

            ////students.IntersectWith(new HashSet<string> { "Ram", "Shyam" });
            ////Console.WriteLine("\n After IntersectWith ['Ram', 'Shyam']:");
            ////PrintHashSet(students);

            //students.ExceptWith(new HashSet<string> { "Gopal" });
            //Console.WriteLine("\n After ExceptWith ['Gopal']:");
            //PrintHashSet(students);

            // Clear
            students.Clear();
            Console.WriteLine($"\n After Clear(): Count = {students.Count}");
        }

        static void PrintHashSet(HashSet<string> set)
        {
            foreach (string item in set)
            {
                Console.WriteLine(item);
            }
        }
    }
}




































































//// Set comparisons
//HashSet<string> testSet = new HashSet<string> { "Banana" };
//Console.WriteLine($"\n📐 IsSubsetOf ['Banana', 'Mango']? {testSet.IsSubsetOf(tropical)}");
//Console.WriteLine($"📐 IsSupersetOf ['Banana']? {tropical.IsSupersetOf(testSet)}");
//Console.WriteLine($"📐 SetEquals ['Banana', 'Mango', 'Papaya']? {tropical.SetEquals(new HashSet<string> { "Mango", "Papaya", "Banana" })}");
//Console.WriteLine($"📐 Overlaps ['Apple', 'Banana']? {tropical.Overlaps(new HashSet<string> { "Apple", "Banana" })}");





