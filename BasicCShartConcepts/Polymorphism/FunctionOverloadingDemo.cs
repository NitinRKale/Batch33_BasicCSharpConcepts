using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Polymorphism
{
    public class FunctionOverloadingDemo
    {
        int val1, val2;

        public void CalculateResult()
        {
            val1 = 100;            
            Console.WriteLine("\n Square of variable a is : {0}", (val1 * val1));
        }

        public int CalculateResult(int a)
        {
            return (a * a * a);
        }

        public void CalculateResult(int a, int b)
        {
            val1 = 100;
            val2 = 200;
            Console.WriteLine("Addition of variable a and b is : {0}", (a + b));
        }

        public decimal CalculateResult(decimal a, decimal b)
        {
            return (a + b);
        }
        
        public void CalculateResult(string str1, string str2)
        {
            Console.WriteLine("Concatenation of string 1 and string 2 is : {0}", (str1 + str2));
        }
        public void UpdateUserDetails(int ID, string FName, string LName)
        {
            //Logic that update the data in the database
        }
        public void UpdateUserDetails(int ID, string FName, decimal d)
        {
            //Logic that update the data in the database
        }

        public void UpdateUserDetails(int ID, string FName, string LName,string EmailId)
        {
            //Logic that update the data in the database
        }

        public void UpdateUserDetails(int ID, string FName, string LName, string EmailId, string PhoneNumber)
        {
            //Logic that update the data in the database
        }
        
        public void UpdateUserDetails(int ID, string FName, string LName, string EmailId, string PhoneNumber, string Address)
        {
            //Logic that update the data in the database
        }
    }
}
