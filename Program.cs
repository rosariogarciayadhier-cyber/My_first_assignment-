



using My_first_assignment;
using System;

namespace My_first_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Community application running...");

            
            Student student = new Student();
            Teacher teacher = new Teacher();

            Console.WriteLine("Objects created successfully.");

            Console.ReadKey();
        }
    }
}
