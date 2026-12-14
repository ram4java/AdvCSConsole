using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{
    
    internal class College
    {
        record CollegeStudent(string name, string course, int marks, string result);

        Dictionary<string, Dictionary<string, List<CollegeStudent>>> college = new(); //Dictionary<string, Dictionary<string, List<CollegeStudent>>>();

        public void AddStudents() { 
            //1. Identify no of departments in college

            //2. loop through no of departments, take its name, then ask no of class rooms in that department

            //3. loop through the class room, take its name, ask no of students in that department

            //4. loop through no of students and add them to list. add list to class room. add class room to dept.
        }
        public void PrintStudents() { 
            //loop through each department => get dictionary entry
                //loop through each classroom => get dictionary entry
                    //sort the list, print students.
        }

    }
}
