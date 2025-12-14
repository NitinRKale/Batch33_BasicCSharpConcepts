using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts
{
    public class JaggedArrayDemo
    {
        int[][] jarray = new int[3][];

       public void ShowJaggedArray()
        {
            jarray[0] = new int[] { 10,20 };
            jarray[1] = new int[] { 10,20,30 };
            jarray[2] = new int[] { 10,20,40,50};


            Console.WriteLine("Elements in jagged arrary are:");
            for(int row=0;row<jarray.Length;row++)
            {
                for(int col=0;col<jarray[row].Length;col++)
                {
                    Console.Write(jarray[row][col]+ "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
