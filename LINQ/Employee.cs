using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.LINQ
{
    internal class Employee
    {
        public int Empno { get; set; }
        public string Ename { get; set; } = string.Empty;
        public int Jcode { get; set; }//foreign key
        public int Deptno { get; set; }//foreign key
        public int Mgrno { get; set; }//foreign key to self table
        public DateTime Hiredate { get; set; }
        public int Salary { get; set; }
        public int Commission { get; set; }

    }
}
