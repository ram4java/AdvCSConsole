using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole
{
    internal struct MyStruct
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public int Marks { get; set; }
        public string Result { get; set; }

        public MyStruct(int id, string name, string course, int marks, string result)
        {
            Id = id;
            Name = name;
            Course = course;
            Marks = marks;
            Result = result;
        }

        public void Display()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Course: {Course}, Marks: {Marks}, Result: {Result}");
        }
    }
}
