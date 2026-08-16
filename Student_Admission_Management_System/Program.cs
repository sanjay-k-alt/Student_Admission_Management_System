using System;

namespace Student_Admission_Management_System
{
    // Class
    public class Student
    {
        // Private fields - Access Modifier
        private int studentId;
        private string studentName;
        private int age;
        private string course;

        // Constructor
        public Student(int studentId, string studentName, int age, string course)
        {
            this.studentId = studentId;
            this.studentName = studentName;
            this.age = age;
            this.course = course;
        }

        // Method
        public void DisplayDetails()
        {
            Console.WriteLine();
            Console.WriteLine("----- Student Admission Details -----");
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Age          : " + age);
            Console.WriteLine("Course       : " + course);
            Console.WriteLine();
            Console.WriteLine("Admission Successful!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Student Admission Management System =====");

            Console.Write("Enter Student ID: ");
            int studentId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            string studentName = Console.ReadLine();

            Console.Write("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Course: ");
            string course = Console.ReadLine();

            // Object creation
            Student student = new Student(
                studentId,
                studentName,
                age,
                course
            );

            // Display details
            student.DisplayDetails();

            Console.ReadLine();
        }
    }
}