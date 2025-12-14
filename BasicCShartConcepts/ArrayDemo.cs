using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class ArrayDemo
    {
        int[] b = new int[10]{100,200,300,400,500,600,700,800,900,1000};
        int[] c = new int[5];
        int[] d = new int[5];
        public void OneDimensionalArray()
        {
            c[0] = 10;
            c[1] = 20;
            c[2] = 30;
            c[3] = 40;
            c[4] = 50;

            //Console.WriteLine("************  Below are the elements in array b *************");
            //for (int i = 0; i <= b.Length-1; i++)
            //{
            //    Console.WriteLine($"Variable b{i} values is: {b[i]}");
            //}
            //Console.WriteLine("****************************************************");



            Console.WriteLine("************  Below are the elements in array c *************");
            for (int i = 1; i < c.Length; i++)
            {
                Console.WriteLine($"Variable c{i} values is: {c[i]}");
            }
            Console.WriteLine("****************************************************");


            //Console.WriteLine("Enter 5 elements in array d[5] = ");
            //for (int i = 0; i<= d.Length - 1;i++)
            //{
            //    d[i]=Convert.ToInt32(Console.ReadLine()); 
            //}

            //Console.WriteLine("Elements in array d[5] = ");
            //for (int i = 0; i <= d.Length - 1; i++)
            //{
            //    Console.WriteLine($"Variable d{i} values is: {d[i]}");
            //}
        }
    }


    public class TwoDimensionalArray
    {
        int[,] array1 = new int[2, 2];

        int[,] matrix = new int[3, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        public void ShowTwoDimensionalArray()
        {
            // Display the array elements
            Console.WriteLine("2D Array Elements:");
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Console.Write(matrix[row, col] + "\t");
                }
                Console.WriteLine(); // Move to the next row
            }
        }

        public void GetTwoDimensionalArrayElements()
        {
            // Get input from the user
            Console.WriteLine($"Enter 2*2 elements for a 2x2 array:");

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write($"Element [{i},{j}]: ");
                    array1[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            // Display the array
            Console.WriteLine("\nYou entered:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(array1[i, j] + "\t");
                }
                Console.WriteLine();
            }

        }
    }


    public class CollectionDemos
    {
        public void ShowArrayList()
        {

            ArrayList al = new ArrayList();
            string str = "Newgen";
            int x = 7;
            DateTime d = DateTime.Parse("8-oct-1985");
            al.Add(str);
            al.Add(x);
            al.Add(d);

            foreach (object o in al)
            {
                Console.WriteLine(o);
            }
        }

        public void ShowHashTable123()
        {
            Hashtable capitals = new Hashtable();

            // Add key-value pairs
            capitals.Add("India", "New Delhi");
            capitals.Add("USA", "Washington D.C.");
            capitals.Add("Japan", "Tokyo");
            capitals.Add("France", "Paris");

            // Access a value using a key
            Console.WriteLine("Capital of Japan: " + capitals["Japan"]);

            // Iterate through the Hashtable
            Console.WriteLine("\nAll countries and their capitals:");
            foreach (DictionaryEntry entry in capitals)
            {
                Console.WriteLine($"{entry.Key} → {entry.Value}");
            }

            // Check if a key exists
            if (capitals.ContainsKey("India"))
            {
                Console.WriteLine("India is in the Hashtable.");
            }

            // Remove a key-value pair
            capitals.Remove("France");

            Console.WriteLine("\nAfter removing France:");
            foreach (DictionaryEntry entry in capitals)
            {
                Console.WriteLine($"{entry.Key} → {entry.Value}");
            }

        }

        public void ShowStack123()
        {
            // Create a Stack
            Stack myStack = new Stack();

            // Push elements onto the stack
            myStack.Push("Apple");
            myStack.Push("Banana");
            myStack.Push("Cherry");

            Console.WriteLine("Stack after pushing 3 elements:");
            PrintStack(myStack);

            // Peek at the top element
            Console.WriteLine("\nPeek: " + myStack.Peek()); // Cherry

            // Pop the top element
            Console.WriteLine("Pop: " + myStack.Pop()); // Cherry

            Console.WriteLine("\nStack after popping one element:");
            PrintStack(myStack);

            // Check if an element exists
            Console.WriteLine("\nContains 'Banana'? " + myStack.Contains("Banana")); // True
            Console.WriteLine("Contains 'Cherry'? " + myStack.Contains("Cherry")); // False

            // Convert to array
            object[] stackArray = myStack.ToArray();
            Console.WriteLine("\nStack as array:");
            foreach (var item in stackArray)
            {
                Console.WriteLine(item);
            }

            // Count elements
            Console.WriteLine("\nCount: " + myStack.Count);

            // Clear the stack
            myStack.Clear();
            Console.WriteLine("\nStack after Clear():");
            Console.WriteLine("Count: " + myStack.Count); // 0

        }

        static void PrintStack(Stack stack)
        {
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
        }

    }
}
