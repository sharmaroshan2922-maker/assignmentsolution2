using System;
using StudentLibrary;

namespace StudentClient
{
    class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();

            // PUBLIC
            Console.WriteLine("Name: " + student.Name);

            // PRIVATE
            // Console.WriteLine("Age: " + student.Age);

            // PROTECTED
            // Console.WriteLine("Department: " + student.Department);

            // INTERNAL
            // Console.WriteLine("CGPA: " + student.CGPA);

            // PROTECTED INTERNAL
            // Console.WriteLine("College: " + student.College);

            // PRIVATE PROTECTED
            // Console.WriteLine("Address: " + student.Address);

            Console.ReadLine();
        }
    }
}