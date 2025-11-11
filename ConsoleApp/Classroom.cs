using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public enum ClassroomType
    {
        Backend,
        Frontend

    }
    public class Classroom
    {
        private static int _IdCounter = 1;

        public int Id { get; private set; }
        public string Name { get; set; }
        public ClassroomType Type { get; set; }

        public List<Student> Students { get; set; } = new List<Student>();

        public Classroom(string name, ClassroomType type)
        {
            Id = _IdCounter++;
            Name = name;
            Type = type;
        }

        public void AddStudents(Student s)
        {
            int limit = Type == ClassroomType.Backend ? 20 : 15;
            if (Students.Count >= limit)
            {
                Console.WriteLine("Classroom is full");
                return;
            }
            Students.Add(s);
        }

        public Student FindId(int id)
        {
            foreach(var s in Students)
            {
                if(s.Id == id)
                {
                    return s;
                }
            }
            return null;
        }

        public void DeleteStudent(int id)
        {
            var student = FindId(id);
            if (student == null)
                throw new StudentNotFoundException($"{Id} hasnt found");

            Students.Remove(student);
            Console.WriteLine($"Telebe: {student.Name} removed");
        }
    }
}
