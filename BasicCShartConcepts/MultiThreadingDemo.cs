using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class MultiThreadingDemo
    {
        public static void PrintNumbersFrom1To20()
        {
            for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine($"PrintNumbers From 1 to 20: {i}");
                Thread.Sleep(500);
            }
        }

        public static void PrintLettersFromAToL()
        {
            for (char c = 'A'; c <= 'L'; c++)
            {
                Console.WriteLine($"PrintLetters From A To L: {c}");
                Thread.Sleep(500);
            }
        }

        public static void PrintNumbersFrom21To40()
        {
            for (int i = 21; i <= 40; i++)
            {
                Console.WriteLine($"PrintNumbers From 21 To 40: {i}");
                Thread.Sleep(500);
            }
        }

        public static void PrintLettersFromMToZ()
        {
            for (char c = 'M'; c <= 'Z'; c++)
            {
                Console.WriteLine($"PrintLetters M To Z: {c}");
                Thread.Sleep(500);
            }
        }
    }
}
