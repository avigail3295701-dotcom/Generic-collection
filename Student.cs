using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Student
    {
        public int id { get; set; }
        public string name{get; set; }
        public int Age { get; set; }
        public char Class { get; set; }

        public Student(int id, string name, int age, char Class)
        {
            this.id = id;
            this.name = name;
            this.Age = age;
            this.Class = Class;
        }

        public static void AddStudents(Dictionary<char, List<Student>> e, Student s )
        {
            if (e.ContainsKey(s.Class))
            {
                e[s.Class].Add(s);
            }
            else
            {
                e[s.Class] = new List<Student>();
                e[s.Class].Add(s);
            }
        }


    }
}
