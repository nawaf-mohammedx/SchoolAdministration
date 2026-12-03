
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
            Console.WriteLine("3. Delete Student");
            Console.WriteLine("4. Exit");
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
                    DeleteStudent();
                    break;
                case "4":
                    Console.WriteLine("you have selected option 4");
                    Console.WriteLine("Exiting the program...");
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
            string[] newStudent =
            {
                CurrentUserID.ToString(),
                CurrentUserName,
                age,
                phoneNumber

            };
            Array.Resize(ref Students, Students.Length + 1);
            Students[Students.Length - 1] = newStudent;
            Console.WriteLine("Student added successfully!");
            Console.WriteLine("Student ID: " + CurrentUserID);
            Console.WriteLine("================================================================");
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
                Console.WriteLine("================================================================");

                start();
            }

        }

        static void DeleteStudent()
        {
            Console.WriteLine("Enter the ID of the student to delete:");
            string idToDelete = Console.ReadLine();
            bool studentFound = false;
            for (int i = 0; i < Students.Length; i++)
            {
                if (Students[i][0] == idToDelete)
                {
                    studentFound = true;
                    // Remove the student by shifting elements
                    for (int j = i; j < Students.Length - 1; j++)
                    {
                        Students[j] = Students[j + 1];
                    }
                    Array.Resize(ref Students, Students.Length - 1);
                    Console.WriteLine("Student deleted successfully!");
                    break;
                }
            }
            if (!studentFound)
            {
                Console.WriteLine("Student with ID " + idToDelete + " not found.");
            }
            Console.WriteLine("================================================================");
            start();

        }
    }
}