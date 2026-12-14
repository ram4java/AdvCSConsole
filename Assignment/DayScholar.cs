using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{
    internal class DayScholar : Student
    {
        public int TransportFee {  get; set; }
        public DayScholar(string name, string course) : base(name, course)
        {
            TransportFee = 25000;
        }
        public void PayFee(int fee, int transportFee)
        {
            PayFee(fee);
            this.TransportFee -= transportFee;
        }
    }
}
