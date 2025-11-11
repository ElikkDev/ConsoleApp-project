using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Student 
    {
        private static int _IdCounter = 1;

        public int Id { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        public Student(string name, string surname)
        {
            Id = _IdCounter++;
            Name = name;
            Surname = surname;
        }

        public override string ToString()
        {
            return $"ID:{Id}, Name:{Name}, Surname:{Surname}";
        }
    }
}
