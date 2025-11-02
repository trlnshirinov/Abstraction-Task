using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abstraction_Task.Interface;

namespace Abstraction_Task
{
    internal class Student : IPerson
    {
        
        public static int _counter = 0;
        public int Id { get; }
        public string FullName { get; set; }
        public double Point { get; set; }

        public Student(string fullName, double point)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("FullName bos ola bilmez.");

            if (point < 0 || point > 100)
                throw new Exception("Point 0-100 araliginda olmalidir.");

            _counter++;
            Id = _counter;
            FullName = fullName;
            Point = point;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id} | FullName: {FullName} | Point: {Point}");
        }
    }
}
