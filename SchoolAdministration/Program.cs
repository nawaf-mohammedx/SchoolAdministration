
using System;
using System.Data;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static string[][] Students = new string[0][];
    static void Main(string[] args)
    {
        start();    

        static void start()
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("welcome to School Administration");
            Console.WriteLine("choose option from the menu below");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View Student");
            Console.WriteLine("      ");



            switch (Console.ReadLine())
            {

                case "1":
                    Console.WriteLine("you have selected option 1");
                    AddStudent();
                    break;
                case "2":
                    Console.WriteLine("you have selected option 2");
                    ViewStudent();

                    break;
                case "3":
                    Console.WriteLine("you have selected option 3");
                    break;
                default:
                    Console.WriteLine("invalid option");
                    break;
            }
        }
      
        static void AddStudent()
        {
            
            Console.WriteLine("please enter student name");
            string CurrentUserName = Console.ReadLine();
            Console.WriteLine("please enter agr ");
            string age = Console.ReadLine();
            Console.WriteLine("please enter phone number");
            string phoneNumber = Console.ReadLine();
            Guid CurrentUserID = Guid.NewGuid();
            Console.WriteLine("CurrentUserID"+ CurrentUserID);
            string[] newStudent =
            {
                CurrentUserID.ToString(),
                CurrentUserName,
                age,
                phoneNumber

            };
            Array.Resize(ref Students, Students.Length+1);
            Students[Students.Length-1] = newStudent;
            Console.WriteLine("Student added successfully!");
            Console.WriteLine("Student ID: " +CurrentUserID);

          start();

        }



        static void ViewStudent()
        {
            if (Students.Length == 0)
            {
                Console.WriteLine("No students found.");
                Console.WriteLine("      ");
                start();

            }
            else
            {
                foreach (string[] Student in Students)
                {
                    Console.WriteLine("-------------------");
                    Console.WriteLine("ID: " + Student[0]);
                    Console.WriteLine("Name: " + Student[1]);
                    Console.WriteLine("Age: " + Student[2]);
                    Console.WriteLine("Phone: " + Student[3]);
                    Console.WriteLine("      ");

                }

                start();
            }

        }



    }
}