using System;
using System.Collections.Generic;
using System.Xml.Linq;
using ConsoleApp;

List<Classroom> classrooms = FileSystem.Load();

while (true)
{
    Console.WriteLine("\n 1. Create Classroom:");
    Console.WriteLine("2. Create Student:");
    Console.WriteLine("3. Show all students:");
    Console.WriteLine("4. Show picked students:");
    Console.WriteLine("5. Remove students:");
    Console.WriteLine("0. Exit");

    Console.WriteLine("Choose:");
    string choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                Console.WriteLine("Classroom name:");
                string cname = Console.ReadLine();

                while (!cname.isValidClassName())
                {
                    Console.WriteLine("Wrong format. Input new name");
                    cname = Console.ReadLine();

                }
                Console.WriteLine("Type: 1)Backend or 2)Frontend:");
                int type = int.Parse(Console.ReadLine());
                var ctype = type == 1 ? ClassroomType.Backend : ClassroomType.Frontend;

                classrooms.Add(new Classroom(cname, ctype));
                FileSystem.Save(classrooms);
                Console.WriteLine("Classroom was created");
                break;

            case "2":
                if (classrooms.Count == 0)
                    throw new ClassroomNotFoundException("No any classrooms");

                Console.Write("Student name: ");
                string name = Console.ReadLine();
                while (!name.IsValidName())
                {
                    Console.Write("Invalid format. Enter again: ");
                    name = Console.ReadLine();
                }

                Console.Write("Student surname: ");
                string surname = Console.ReadLine();
                while (!surname.IsValidName())
                {
                    Console.Write("Wrong format.Enter again: ");
                    surname = Console.ReadLine();
                }

                Console.WriteLine("Select a classroom:");
                foreach (var cl in classrooms)
                    Console.WriteLine($"{cl.Id}. {cl.Name} ({cl.Type})");

                int cid = int.Parse(Console.ReadLine());
                Classroom classroom = null;

                
                foreach (var c in classrooms)
                {
                    if (c.Id == cid)
                    {
                        classroom = c;
                        break;
                    }
                }

                if (classroom == null)
                    throw new ClassroomNotFoundException("Selected classroom not found!");

                classroom.AddStudents(new Student(name, surname));
                FileSystem.Save(classrooms);

                Console.WriteLine("Student added successfully.");
                break;

            case "3":
                foreach (var c in classrooms)
                {
                    Console.WriteLine($"Classroom: {c.Name} ({c.Type})");
                    foreach (var s in c.Students)
                        Console.WriteLine($" {s}");
                }
                break;

            case "4":
                Console.Write("Enter classroom ID: ");
                int cid2 = int.Parse(Console.ReadLine());
                Classroom selected = null;

                foreach (var c in classrooms)
                {
                    if (c.Id == cid2)
                    {
                        selected = c;
                        break;
                    }
                }

                if (selected == null)
                    throw new ClassroomNotFoundException("Classroom not found!");

                Console.WriteLine($"\nStudents in {selected.Name}:");
                foreach (var s in selected.Students)
                    Console.WriteLine($" {s}");
                break;

            case "5":
                Console.Write("Enter student ID to delete: ");
                int sid = int.Parse(Console.ReadLine());
                bool found = false;

                foreach (var c in classrooms)
                {
                    Student st = null;

                 
                    foreach (var s in c.Students)
                    {
                        if (s.Id == sid)
                        {
                            st = s;
                            break;
                        }
                    }

                    if (st != null)
                    {
                        c.DeleteStudent(sid);
                        found = true;
                        break;
                    }
                }

                if (!found)
                    throw new StudentNotFoundException("Student not found!");

                FileSystem.Save(classrooms);
                Console.WriteLine("Student deleted successfully.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
