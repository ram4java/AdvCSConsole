using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.LINQ
{
    internal class Department
    {
        public int Deptno { get; set; }
        public string Dname { get; set; } = string.Empty;
        public int Lcode { get; set; }//foreign key
    }
}
