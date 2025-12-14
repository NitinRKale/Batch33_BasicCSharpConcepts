using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicCShartConcepts.Classess
{
    public class ArithmeticalBaseOperation
    {
        public int val1, val2;

        public void GetInputFromUser()
        {
            Console.WriteLine("\n Enter value of val1 = ");
            val1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter value of val2 = ");
            val2 = Convert.ToInt32(Console.ReadLine());
        }
        public virtual void CalculateAddition()
        {
            Console.WriteLine("\n CalculateAdditon() from Base Class");
        }
    }
    public sealed class ArithMeticalOperationsSealed : ArithmeticalBaseOperation
    {
        public override void CalculateAddition()
        {
            //base.CalculateAddition();
            int add;
            add = val1 + val2;
            Console.WriteLine("\n Addition of 2 numbers is: {0}", add);
        }

        public void CallBothMethods()// Virtual and override method
        {
            base.CalculateAddition();
            CalculateAddition();
        }
    }
    public class Employee
    {
        private int empId;
        private string FirstName, LastName, Address, Email, Phone, Department;
        private double Salary;
        private DateTime DOB, DOJ;
        private bool IsPermenant;


        private void SamplePrivateMethod()
        {
            Console.WriteLine("\n SamplePrivateMethod() from Employee Class");
        }

        public void GetEmployeeDetails()
        {
            SamplePrivateMethod();

            Console.WriteLine("\n Enter Employee ID = ");
            empId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n Enter First Name = ");
            FirstName = Console.ReadLine();
            Console.WriteLine("\n Enter Last Name = ");
            LastName = Console.ReadLine();
            Console.WriteLine("\n Enter Address = ");
            Address = Console.ReadLine();
            Console.WriteLine("\n Enter Email = ");
            Email = Console.ReadLine();
            Console.WriteLine("\n Enter Phone Number = ");
            Phone = Console.ReadLine();
            Console.WriteLine("\n Enter Department = ");
            Department = Console.ReadLine();
            Console.WriteLine("\n Enter Salary = ");
            Salary = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("\n Enter Date of Birth (DOB) in (dd/mm/yyyy) format= ");
            DOB = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("\n Enter Date of Joining (DOJ) in (dd/mm/yyyy) format= ");
            DOJ = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("\n Is Permenant Employee (true/false)= ");
            IsPermenant = Convert.ToBoolean(Console.ReadLine());
        }
        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("\n Employee ID = {0}", empId);
            Console.WriteLine("\n First Name = {0}", FirstName);
            Console.WriteLine("\n Last Name = {0}", LastName);
            Console.WriteLine("\n Address = {0}", Address);
            Console.WriteLine("\n Email = {0}", Email);
            Console.WriteLine("\n Phone Number = {0}", Phone);
            Console.WriteLine("\n Department = {0}", Department);
            Console.WriteLine("\n Salary = {0}", Salary);
            Console.WriteLine("\n Date of Birth (DOB) = {0}", DOB.ToShortDateString());
            Console.WriteLine("\n Date of Joining (DOJ) = {0}", DOJ.ToShortDateString());
            Console.WriteLine("\n Is Permenant Employee = {0}", IsPermenant);
        }
    }
}








//Normal Class
//Static Class
//Abstract Class 
//Sealed Class


//Basic Concepts/Principles/Pillars of OOPs
//C# is pure oops

//class --->
//Object
//Data Abstraction <----------> Encapsulation
//Inheritance
//Polymorphism



