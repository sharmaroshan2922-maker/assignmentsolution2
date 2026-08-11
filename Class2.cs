using System;
using StudentLibrary;

namespace StudentClient
{
    public class ResearchStudent : Student
    {
        public void ShowData()
        {
            // PUBLIC
            Console.WriteLine("Name: " + Name);

            // PROTECTED
            Console.WriteLine("Department: " + Department);

            // PROTECTED INTERNAL
            Console.WriteLine("College: " + College);

            // PRIVATE - NOT ACCESSIBLE
            // Console.WriteLine("Age: " + Age);

            // INTERNAL - NOT ACCESSIBLE
            // Console.WriteLine("CGPA: " + CGPA);

            // PRIVATE PROTECTED - NOT ACCESSIBLE
            // Console.WriteLine("Address: " + Address);
        }
    }
}