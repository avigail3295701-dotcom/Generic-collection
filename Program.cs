using System.Collections.Generic;
using System.Security.Cryptography;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
    
        Dictionary<char, List<Student>>ClassRome = new Dictionary<char, List<Student>>();

            Console.WriteLine("how many products?");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("enter id");
                int id = int.Parse(Console.ReadLine());

                Console.WriteLine("enter product name");
                string name = Console.ReadLine();

                Console.WriteLine("enter age");
                int age = int.Parse(Console.ReadLine());

                Console.WriteLine("enter  Class");
                char Class = char.Parse(Console.ReadLine());

                Student student = new Student(id, name, age, Class);

                Student.AddStudents(ClassRome, student);
            }
            foreach (char key in ClassRome.Keys)
            {
                Student MinSt = ClassRome[key][0];

                foreach (Student s in ClassRome[key])
                {
                  if(MinSt.Age> s.Age)
                    {
                        MinSt = s;
                    }
                }
                Console.WriteLine(MinSt.name);
            }
            Console.WriteLine(IsValid("{[()]}"));
            Console.WriteLine(IsValid("{)]}"));
            Console.WriteLine(Reverse("Avigail"));
            Console.WriteLine(Reverse("Dina"));

        }
        static bool IsValid(string s)
        {
            Stack<char> sograim = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '{' || s[i] == '(' || s[i] == '[')
                {
                    sograim.Push(s[i]); 
                }
                else
                {
                    if (sograim.Count == 0) { return false; }
                    char top= sograim.Pop();
                    if(top=='{' && s[i] != '}') {  return false; }
                    if (top == '[' && s[i] != ']') { return false; }
                    if (top == '(' && s[i] != ')') { return false; }
                }
            }return true;
        }

        static string Reverse(string s)
        {
            Stack<char> history = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                history.Push(s[i]);
            }
            string Rs = "";
            while (history.Count > 0)
            {
                Rs += history.Pop();
            }
            return Rs;
        }
        
    }
    }
