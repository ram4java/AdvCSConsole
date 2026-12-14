using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{
    internal class StudComparer : IComparer<Stud>
    {
        public int Compare(Stud? x, Stud? y)
        {
            return x.id.CompareTo(y.id);
        }
    }
}
