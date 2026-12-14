using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Delegates
{
    //we will declare delegates to all of the below methods
    public delegate void AddDeptDelegate(string dname); //AddDept(string)
    public delegate void PrintNumbersDelegate(); //PrintNumbers()
    public delegate bool PrimeCheckDelegate(int num); //bool IsPrime(int)
    public delegate int NetSalDelegate(int sal, int attn); //int GetNetSal(int, int)
    public delegate List<string> DeptListDelegate(); //List<string> GetDeptNames()


    internal class MyClass
    {
        
        List<string> deptnames;
        public MyClass() { 
            deptnames = new(){ "CSE","ECE","EEE"};
        }
        public void PrintOddNumbers() {
            for (int i = 0; i <= 10; i++) {
                if(i %2 != 0)
                    Console.WriteLine("oddnumber: " + i);
            }
        }
        public void PrintEvenNumbers()
        {
            for (int i = 0; i <= 10; i++)
            {
                if (i % 2 == 0)
                    Console.WriteLine("evennumber: " + i);
            }
        }
        public Boolean IsPrime(int target) {
            if (target == 0 || target == 1) return false;

            for (int i = 2; i <= target / 2; i++) {
                if (target % i == 0) return false;
            }
            return true;
        }
        public int GetNetSal(int salary, int attendance) {
            double salPerDay = salary / 30;
            double netsal = salPerDay * attendance;
            return (int) netsal;
        }

        public List<string> GetDeptNames() {
            return deptnames;
        }

        public void AddDept(string dept) {
            deptnames.Add(dept);
            Console.WriteLine("new department added successfully");
        }
    }
}
