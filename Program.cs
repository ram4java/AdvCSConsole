using AdvCSConsole.Assignment;
using AdvCSConsole.Collections;
using AdvCSConsole.Delegates;
using AdvCSConsole.FilesIO;
using AdvCSConsole.LINQ;
using AdvCSConsole.Threads_Tasks;
using System.Reflection.Metadata.Ecma335;
/*
CollectionLib lib = new CollectionLib();

//lib.HandleLists();
//lib.HandleGenericList();

//lib.HandleSet();

//lib.HandleQueue();
//lib.HandleHashtable();
lib.HandleDictionary();
*/

/*
MyClass mc = new MyClass();
AddDeptDelegate deptDelegate = new AddDeptDelegate(mc.AddDept);
deptDelegate("MECH");

DeptListDelegate dlistDelegate = new DeptListDelegate(mc.GetDeptNames);
List<string> dlist = dlistDelegate();

foreach (var item in dlist)
{
    Console.WriteLine(item);
}
Console.WriteLine("---------------");
PrintNumbersDelegate printer = new PrintNumbersDelegate(mc.PrintEvenNumbers);
printer += new PrintNumbersDelegate(mc.PrintOddNumbers);
printer();
*/

/*
BookMyShowLib lib = new BookMyShowLib();
for (int i = 1; i <= 20; i++) {
    Thread audiance = new Thread(new ThreadStart(lib.BookTicket));
    audiance.Name = "Audiance-" + i;
    audiance.Start();
}
*/

/*
//Action delegate :: void
Action<string> sayHello = (string name) => { Console.WriteLine("Hello " + name); };
Action print = () => //as such or maps to :: known as lambda expression
{
    for(int i=1; i<=10; i++) Console.WriteLine(Thread.CurrentThread.Name +": " +i);
};



//functional delegate
Func<int, int, int> Add = (int a, int b) => a + b;
Func<List<string>> GetNames = () => { return new List<string> { "Keerthana", "Rithvik", "Jagadeesh" }; };

//Predicate delegate
//Predicate<> isTodayHoliday = () => { return false; }; :: we can't write predicate without input
Predicate<int> checkPrime = (int target) =>
{
    for (int i = 2; i <= target / 2; i++) {
        if (target % i == 0) return false;
    }
    return true;
};

Console.WriteLine("calling action delegate to print numbers from 1-10..");
print();

Console.WriteLine("addition of 2,3 by calling functional delegator: " + Add(2, 3));

Console.WriteLine("checking 5 is prime or not using predicate delegate: " + checkPrime(5));
*/

/*
MyBank bank = new MyBank();

ThreadStart tt1 = () => { bank.WithDrawCheque(15000); };
ThreadStart tt2 = () => { bank.Deposit(7000); };

Thread ecs = new Thread(tt1);
Thread deposit = new Thread(tt2);

ecs.Start();

Thread.Sleep(10000);

deposit.Start();

ecs.Join();
deposit.Join();

*/

/*
FileTest ft = new FileTest();
ft.CopyFile();
*/
//string str = "this is my string with six words";
//Console.WriteLine("count of words in str: " +str.WordCount());


/*
HrmsContext hrms = new HrmsContext();

//get job by jname :: list of jobs
Console.WriteLine("All Jobs with Jname 'Clerk'");
List<Job> jobs = hrms.FindJobByJname("Clerk");
Console.WriteLine(jobs.Count);
foreach(Job job in jobs) Console.WriteLine(job.Jcode + " - " + job.Jname);
Console.WriteLine("---------------\n");

Console.WriteLine("Single Job with jcode 672");
//get job by jcode :: single job
Job singleJob = hrms.FindJobByJcode(672);
Console.WriteLine(singleJob.Jcode + " - " + singleJob.Jname);
Console.WriteLine("---------------\n");

Console.WriteLine("List of only Job names");
//get only jnames as list
List<string> jnames = hrms.SelectJobNames();
foreach(string jname in jnames) Console.WriteLine(jname);
Console.WriteLine("---------------\n");

Console.WriteLine("List of empName along with Salary");
//get specific columns as list :: ename, salary
var employees = hrms.SelectNameAndSalFromEmployee();
foreach(var emp in employees) Console.WriteLine(emp.Empno + " - " + emp.Ename + " - " + emp.Salary);

double avgSal = employees.Average(x => x.Salary);
Console.WriteLine("Average salary of above list of employees: " + (int)avgSal);

Console.WriteLine("---------------\n");
*/

/*
ThreadTaskTest ttt = new ThreadTaskTest();

//ttt.TestThread();
//Console.WriteLine("----------------------------");
//await ttt.TestTask();

await ttt.ProcessOrder();
*/

FileUtil util = new FileUtil();
//util.CopyBinaryFile();
//util.CopyTextFile();
util.CopyObjectThroughJson();