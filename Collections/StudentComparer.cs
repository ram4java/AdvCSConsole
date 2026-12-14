using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Collections
{
    internal class StudentComparer : IComparer<Student>
    {
        public int Compare(Student x, Student y)
        {
            if (x.Marks == y.Marks)
            {
                return x.Name.CompareTo(y.Name);
            }
            return x.Marks.CompareTo(y.Marks);
        }
    }
}
