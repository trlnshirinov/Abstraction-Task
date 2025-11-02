using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abstraction_Task.Interface;

namespace Abstraction_Task
{
    public class User : Account , IPerson
    {
        public static int _counter = 0;
        public string _password;
        public int Id { get;  }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password 
        {
            get => _password;
            set
            {
                if (PasswordChecker(value))
                {
                    _password = value;
                }
            } 
        }

        public User(string fullName , string email, string password)
        {
            _counter++;
            Id = _counter;

            FullName = fullName;
            Email = email;
            Password = password;
        }



        public override bool PasswordChecker(string password)
        {
            if (password.Length <= 8 || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }
            bool hasupper = false;
            bool haslower = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasupper = true;
                else if (char.IsLower(c)) haslower = true;
                else if (char.IsDigit(c)) hasDigit = true;
            }

            return hasupper && haslower && hasDigit;
        }

        public void ShowInfo()
        {
            Console.WriteLine("--------Istifadechi Melumatlari---------");
            Console.WriteLine($"Id: {Id}\n FullName: {FullName}\n Email: {Email}");
        }
    }
}
