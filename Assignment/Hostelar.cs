using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{
    internal class Hostelar : Student
    {
        public int HostelFee {  get; set; }
        public Hostelar(string name, string course) : base(name, course)
        {
            HostelFee = 20000;
        }
        public void PayFee(int fee, int hostelFee) {
            PayFee(fee);
            this.HostelFee -= hostelFee;
        }
    }
}
