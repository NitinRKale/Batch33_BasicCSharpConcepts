using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Classess
{
    public class RegularClass
    {
        string firstName, lastName,address;
   
        public void GetUserName()
        {
            Console.WriteLine("Enter First Name of User =");
            firstName = Console.ReadLine();

            Console.WriteLine("Enter Last Name of User =");
            lastName = Console.ReadLine();

            Console.WriteLine("Enter Address of User =");
            address = Console.ReadLine();
        }
        public void ShowUserName()
        {
            Console.WriteLine("\n First Name of User is: {0}", firstName);
            Console.WriteLine("\n Last Name of User is: {0}", lastName);
            Console.WriteLine("\n Address of User is:{0}", address);
        }
    }
}
