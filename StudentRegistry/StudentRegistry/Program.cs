// See https://aka.ms/new-console-template for more information

using StudentRegistry;
using System;


class Program
{
    static Repository<int, Person> repository = new();
    static int idCounter = 1;

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n--- Student Registry System ---");
            Console.WriteLine("1. Add Person");
            Console.WriteLine("2. Get By Id");
            Console.WriteLine("3. Get All");
            Console.WriteLine("4. Update By Id");
            Console.WriteLine("5. Delete By Id");
            Console.WriteLine("6. Exit");
            Console.Write("Enter choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddPerson();
                    break;
                case 2:
                    GetById();
                    break;
                case 3:
                    GetAll();
                    break;
                case 4:
                    UpdateById();
                    break;
                case 5:
                    DeleteById();
                    break;
            }

        } while (choice != 6);
    }

    static void AddPerson()
    {
        Console.WriteLine("1. Student");
        Console.WriteLine("2. Teacher");
        Console.Write("Choose Type: ");
        int type = int.Parse(Console.ReadLine());

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("DOB (yyyy-mm-dd): ");
        DateTime dob = DateTime.Parse(Console.ReadLine());

        Console.Write("Email: ");
        string email = Console.ReadLine();

        if (type == 1)
        {
            Student s = new Student();
            s.Id = idCounter++;
            s.Name = name;
            s.DOB = dob;
            s.Email = email;

            Console.Write("Roll No: ");
            s.RollNo = Console.ReadLine();

            Console.Write("Department: ");
            s.Department = Console.ReadLine();

            Console.Write("Current Semester: ");
            s.CurrentSemester = int.Parse(Console.ReadLine());

            repository.Add(s.Id, s);
        }
        else if (type == 2)
        {
            Teacher t = new Teacher();
            t.Id = idCounter++;
            t.Name = name;
            t.DOB = dob;
            t.Email = email;

            Console.Write("Emp Id: ");
            t.EmpId = Console.ReadLine();

            Console.Write("Subject: ");
            t.Subject = Console.ReadLine();

            Console.Write("Years Experience: ");
            t.YearsExperience = int.Parse(Console.ReadLine());

            repository.Add(t.Id, t);
        }

        Console.WriteLine("Person Added Successfully!");
    }

    static void GetById()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        var person = repository.GetById(id);

        if (person != null)
            Console.WriteLine(person.GetDetails());
        else
            Console.WriteLine("Not Found!");
    }

    static void GetAll()
    {
        var people = repository.GetAll();

        foreach (var person in people)
            Console.WriteLine(person.GetDetails());
    }

    static void UpdateById()
    {
        Console.Write("Enter Id to Update: ");
        int id = int.Parse(Console.ReadLine());

        var person = repository.GetById(id);

        if (person == null)
        {
            Console.WriteLine("Not Found!");
            return;
        }

        Console.Write("New Name: ");
        person.Name = Console.ReadLine();

        Console.Write("New Email: ");
        person.Email = Console.ReadLine();

        if (person is Student s)
        {
            Console.Write("New Department: ");
            s.Department = Console.ReadLine();

            Console.Write("New Semester: ");
            s.CurrentSemester = int.Parse(Console.ReadLine());
        }
        else if (person is Teacher t)
        {
            Console.Write("New Subject: ");
            t.Subject = Console.ReadLine();

            Console.Write("New Experience: ");
            t.YearsExperience = int.Parse(Console.ReadLine());
        }

        repository.Update(id, person);
        Console.WriteLine("Updated Successfully!");
    }

    static void DeleteById()
    {
        Console.Write("Enter Id to Delete: ");
        int id = int.Parse(Console.ReadLine());

        repository.Delete(id);
        Console.WriteLine("Deleted Successfully!");
    }
}