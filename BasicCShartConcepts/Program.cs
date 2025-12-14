using BasicCShartConcepts.Classess;
using BasicCShartConcepts.CollectionsDemos;
using BasicCShartConcepts.GenericDemo;
using BasicCShartConcepts.Inheritance;
using BasicCShartConcepts.Polymorphism;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static BasicCShartConcepts.DelegateDemo;
using static BasicCShartConcepts.MathDeleteDemo;

namespace BasicCShartConcepts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region If Statement
            /*
            int valueOfA=10, ValueOfB = 20;

            Console.WriteLine("Please enter Age of valueOfA: ");
            valueOfA = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please enter Age of ValueOfB: ");
            ValueOfB = Convert.ToInt32(Console.ReadLine());

            if (ValueOfB > valueOfA)
            {
                Console.WriteLine("Value of A is greate thatn value of B");
            }
            */
            #endregion If Staement

            #region If Else 
            /*
            int ageOfA, ageOfB;
            Console.WriteLine("Please enter Age of Person A: ");
            ageOfA = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please enter Age of Person B: ");
            ageOfB = Convert.ToInt16(Console.ReadLine());

            if (ageOfA > ageOfB)
            {
                Console.WriteLine("Person A is Older to Person B");
            }
            else
            {
                Console.WriteLine("Person b is Older to Person A");
            }
            */
            #endregion If Else

            #region Else If Ladder


            /*
            int percentage;

            Console.WriteLine("Enter your Percentage ");
            percentage = Convert.ToInt32(Console.ReadLine());


            if (percentage > 35 && percentage <= 40)
            {
                Console.WriteLine("You are just pass");
            }
            else if (percentage > 41 && percentage <= 60)
            {
                Console.WriteLine("You are pass with 3rd grade");
            }
            else if (percentage >= 61 && percentage <= 75)
            {
                Console.WriteLine("You are pass with 2nd grade");
            }
            else if (percentage >= 75 && percentage <= 100)
            {
                Console.WriteLine("You are passed with Distinction grade");
            }
            else
            {
                Console.WriteLine("You are fail.try again....!");
            }
            */

            #endregion Else If Ladder

            #region Nested IF
            /*
            //// int a=100, b=110, c=120;

            int a, b, c;

            Console.WriteLine(" Enter value of variable a = ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Enter value of variable b = ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" Enter value of variable c = ");
            c = Convert.ToInt32(Console.ReadLine());

            if (a > b)
            {
                if (a > c)
                {
                    Console.WriteLine("value of a is greater than value of b and c :");
                }
                else
                {
                    Console.WriteLine("value of a is greater than value of b but less than c :");
                }
            }
            else
            {
                if (b > c)
                {
                    Console.WriteLine("value of b is greater than value of a and c :");
                }
                else
                {
                    Console.WriteLine("value of c is greater than value of a and b :");
                }
            }
            */

            #endregion Nested If

            #region Switch Case Statement int

            /*
            int switchValue;

            Console.WriteLine("Plase enter value for Switch Case= ");
            switchValue = Convert.ToInt32(Console.ReadLine());


            switch (switchValue)
            {
                case 1:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 4:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 5:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 6:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 7:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 8:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 9:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                case 10:
                    {
                        Console.WriteLine("You have entered value {0}", switchValue);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Your expression doesn't match with any Expresssion.....{0}", switchValue);
                        break;
                    }

            }
            */

            #endregion

            #region Switch Case String
            /*
            string firstname;


            Console.WriteLine("Plase enter the First Name of Employee");
            firstname =  Console.ReadLine();

            switch(firstname)
            {

                case "Sai":
                    {
                        Console.WriteLine("You have enter first name of employee{0}",firstname);
                        break;
                    }
                case "Datta":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                case "Ibrahim":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                case "Rahul":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                case "Rohit":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                case "Raghu":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                case "Rohan":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                case "Ramesh":
                    {
                        Console.WriteLine("You have enter first name of employee{0}", firstname);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Entered employee is not present");
                        break;
                    }
            }
            */

            #endregion Switch case string

            #region Condition/Ternary Operator
            /*
            int ageOfA,ageOfB;

            Console.WriteLine("Enter the Age Of Person 1: ");
            ageOfA = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the Age of Person 2: ");
            ageOfB = Convert.ToInt32(Console.ReadLine());

            string result = ageOfA > ageOfB ? "Person1 is old ther person2" : "Person2 is old ther person1";

            Console.WriteLine("{0}", result);
            */
            #endregion Conditional/Ternary Operator

            #region For Loop

            //for (int a = 100; a>0; a--)
            //{
            //    Console.WriteLine("Loop iteration number {0}", a);
            //}


            //Console.WriteLine("Loop iteration number 1");
            //Console.WriteLine("Loop iteration number 2");
            //Console.WriteLine("Loop iteration number 3");
            //Console.WriteLine("Loop iteration number 4");
            //Console.WriteLine("Loop iteration number 5");
            //Console.WriteLine("Loop iteration number 6");
            //Console.WriteLine("Loop iteration number 7");
            //Console.WriteLine("Loop iteration number 8");
            //Console.WriteLine("Loop iteration number 9");
            //Console.WriteLine("Loop iteration number 10");


            #endregion For Loop

            #region While loop

            //int a = 10;

            //while(a>0)
            //{
            //    Console.WriteLine("Loop iteration number {0}", a);
            //    a++;
            //}


            #endregion While loop

            #region do while loop

            //int z = 1;

            //do
            //{
            //    Console.WriteLine("Welcome in do while loop {0}",z);
            //    z++;
            //}while (z > 10);


            #endregion do while loop

            #region foreach loop

            //string[] studentList = {"Kiran","Ajay","Vijay","Sanjay",
            //                    "Pravin","Sachin","Pradip","Priyanka","Pooja","Ramesh"};

            //foreach (string student in studentList)
            //{
            //    Console.WriteLine("Student Name is: {0}", student);
            //}

            //int[] intCollection = { 110, 120, 130, 140, 150, 160, 170, 180, 190, 200, 220, 250, 500, 800, 1500 };

            //foreach (int i in intCollection)
            //{
            //    Console.WriteLine("value of int Collection is : {0}", i);
            //}

            #endregion foreach loop


            #region Access Modifier

            ///AccessModifierDemo obj = new AccessModifierDemo();
            //Console.WriteLine("Value of int variable a is= {0}", obj.variableA);            
            //Console.WriteLine("Value of int variable b is= {0}", obj.variableB);

            ///obj.ShowResult();

            //ChildClass childObj = new ChildClass();

            //childObj.ShowResult();
            //childObj.ShowSubtraction();

            #endregion Access Modifer


            #region Arithmetical Operators
            //ArithmeticalOperatorsDemo objArithmetical = new ArithmeticalOperatorsDemo();
            //objArithmetical.ShowAddition();
            //objArithmetical.ShowSubtraction();
            //objArithmetical.ShowMultiplication();
            //objArithmetical.ShowDivision();

            #endregion Arithmetical Operators

            #region Relational Operator

            // RelationalOperatorDemo objRelational = new RelationalOperatorDemo();
            // objRelational.CheckLessThan();
            //objRelational.CheckLessThanEqual();

            //objRelational.CheckGreaterThan();
            //objRelational.CheckGreaterThanEqual();

            //objRelational.CheckEqualToEqual();
            // objRelational.CheckNotEqual();

            #endregion Relational Operator

            #region Logical Opearator

            //LogicalOperators logicalOperators = new LogicalOperators();
            //logicalOperators.GetVariableData();
            ////logicalOperators.UseLogicalANDOperator();
            //logicalOperators.UseLogicalOROperator();

            #endregion Logical Operator

            #region Asignment Operator

            // AsignmentOperatorDemo asignmentOperator = new AsignmentOperatorDemo();
            //asignmentOperator.ShowArighmeticalAsign();
            //asignmentOperator.ShowAddAndAssign();
            //asignmentOperator.ShowSubtractAndAsing();
            //asignmentOperator.ShowMultiplyAndAssign();
            //asignmentOperator.ShowDivisionAndAsign();
            // asignmentOperator.ShowModAndAsign();

            // asignmentOperator.ShowTernaryOperator();
            #endregion Asignment Operator

            #region Arraryyyy

            //CollectionDemos collectionDemos = new CollectionDemos();
            //collectionDemos.ShowArrayList();
            //collectionDemos.ShowHashTable123();
            //collectionDemos.ShowStack123();

            #endregion

            #region TwoDim

            //TwoDimensionalArray twoDimensionalArray = new TwoDimensionalArray();
            //twoDimensionalArray.ShowTwoDimensionalArray();
            // twoDimensionalArray.GetTwoDimensionalArrayElements();

            #endregion Two Dim

            #region Array

            //ArrayDemo arrayDemo = new ArrayDemo();
            //arrayDemo.OneDimensionalArray();

            #endregion Array

            #region Two Dimensional Array

            //TwoDimensionalArrayDemo twoDimensionalArrayDemo = new TwoDimensionalArrayDemo();
            //twoDimensionalArrayDemo.ShowTwoDimensionalArray();

            #endregion Two Dimensional Array

            #region Jagged Array

            //JaggedArrayDemo jaggedArrayDemo = new JaggedArrayDemo();
            //jaggedArrayDemo.ShowJaggedArray();

            #endregion Jagged array

            #region Arraylist Collection

            //ArrayListDemo arrayListObj = new ArrayListDemo();
            //arrayListObj.ShowArrayListDemo();

            #endregion ArraryList Collection

            #region HashTable Collection

            //HashTableDemo hashTableDemo = new HashTableDemo();
            //hashTableDemo.ShowHashTable();

            #endregion HashTable Collection

            #region SortedList Collection

            //SortedListDemo sortedListDemo = new SortedListDemo();
            //sortedListDemo.ShowSortedListDemo();

            #endregion SortedList Collectin

            #region Stak Collection

            //StackDemo stackDemoObj = new StackDemo();
            //stackDemoObj.ShowStackDemo();

            #endregion Stack Collection

            #region Collection Queue

            //QueueDemo queueDemoObj = new QueueDemo();
            //queueDemoObj.ShowQueueDemo();


            #endregion Collection Queue

            #region Gerneric List Collection
            //ListDemo listDemoObj = new ListDemo();
            //listDemoObj.ShowListDemo();
            #endregion Generic List Collection

            #region Gerneric Dictionary<> Collection
            //DictionaryDemo dictionaryDemoObj = new DictionaryDemo();
            //dictionaryDemoObj.ShowDictionaryDemo();

            #endregion Generic Dictionary<> Collection

            #region Generic Stack<> Collection
            //StackGenericDemo stackGenericDemoObj= new StackGenericDemo();
            //stackGenericDemoObj.ShowStackDemo();

            #endregion Generic Stack<> Collection

            #region Generic Queue<> Collection
            //QueueGenericDemo queueGenericDemo = new QueueGenericDemo();
            //queueGenericDemo.ShowQueueDemo();

            #endregion Generic Queue<> Collection

            #region Generic Hashset<> Collection
            //HashsetGenericDemo hashsetGenericDemo = new HashsetGenericDemo();
            //hashsetGenericDemo.ShowHashsetDemo();

            #endregion Generic Hashset<> Collection

            #region User Defined Functions

            //UserDefinedFunction userDefinedFunctionObj = new UserDefinedFunction();

            ////1. Function with No Argument/Parameter and No Return Type --> GetDataFromUser(),CalculateAddition()
            //userDefinedFunctionObj.GetDataFromUser();
            //userDefinedFunctionObj.CalculateAddition();


            ////2. Function with No Argument/Parameter but With Return Type
            //int sub = userDefinedFunctionObj.CalculateSubtraction();
            //Console.WriteLine("\n Subtraction of 2 numbers is : {0}", sub);

            ////3. Function with Argument/Parameter but No Return type-->  CalculateMultiplication()
            //userDefinedFunctionObj.CalculateMultiplication(50,30);

            ////4. Function with Argument and With Return Type --> CalculateDivision()
            //int div = userDefinedFunctionObj.CalculateDivision(100,50);
            //Console.WriteLine("\n Division of 2 numbers is : {0}", div);
            #endregion User Defined Functions 

            #region Regular Classes

            //RegularClass regularClassObj= new RegularClass();
            //regularClassObj.GetUserName();
            //regularClassObj.ShowUserName();

            #endregion Regular Classes

            #region Static Class

            //UserDefinedStaticClass.ValA = 100;
            //UserDefinedStaticClass.ValB = 20;
            ////UserDefinedStaticClass.GetValueFromUser();
            //UserDefinedStaticClass.ShowSquare();
            //UserDefinedStaticClass.ShowValuesToUser();             

            #endregion Static Class

            #region Abstract Class   

            //CalculateAddition calculateAdditionObj = new CalculateAddition();
            //calculateAdditionObj.ShowMessageFromBaseClass();
            //calculateAdditionObj.GetValuesFromUser();
            //calculateAdditionObj.ShowAddition();
            //calculateAdditionObj.ShowMessageFromBaseClassVirtual();

            //CalculateSubtraction calculateSubtractionObj = new CalculateSubtraction();
            //calculateSubtractionObj.ShowMessageFromBaseClass();
            //calculateSubtractionObj.GetValuesFromUser(); 
            //calculateSubtractionObj.ShowSubtraction();

            //CalculateMultiplication calculateMultiplicationObj = new CalculateMultiplication();
            //calculateMultiplicationObj.ShowMessageFromBaseClass();
            //calculateMultiplicationObj.GetValuesFromUser();
            //calculateMultiplicationObj.ShowMultiplication();


            #endregion Abstract Class

            #region Sealed Class

            //ArithMeticalOperationsSealed arithMeticalOperationsSealedObj = new ArithMeticalOperationsSealed();
            //arithMeticalOperationsSealedObj.GetEmployeeDetails();
            //arithMeticalOperationsSealedObj.ShowEmployeeDetails();

            //ArithMeticalOperationsNormal arithMeticalOperationsNormalObj= new ArithMeticalOperationsNormal();  
            // arithMeticalOperationsNormalObj.GetEmployeeDetails();
            //arithMeticalOperationsNormalObj.ShowEmployeeDetails();


            //ArithmeticalBaseOperation arithmeticalBaseOperationObj = new ArithmeticalBaseOperation();
            //arithmeticalBaseOperationObj.CalculateAddition();

            //ArithMeticalOperationsSealed arithMeticalOperationsSealedObj = new ArithMeticalOperationsSealed();
            //arithMeticalOperationsSealedObj.GetInputFromUser();
            //arithMeticalOperationsSealedObj.CallBothMethods();

            //Employee employeeObj = new Employee();
            //employeeObj.GetEmployeeDetails();
            //employeeObj.DisplayEmployeeDetails();

            #endregion Sealed Class

            #region Inheritance

            #region Single Inheritance

            //SingleInheritanceChild singleInheritanceChildObj= new SingleInheritanceChild();
            //singleInheritanceChildObj.GetUserInput(); //Base class method
            //singleInheritanceChildObj.CalculateAddition(); //child class method
            //singleInheritanceChildObj.CalculateSubtraction();
            //singleInheritanceChildObj.CalculateMultiplication();
            //singleInheritanceChildObj.CalculateDivision();


            #endregion Single Inheritance

            #region Multi Level Inheritance

            //MultiLevelChild multiLevelChildObj = new MultiLevelChild();
            //multiLevelChildObj.GetEmployeeIdAndName(); //Base class method
            //multiLevelChildObj.GetEmployeeLocation(); //1st level child class method
            //multiLevelChildObj.GetEmployeeCompanyDetails(); //2nd level child class method
            //multiLevelChildObj.GetEmployeeProjectDetails(); //3rd level child class method
            //multiLevelChildObj.DisplayEmployeeDetails(); //3rd level child class method

            #endregion Multi Level Inheritance

            #region Hierarchical Inheritance

            //CalculateArithmeticalAddition calculateArithmeticalAdditionObj = new CalculateArithmeticalAddition();
            //calculateArithmeticalAdditionObj.GetUserInputForParentClass(); //Base class method
            //calculateArithmeticalAdditionObj.ShowSquare(); //Base class method
            //calculateArithmeticalAdditionObj.ShowCube(); //Base class method
            //calculateArithmeticalAdditionObj.GetUserInputForAddition(); //Child class method
            //calculateArithmeticalAdditionObj.CaculateAddition(); //Child class method


            //CaculateArithmeticalSubtraction caculateArithmeticalSubtractionObj = new CaculateArithmeticalSubtraction();
            //caculateArithmeticalSubtractionObj.GetUserInputForSubtraction(); //Child class method
            //caculateArithmeticalSubtractionObj.CaculateSubtractions(); //Child class method

            //CalculateArithmeticalMultiplication caculateArithmeticalMultiplicationObj = new CalculateArithmeticalMultiplication();
            //caculateArithmeticalMultiplicationObj.GetUserInputForMultiplication(); //Child class method
            //caculateArithmeticalMultiplicationObj.CaculateMultiplications(); //Child class method


            //CalculateArithmeticalDivision calculateArithmeticalDivisionObj = new CalculateArithmeticalDivision();
            //calculateArithmeticalDivisionObj.GetUserInputForDivision(); //Child class method
            //calculateArithmeticalDivisionObj.CaculateDivisions(); //Child class method


            #endregion Hierarchical Inheritance


            #region Multiple Inheritance
            //ImplementMultipleInheritance implementMultipleInheritanceObj = new ImplementMultipleInheritance();

            //implementMultipleInheritanceObj.funGetValueForAddition();
            //implementMultipleInheritanceObj.funCalculateAddition();

            //implementMultipleInheritanceObj.funGetValueForSubtraction();
            //implementMultipleInheritanceObj.funCalculateSubtraction();

            //implementMultipleInheritanceObj.funGetValueForMultiplication();
            //implementMultipleInheritanceObj.funCalculateMultiplication();

            //implementMultipleInheritanceObj.funGetValueForDivision();
            //implementMultipleInheritanceObj.funCalculateDivision();

            #endregion Multiple Inheritance

            #endregion Inheritance

            #region Interface            

            //IUser user = new ImplementInterface();
            //user.GetUserDetails();
            //user.ShowUserDetails();

            //IEmployee emp = new ImplementInterface();
            //emp.GetUserDetails();
            //emp.ShowUserDetails();


            #endregion Interface

            #region PolyMorphism

            #region Function Overloading
            //FunctionOverloadingDemo  functionOverloadingDemo = new FunctionOverloadingDemo();
            //functionOverloadingDemo.CalculateResult(); // First form of overloading

            //int cube = functionOverloadingDemo.CalculateResult(5); // Second form of overloading
            //Console.WriteLine("\n Cube of variable a is : {0}", cube);


            //functionOverloadingDemo.CalculateResult(100, 200); // Third form of overloading


            //decimal decResult = functionOverloadingDemo.CalculateResult(12.5M, 10.5M); // Fourth form of overloading
            //Console.WriteLine("\n Addition of decimal variable a and b is : {0}", decResult);


            //functionOverloadingDemo.CalculateResult("Rahul", "Rohit"); // Fifth form of overloading
            #endregion Function Overloading

            #region Function Overriding

            //FunctionOverridingDemo functionOverridingDemo = new FunctionOverridingDemo();

            ////int a, b;
            ////Console.WriteLine("Please enter value for variable a = ");
            ////a = Convert.ToInt32(Console.ReadLine());
            ////Console.WriteLine("Please enter value for variable b = ");
            ////b = Convert.ToInt32(Console.ReadLine());

            //functionOverridingDemo.ShowResultToUser(100,200);

            //functionOverridingDemo = new ChildClass1();
            //functionOverridingDemo.ShowResultToUser(150,250);

            //functionOverridingDemo = new ChildClass2();
            //functionOverridingDemo.ShowResultToUser(120,210);

            //functionOverridingDemo = new ChildClass3();
            //functionOverridingDemo.ShowResultToUser(150,350);

            #endregion Function Overriding

            #endregion PolyMorphism


            #region Constructors

            //ConstructorDemo defaultConstructor = new ConstructorDemo(); // call default constructor


            //decimal d1, d2;
            //Console.WriteLine("\nPlease enter value for decimal variable d1 = ");
            //d1 = Convert.ToDecimal(Console.ReadLine());
            //Console.WriteLine("\nPlease enter value for decimal variable d2 = ");
            //d2 = Convert.ToDecimal(Console.ReadLine());

            //ConstructorDemo decimalConstructor = new ConstructorDemo(d1, d2); // call parameterized constructor with decimal arguments


            //int i1, i2, i3;
            //Console.WriteLine("\n\n Please enter value for int variable i1 = ");
            //i1 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("\nPlease enter value for int variable i2 = ");
            //i2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("\nPlease enter value for int variable i3 = ");
            //i3 = Convert.ToInt32(Console.ReadLine());
            //ConstructorDemo intConstructor = new ConstructorDemo(i1, i2, i3); // call parameterized constructor with int arguments


            //ConstructorDemo copyConstructor = new ConstructorDemo(10, intConstructor); // call copy constructor

            #endregion Constructors

            #region

            // MethodArgumentPassingDemo methodArgumentPassingDemo = new MethodArgumentPassingDemo();


            //Call By Val 
            //int a = 50;
            //Console.WriteLine("Before passing to call by val method, In caller method: " + a);
            //methodArgumentPassingDemo.ShowCallByValue(a);
            //Console.WriteLine("After passed to call by val method, In caller method: " + a);


            ////Call By Ref
            //int b = 100;
            //Console.WriteLine("Before passing to call by ref method, In caller method: " + b);
            //methodArgumentPassingDemo.ShowCallByRef(ref b);
            //Console.WriteLine("After passed to call by ref method, In caller method: " + b);          


            ////Out Param
            //int x, y;
            //methodArgumentPassingDemo.ShowOutParam(out x, out y);
            //Console.WriteLine("\n After out param value of x: {0}",x);
            //Console.WriteLine("\n After out param value of y: {0}", y);

            ////Default Param
            //methodArgumentPassingDemo.ShowDefaultParam(500, 600);

            //Named Param
            //methodArgumentPassingDemo.ShowNamedParam1(lastName: "Patil", firstName: "Pawan", empId:3);


            //Console.WriteLine("=== Value Parameter ===");
            //int val = 5;
            //methodArgumentPassingDemo.ValueParam(val);
            //Console.WriteLine("After ValueParam: " + val); // 5

            //Console.WriteLine("\n=== Ref Parameter ===");
            //int refVal = 5;
            //methodArgumentPassingDemo.RefParam(ref refVal);
            //Console.WriteLine("After RefParam: " + refVal); // 15

            //Console.WriteLine("\n=== Out Parameter ===");
            //int outVal;
            //methodArgumentPassingDemo.OutParam(out outVal);
            //Console.WriteLine("After OutParam: " + outVal); // 100

            //Console.WriteLine("\n=== Optional Parameter ===");
            //methodArgumentPassingDemo.OptionalParam();           // Uses default
            //methodArgumentPassingDemo.OptionalParam("Ravi");     // Uses provided

            //Console.WriteLine("\n=== Named Parameter ===");
            //methodArgumentPassingDemo.NamedParam(age: 30, name: "Amit");

            //Console.WriteLine("\n=== Params Parameter ===");
            //methodArgumentPassingDemo.ParamsParam(1, 2, 3, 4, 5);

            //Console.WriteLine("\n=== In Parameter ===");
            //int inVal = 50;
            //methodArgumentPassingDemo.InParam(inVal);
            //Console.WriteLine("After InParam: " + inVal); // 50


            #endregion

            #region Argument passing mechanism

            //FunctionArgumentPassingDemo functionArgumentPassingDemo = new FunctionArgumentPassingDemo();

            //////Call By Val Demo
            //int a = 100, b = 200;
            //functionArgumentPassingDemo.ShowCallByValue(a, b); //Call by value.
            //Console.WriteLine("Value of Souce variable a: " + a);
            //Console.WriteLine("Value of Source variable b: " + b);

            ////Call By Ref Demo
            // int c, d;
            //Console.WriteLine("Before passing values of C to reference function: " + c);
            //Console.WriteLine("Before passing values to D reference function: " + d);

            //functionArgumentPassingDemo.ShowCallByReference(ref c, ref d); //Call by reference.
            //Console.WriteLine("After passing values of C to reference function: " + c);
            //Console.WriteLine("After passing values to D reference function: " + d);


            //Default Parameter Demo
            //functionArgumentPassingDemo.ShowDefaultParameter(); //Calling function without passing any parameter.
            //functionArgumentPassingDemo.ShowDefaultParameter(5000,10000,15000,20000); //Calling function without passing any parameter.

            ////out param
            //int v1, v2=350,v3,v4,v5;
            //functionArgumentPassingDemo.ShowOutParameter(out v1, v2,out v3, out v4, out v5); //Calling function without passing any parameter.
            //Console.WriteLine("**** After calling Output param function values from caller******");
            //Console.WriteLine("Value of v1 after calling out parameter function: " + v1);
            //Console.WriteLine("Value of v2 after calling out parameter function: " + v2);
            //Console.WriteLine("Value of v3 after calling out parameter function: " + v3);
            //Console.WriteLine("Value of v4 after calling out parameter function: " + v4);
            //Console.WriteLine("Value of v5 after calling out parameter function: " + v5);


            ////Named param
            //functionArgumentPassingDemo.
            //    ShowNamedParameter(address: "Pune", lastname: "Patil", firstname: "Pawan",empid: 101);
            //functionArgumentPassingDemo.
            //    ShowNamedParameter(lastname: "More", address: "Pune", empid: 102,firstname: "Kiran");
            #endregion Argument passing mechanism

            #region MultiThreading
            //// Create threads
            //Thread t1 = new Thread(MultiThreadingDemo.PrintNumbersFrom1To20);
            //Thread t2 = new Thread(MultiThreadingDemo.PrintLettersFromAToL);
            //Thread t3 = new Thread(MultiThreadingDemo.PrintNumbersFrom21To40);
            //Thread t4 = new Thread(MultiThreadingDemo.PrintLettersFromMToZ);

            //// Start threads
            //t1.Start();
            //t2.Start();
            //t3.Start();
            //t4.Start();

            //// Wait for all threads to finish
            //t1.Join();
            //t2.Join();
            //t3.Join();
            //t4.Join();

            //Console.WriteLine("All threads have completed!");

            #endregion MultiThreading


            #region Delegate
            // Step 3: Instantiate delegate with a method
            MyDelegate del1 = ShowMessage;
            MyDelegate del2 = PrintUpperCase;

            // Step 4: Call delegate methods
            del1("Welcome Dot Net Batch 33 !");
            del2("welcome in dot net batch 33 !");

            // Step 5: Combine delegates (Multicast)
            MyDelegate delCombined = del1 + del2;
            delCombined("Multicast example");



            //////Math Operation Delegate Demo
            ////// Step 3: Assign delegate to a function
            //MathOperation op = Add;
            //Console.WriteLine("Add Result: " + op(10, 5));

            ////// Step 4: Reassign delegate to another function
            //op = Multiply;
            //Console.WriteLine("Multiply Result: " + op(10, 5));

            //// // Step 5: Use delegate with multiple functions (multicast)
            //op += Add; // chaining another method
            //int result = op(5, 5);
            //Console.WriteLine("Multicast Result (last return): " + result);

            #endregion Delegate

            Console.ReadLine();
        }
    }
}
