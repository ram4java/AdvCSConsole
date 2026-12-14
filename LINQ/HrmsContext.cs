using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.LINQ
{
    internal class HrmsContext //: DbContext
    {
        //DbSet<Employee> Employees { get; set; }
        List<Employee> Employees = new();
        List<Department> Departments = new();
        List<Job> Jobs = new();
        List<Location> Locations = new();
        public HrmsContext() {

            Jobs = new List<Job>()
            {
                new Job(){Jcode=667,Jname="Clerk"},
                new Job(){Jcode=668,Jname="Trainee"},
                new Job(){Jcode=669,Jname="Analyst"},
                new Job(){Jcode=670, Jname="SalesPerson"},
                new Job(){Jcode=671,Jname="Manager"},
                new Job(){Jcode=672,Jname="President"},
                new Job(){Jcode=673,Jname="Clerk"}

            };
            Locations = new List<Location>()
            {
                new Location(){Lcode=122,Lname="Chicago"},
                new Location(){Lcode=123,Lname="Atlanta"},
                new Location(){Lcode=124,Lname="New York"},
                new Location(){Lcode=125,Lname="Paris"}
            };

            Departments = new List<Department>()
            {
                new Department(){Deptno=10,Dname="Accounting",Lcode=123},
                new Department(){Deptno=20,Dname="Research",Lcode=124},
                new Department(){Deptno=30,Dname="Sales",Lcode=125},
                new Department(){Deptno=40,Dname="Operations",Lcode=122},
                new Department(){Deptno=50,Dname="Finance",Lcode=122},
                new Department(){Deptno=60,Dname="Sales",Lcode=122},
                new Department(){Deptno=70,Dname="HR",Lcode=122}
            };

            Employees = new List<Employee>()
            {
                new Employee(){Empno=1,Ename="Venkat",Jcode=672,Deptno=40,Mgrno=0,Hiredate=new DateTime(2005,1,1),Salary=1200000,Commission=200000},
                new Employee(){Empno=2,Ename="Nirmala",Jcode=671,Deptno=20,Mgrno=1,Hiredate=new DateTime(2005,2,1),Salary=1000000,Commission=150000},
                new Employee(){Empno=3,Ename="Pradeep",Jcode=669,Deptno=40,Mgrno=1,Hiredate=new DateTime(2006,3,1),Salary=800000,Commission=100000},
                new Employee(){Empno=4,Ename="Srinivas",Jcode=669,Deptno=30,Mgrno=1,Hiredate=new DateTime(2007,4,1),Salary=600000,Commission=50000},
                new Employee(){Empno=5,Ename="Krishna",Jcode=668,Deptno=50,Mgrno=2,Hiredate=new DateTime(2008,5,1),Salary=400000,Commission=0},
                new Employee(){Empno=6,Ename="Deepa",Jcode=668,Deptno=60,Mgrno=3,Hiredate=new DateTime(2005,6,1),Salary=300000,Commission=0},
                new Employee(){Empno=7,Ename="Keerthi",Jcode=668,Deptno=70,Mgrno=4,Hiredate=new DateTime(2007,7,1),Salary=300000,Commission=0}
            };
        }

        public List<Job> FindAllJobs() {
            return Jobs;
        }
        public List<Job> FindJobByJname(string Jname) {
            /*List<Job> filteredJobs = new();
            foreach (Job job in this.Jobs) {
                if (job.Jname == Jname) { filteredJobs.Add(job); }
            }
            return filteredJobs;
            */
            return Jobs.Where(job=>job.Jname == Jname).ToList();
        }
        public Job FindJobByJcode(int Jcode)
        {
            /*
            foreach (Job job in this.Jobs) {
                if (job.Jcode == Jcode) { return job; }
            }
            return null;
            */
            return Jobs.Find(job => job.Jcode == Jcode);
        }

        public List<string> SelectJobNames() {

           /* List<string> jnames = new();
            foreach (Job job in Jobs) {
                jnames.Add(job.Jname);   
            }
            return jnames;
           **/
            return Jobs.Select(job => job.Jname).ToList();
        }
        public IEnumerable<EmpDto> SelectNameAndSalFromEmployee() {

            return Employees.Select(emp => new EmpDto(emp.Empno, emp.Ename, emp.Salary))
                            .ToList().OrderByDescending(emp=>emp.Salary); //.OrderBy(dto=>dto.Salary);

        }

        public IEnumerable<EmpDto> SelectBySalary(int salary) { 
            IEnumerable<EmpDto> dtos = (from emp in Employees 
                                        where emp.Salary >=  salary 
                                        select new EmpDto(emp.Empno, emp.Ename, emp.Salary))
                                        //.Where(emp=> emp.Deptno ==  40)
                                        //.Select(emp=>new EmpDto(emp.Ename, emp.Salary))
                                        .ToList();            

            IEnumerable<EmpDto> dtos2 = Employees
                                        .Where(emp=>emp.Salary >= salary)
                                        .Select(emp=> new EmpDto(emp.Empno, emp.Ename, emp.Salary))
                                        .ToList();

            return dtos;
        }
        
    }
}
