using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string msg) : base(msg) { }
    }

    public class ClassroomNotFoundException : Exception
    {
        public ClassroomNotFoundException(string msg) : base(msg) { }
    }
}
