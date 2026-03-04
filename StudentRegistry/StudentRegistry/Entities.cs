using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace StudentRegistry
{
    public abstract class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DOB { get; set; }
        public string Email { get; set; }

        public abstract string GetDetails();
    }

    class Student : Person
    {
        public string RollNo { get; set; }
        public string Department { get; set; }
        public int CurrentSemester { get; set; }

        public override string GetDetails()
        {
            return $"[Student] Id: {Id}, Name: {Name}, DOB: {DOB.ToShortDateString()}, Email: {Email}, RollNo: {RollNo}, Dept: {Department}, Semester: {CurrentSemester}";
        }
    }
    class Teacher : Person
    {
        public string EmpId { get; set; }
        public string Subject { get; set; }
        public int YearsExperience { get; set; }
        public override string GetDetails()
        {
            return $"[Teacher] Id: {Id}, Name: {Name}, DOB: {DOB.ToShortDateString()}, Email: {Email}, EmpId: {EmpId}, Subject: {Subject}, Experience: {YearsExperience} years";
        }
    }

}


