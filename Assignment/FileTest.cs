using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Assignment
{

    internal class FileTest
    {
        //write code to eliminate duplicate records, generate list of unique students
        //and print their details in sorting order of id. Also create a new file with
        //unique student records :: each property of the student seperated by ,
                
        List<Stud> studList = new();
        HashSet<string> lines = new HashSet<string>();
        public void CopyFile()
        {
            TextReader reader = new StreamReader("D:\\Students.txt");
            TextWriter writer = new StreamWriter("D:\\StudentsCopy.txt");
            string line;
            while ((line = reader.ReadLine()) != null) {
                lines.Add(line);                
            }
            foreach (string studrecord in lines)
            {
                string[] props = studrecord.Split(",");
                studList.Add(new Stud(int.Parse(props[0]), props[1], props[2], int.Parse(props[3])));
            }
            studList.Sort(new StudComparer());
            foreach (Stud stud in studList)
            {
                string newRecord = "" + stud.id + ", " + stud.name + ", " + stud.course + ", " + stud.marks;
                Console.WriteLine(newRecord);
                writer.WriteLine(newRecord);
            }
            writer.Flush();
        }   
        
    }    
}
