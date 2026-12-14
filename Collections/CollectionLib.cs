using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Collections
{
    internal class CollectionLib    
    {
        public void HandleTuple() {
            var tuple1 = Tuple.Create("Ram");//tuple once created becomes readonly /immutable

        }
        public void HandleLists() { 
            ArrayList al = new ArrayList();
            Console.WriteLine("initial size: " + al.Count);
            Console.Write("Elements in al :: ");
            foreach(var item in al)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("");
            al.Add(2);//Adding integer
            al.Add("Hello");//Adding string
            al.Add(3.14);//Adding double
            al.Add("Hello");
            Console.WriteLine("size after adding 3 elements : " + al.Count);
            Console.Write("Elements in al :: ");
            foreach (var item in al)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("");
            al.Add(true);//Adding boolean
            al.Add(new Student() { Name = "John", Course = "Math", Marks = 85, Result = "Pass" });//Adding custom object
            Console.WriteLine("size after adding 2 more elements : " + al.Count);
            Console.Write("Elements in al :: ");
            foreach (var item in al)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine("");

            al.Sort(); // This will throw an exception because the ArrayList contains different types that cannot be compared
        }
        public void HandleGenericList()
        {
            List<string> names = new(); //new List<string>();
            names.Add("Rithvik");
            names.Add("Keerthana");
            names.Add("Jagadeesh");
            names.Add("Akhil");
            names.Add("Tarun");
            names.Add("Ganesh");
            foreach(string item in names)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("------------");
            names.Sort();//Sorts the list in ascending order
            foreach (string item in names)
            {
                Console.WriteLine(item);
            }
        }
        public void HandleSet() {
            //HashSet<string> names = new(); //HashSet<string>();
            
            /*SortedSet<string> names = new(); //SortedSet<string>();
            names.Add("Rithvik");
            names.Add("Rithvik");
            names.Add("Keerthana");
            names.Add("Jagadeesh");
            names.Add("Akhil");
            names.Add("Tarun");
            names.Add("Ganesh");
            names.Add("Jagadeesh");
            
            foreach (string item in names)
            {
                Console.WriteLine(item);
            }
            */

            SortedSet<Student> students = new(new StudentComparer()); //SortedSet<Student>();
            students.Add(new Student() { Name = "Jagadeesh", Course = "Java", Marks = 85, Result = "Pass" });
            students.Add(new Student() { Name = "Roshini", Course = "Java", Marks = 88, Result = "Pass" });
            students.Add(new Student() { Name = "Akhil", Course = "Dotnet", Marks = 88, Result = "Pass" });
            students.Add(new Student() { Name = "Keerthana", Course = "Python", Marks = 70, Result = "Pass" });
            students.Add(new Student() { Name = "Tarun", Course = "Dotnet", Marks = 60, Result = "Pass" });

            foreach (Student item in students)
            {
                Console.WriteLine(item.Name + " " + item.Course + " " + item.Marks + " " + item.Result);
            }
        }
        public void HandleQueue() {
            Queue<string> names = new Queue<string>();
            names.Enqueue("Rithvik");
            names.Enqueue("Keerthana");
            names.Enqueue("Jagadeesh");
            names.Enqueue("Akhil");
            names.Enqueue("Tarun");

            foreach (string item in names)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("First element in the queue: " + names.Peek());
            Console.WriteLine("Removing first element in queue: " + names.Dequeue());
            foreach (string item in names)
            {
                Console.WriteLine(item);
            }
        }
        public void HandleStack() { 
        
        }
        public void HandleLinkedList() { 
            LinkedList<string> names = new LinkedList<string>();
            LinkedListNode<string> rithvikNode =  names.AddLast("Rithvik");
            LinkedListNode<string> keerthanaNode = names.AddAfter(rithvikNode, "Keerthana");
            names.AddBefore(keerthanaNode, "Jagadeesh");
            //practice adding more nodes, more elements, remove few nodes, elements, traverse
        }
        public void HandleHashtable() { 
            Hashtable ht = new Hashtable();
            ht.Add("Rithvik", 85);
            ht.Add("Keerthana", 88);
            ht.Add(12, 70);
            ht.Add("Akhil", 60);
            ht.Add("Tarun", true);

            Console.WriteLine("marks of keerthana: " + ht["Keerthana"]);
            ht.Remove(12);//12-70 pair will removed

            
            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " " + item.Value);
            }
        }
        public void HandleDictionary() { 
            //Dictionary<string, int> marks = new Dictionary<string, int>();
            SortedDictionary<string, int> marks = new SortedDictionary<string, int>();
            marks.Add("Rithvik", 85);
            marks.Add("Keerthana", 88);
            marks.Add("Akhil", 60);
            marks.Add("Tarun", 70);
            //marks.Add(22, 22);//This will throw an error because the key type is string, not int
            //Console.WriteLine("marks of keerthana: " + marks["Keerthana"]);
            
            foreach (var item in marks)
            {
                Console.WriteLine(item.Key + " " + item.Value);
            }
        }


        record Course(string Name, int Duration, string modules, int Fee);
        public void HandleRecord()
        {
            var javaCourse = new Course("Java", 6, "Core Java, Advanced Java", 25000);
            var dotnetCourse = new Course("Dotnet", 6, "C#, ASP.Net, ADO.Net", 30000);

            Console.WriteLine("modules in dotnet course: " + dotnetCourse.modules);
        }
    }
}
