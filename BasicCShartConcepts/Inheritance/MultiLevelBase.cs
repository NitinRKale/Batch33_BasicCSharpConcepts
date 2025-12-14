using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Inheritance
{
    public class MultiLevelBase
    {
        protected int EmpId;
        protected string EmpFirstName, EmpLastName;
        public void GetEmployeeIdAndName()
        {
            Console.WriteLine("Enter Employee Id:");
            EmpId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Employee First Name:");
            EmpFirstName = Console.ReadLine();
            Console.WriteLine("Enter Employee Last Name:");
            EmpLastName = Console.ReadLine();
        }
    }
    public class MultiLevelChild1 : MultiLevelBase
    {
        protected string EmpCity, EmpState, EmpCountry;
        public void GetEmployeeLocation()
        {
            Console.WriteLine("Enter Employee City:");
            EmpCity = Console.ReadLine();
            Console.WriteLine("Enter Employee State:");
            EmpState = Console.ReadLine();
            Console.WriteLine("Enter Employee Country:");
            EmpCountry = Console.ReadLine();
        }
    }
    public class MultiLevelChild2 : MultiLevelChild1
    {
       protected string EmpCompanyName, EmpCompanyLocation;
       protected string EmailId,Designation;
       protected decimal Salary;
        public void GetEmployeeCompanyDetails()
        {
            Console.WriteLine("Enter Employee Comapany Name:");
            EmpCompanyName = Console.ReadLine();
            Console.WriteLine("Enter Employee Comapany Location:");
            EmpCompanyLocation = Console.ReadLine();
            Console.WriteLine("Enter Employee Email Id:");
            EmailId = Console.ReadLine();
            Console.WriteLine("Enter Employee Designation:");
            Designation = Console.ReadLine();
            Console.WriteLine("Enter Employee Salary:");
            Salary = Convert.ToDecimal(Console.ReadLine());
        }
    }
    public class MultiLevelChild: MultiLevelChild2
    {
        protected string EmpProjectName, EmpTeamName, EmpTeamSize;

        public void GetEmployeeProjectDetails()
        {
            Console.WriteLine("Enter Employee Project Name:");
            EmpProjectName = Console.ReadLine();
            Console.WriteLine("Enter Employee Team Name:");
            EmpTeamName = Console.ReadLine();
            Console.WriteLine("Enter Employee Team Size:");
            EmpTeamSize = Console.ReadLine();
        }
        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("----------------------- Employee Details are as follows:-----------------------");

            Console.WriteLine("Emp ID is : {0}", EmpId);
            Console.WriteLine("Emp First Name is : {0}", EmpFirstName);
            Console.WriteLine("Emp Last Name is : {0}", EmpLastName);
            Console.WriteLine("Emp City is : {0}", EmpCity);
            Console.WriteLine("Emp State is : {0}", EmpState);
            Console.WriteLine("Emp Country is : {0}", EmpCountry);
            Console.WriteLine("Emp Company Name is : {0}", EmpCompanyName);
            Console.WriteLine("Emp Company Location is : {0}", EmpCompanyLocation);
            Console.WriteLine("Emp Email Id is : {0}", EmailId);
            Console.WriteLine("Emp Designation is : {0}", Designation); 
            Console.WriteLine("Emp Salary is : {0}", Salary);
            Console.WriteLine("Emp Project Name is : {0}", EmpProjectName);
            Console.WriteLine("Emp Team Name is : {0}", EmpTeamName);
            Console.WriteLine("Emp Team Size is : {0}", EmpTeamSize);

            Console.WriteLine("----------------------- Employee Details Ends Here :-----------------------");
        }
    }
}
