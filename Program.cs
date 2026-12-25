using System;
using TestAppExam;

namespace ModuleTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Student.students.Add(new Student("Smith", "John", "A.", 20, 85, 90, 78));
        }
    }
}