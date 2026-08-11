
using System;

namespace lab1_AccessModifider
{
        public class TestStudent
        {
            public void Test()
            {
                Student student = new Student();

                // Accessible
                Console.WriteLine(student.Name);
                Console.WriteLine(student.CGPA);
                Console.WriteLine(student.College);

                // Not accessible
                // Console.WriteLine(student.Age);
                // Console.WriteLine(student.Department);
                // Console.WriteLine(student.Address);
            }
        }
    }


