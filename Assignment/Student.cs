using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{
    internal class Student
    {
        private static int _schoolId = 1001;
        private int _studentId;
        public int Id { get { return this._studentId; } }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Fee { get; set; }

        public Student(string name, string course)
        {
            _studentId = _schoolId++;
            Name = name;
            Course = course;
            Fee = 30000;
        }

        protected void PayFee(int fee) { 
            this.Fee -= fee;
        }
    }
}
