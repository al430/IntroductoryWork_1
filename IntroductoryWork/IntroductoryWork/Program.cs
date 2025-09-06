using Microsoft.SqlServer.Server;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroductoryWork
{
    public class Student
    {
        public string Name { get; }
        public byte Age { get; }
        
        public Student (string name, byte age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"{Name} - {Age}";
        }
    }

    internal class Program
    {
        static bool ProtectInputName(string name)
        {
            if (name.Length == 0) return false;

            foreach (char c in name)
            {
                if (char.IsDigit(c)) return false;
            }

            return true;
        }

        static bool ProtectInputAge(string age_str, out byte age)
        {
            age = 0;
            if (string.IsNullOrEmpty(age_str)) return false;
            try
            {
                age = Convert.ToByte(age_str);
                return true;
            }
            catch
            {
                return false;
            }
        }

        static string Median(string a, string b, string c)
        {
            string[] arr = new string[] { a, b, c };
            Array.Sort(arr);

            return arr[1];
        }

        static (int, int) Partion(List<Student> list, int beg, int end)
        {
            string x = Median(list[beg].Name, list[(int)((beg+end)/2)].Name, list[end].Name);
            int n = beg;
            int e = beg;
            int g = beg;

            while (end >= n)
            {
                int res = string.Compare(list[n].Name, x);

                if (res < 0)
                {
                    (list[n], list[g], list[e]) = (list[g], list[e], list[n]);
                    e++;
                    g++;
                }
                else if (res == 0)
                {
                    (list[n], list[g]) = (list[g], list[n]);
                    g++;
                }

                n++;
            }

            if (e < 2) return (0, g);
            else return (e - 1, g);
        }

        static void SortParam(List<Student> list, int beg, int end)
        {
            if (end-beg > 1) 
            {
                (int, int) sep_ind = Partion(list, beg, end);

                SortParam(list, beg, sep_ind.Item1);
                SortParam(list, sep_ind.Item2, end);
            }
            else if (end > beg && string.Compare(list[beg].Name, list[end].Name) > 0)
            {
                (list[beg], list[end]) = (list[end], list[beg]);
            }
        }

        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Студент {i+1}");
                Console.WriteLine("Введите имя");
                string name = Console.ReadLine();
                Console.WriteLine("Введите возраст");
                string age_str = Console.ReadLine();

                if (name == "стоп" || age_str == "стоп")
                {
                    if (students.Count >= 3) break;
                    Console.WriteLine("Введите ещё");
                }

                if (ProtectInputName(name) && ProtectInputAge(age_str, out byte age))
                {
                    students.Add(new Student(name, age));
                }
            }

            string menu = Console.ReadLine();
            while (menu != "стоп")
            {
                try
                {
                    switch (Convert.ToInt32(menu))
                    {
                        case 1:
                            Console.WriteLine("Введите имя");
                            string name = Console.ReadLine();
                            Console.WriteLine("Введите возраст");
                            string age_str = Console.ReadLine();

                            if (name == "стоп" || age_str == "стоп")
                            {
                                if (students.Count >= 3) break;
                                Console.WriteLine("Введите ещё");
                            }

                            if (ProtectInputName(name) && ProtectInputAge(age_str, out byte age))
                            {
                                students.Add(new Student(name, age));
                            }
                            break;

                        case 2:
                            Console.WriteLine(students.Count);
                            foreach (var s in students)
                            {
                                Console.WriteLine($"{s.Name} - {s.Age} лет");
                            }
                            break;

                        case 4:
                            int i_min = 0;
                            byte min = byte.MaxValue;

                            int i_max = 0;
                            byte max = 0;

                            for (int i = 0; i<students.Count; i++)
                            {
                                if (students[i].Age < min)
                                {
                                    min = students[i].Age;
                                    i_min = i;
                                }

                                if (students[i].Age > max)
                                {
                                    max = students[i].Age;
                                    i_max = i;
                                }
                            }

                            Console.WriteLine(students[i_min].ToString());
                            Console.WriteLine(students[i_max].ToString());

                            break;


                        case 8:
                            SortParam(students, 0, students.Count - 1);
                            break;

                        case 9:
                            string search = Console.ReadLine();
                            
                            foreach (var s in students)
                            {
                                if (string.Compare(s.Name, search) == 0)
                                {
                                    Console.WriteLine(s.ToString());
                                }
                                else if ((string.Compare(s.Name, search) > 0))
                                {
                                    Console.WriteLine("не найден");
                                    break;
                                }
                            }

                            break;

                            
                    }

                    menu = Console.ReadLine();
                }
                catch
                {

                }
            }
        }
    }
}
