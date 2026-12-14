using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{
    internal class School : Comparer<Student>
    {
        public List<Student> students = new List<Student>();

        public void AddStudents() {
            students.Add(new DayScholar("Keerthana", "Dotnet"));
            students.Add(new DayScholar("Rupitha", "Java"));
            students.Add(new DayScholar("Navadeep", "Python"));
            students.Add(new DayScholar("Rupitha", "Python"));

            students.Add(new Hostelar("Rithvik", "Java"));
            students.Add(new Hostelar("Jagadeesh", "Dotnet"));
            students.Add(new Hostelar("Keerthana", "Python"));
            students.Add(new Hostelar("Ram", "Java"));
        }

        public void PayFee() {
            foreach (DayScholar student in students) {
                student.PayFee(10000, 5000);
            }
            foreach (Hostelar student in students) {
                student.PayFee(10000, 8000);
            }
        }
        public void DisplayStudentsList() {
            students.Sort(new School());
            foreach (Student student in students) {
                Console.WriteLine("Id: " +student.Id+ ", Name: " + student.Name + 
                                ", Course: " + student.Course + ", Fee: "+ student.Fee);
            }
        }

        public override int Compare(Student? x, Student? y)
        {

            if(x.Fee == y.Fee)
            {
                if (x.Name == y.Name) {
                    if (x.Course == y.Course) { 
                        return x.Id.CompareTo(y.Id);
                    }
                    return x.Course.CompareTo(y.Course);
                }
                return x.Name.CompareTo(y.Name);
            }   
            return x.Fee.CompareTo(y.Fee);
        }
    }
}
