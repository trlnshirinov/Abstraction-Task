using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction_Task
{
    internal class Group
    {
        public Student[] _students;
        public string GroupNo { get; private set; }
        public int StudentLimit { get; private set; }

        public Group(string groupNo, int studentLimit)
        {
            while (!CheckGroupNo(groupNo))
            {
                Console.WriteLine("\nQrup nomresi yanlisdir! Qaydalar::");
                Console.WriteLine("2 boyuk herfle baslamalidir (məs: AP)");
                Console.WriteLine("Ardinca ise 3 reqem gelmelidir (məs: 101)");
                Console.Write("Yeniden groupNo daxil edin: ");
                groupNo = Console.ReadLine();
            }

            while (studentLimit < 5 || studentLimit > 18)
            {
                Console.WriteLine("\nStudent limit 5-18 arasi olmalidir");
                Console.Write("Yeniden daxil edin: ");
                int.TryParse(Console.ReadLine(), out studentLimit);
            }

            GroupNo = groupNo;
            StudentLimit = studentLimit;
            _students = new Student[0];
        }


        public bool CheckGroupNo(string groupNo)
        {
            if (string.IsNullOrWhiteSpace(groupNo)) return false;
            if (groupNo.Length != 5) return false;
            return char.IsUpper(groupNo[0]) && char.IsUpper(groupNo[1]) &&
                   char.IsDigit(groupNo[2]) && char.IsDigit(groupNo[3]) && char.IsDigit(groupNo[4]);
        }

        public void AddStudent(Student student)
        {
            if (_students.Length >= StudentLimit)
            {
                Console.WriteLine("Limit kecildi elave etmek mumkun deyil!");
                return;
            }

            Array.Resize(ref _students, _students.Length + 1);
            _students[^1] = student;
            Console.WriteLine($"{student.FullName} qrupa elave olundu.");
        }

        public Student GetStudent(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public Student[] GetAllStudents()
        {
            return _students;
        }
    }
}
