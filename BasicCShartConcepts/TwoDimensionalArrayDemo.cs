using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class TwoDimensionalArrayDemo
    {
        int[,] array1 = new int[3, 3]
        {
            {10,20,30 },
            {40,50,60 },
            {70,80,90 }
        };

        int[,] array2 = new int[3, 3];

        public void ShowTwoDimensionalArray()
        {
            //Console.WriteLine("Elements in [3X3] are :");
            //for (int row = 0; row < 3; row++)
            //{
            //    for (int column = 0; column < 3; column++)
            //    {
            //        // Console.WriteLine($"array1:[{row}][{column}]" + array1[row, column]);
            //        Console.Write(array1[row, column] + "\t");
            //    }
            //    Console.WriteLine();
            //}

            Console.WriteLine("Enter Elements in [3X3] array :");
            for(int row=0; row<3; row++)
            {
                for(int col=0; col<3; col++)
                {
                    Console.Write($"array2:[{row}][{col}] :");
                    array2[row,col] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("Elements in array2 are:");
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Console.Write($"array2:[{row}][{col}]" + array2[row, col] + "\t");                    
                }
                Console.WriteLine();
            }

        }
    }
}
