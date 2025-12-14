using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Inheritance
{
    public interface IUser
    {
        void GetUserDetails();
        void ShowUserDetails();
    }

    public interface IEmployee
    {
        void GetUserDetails();
        void ShowUserDetails();
    }

    public class ImplementInterface : IUser, IEmployee
    {
        void IUser.GetUserDetails()
        {
            Console.WriteLine("IUser.GetUserDetails()");
        }
        void IUser.ShowUserDetails()
        {
            Console.WriteLine("IUser.ShowUserDetails()");
        }

        void IEmployee.GetUserDetails()
        {
            Console.WriteLine("IEmployee.GetUserDetails()");
        }
        void IEmployee.ShowUserDetails()
        {
            Console.WriteLine("IEmployee.ShowUserDetails()");
        }
    }
}
