using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Collections
{
    internal class Student //: IComparable<Student>
    {
        public string Name { get; set; }
        public string Course { get; set; }
        public int Marks { get; set; }
        public string Result { get; set; }

       /* public int CompareTo(Student? stud2)
        {
            if(this.Marks.CompareTo(stud2.Marks) == 0)
            {
                return this.Name.CompareTo(stud2.Name);
            }
            else
                return this.Marks.CompareTo(stud2.Marks);
        }*/
    }
}
