using System;
using System.Text.Json.Serialization;

namespace Prvnicviceni
{
    internal class Program
    {
        // {}  - alt gr + b / n
        // []  - alt gr + f / g
        // ()  - shift + 8 / 9
        static void Main(string[] args)
        {
            /*
            int a = 5;
            int b = 2;


            Console.WriteLine("Aplikace pro mocnění");
            //^ - levý alt + num94 
            Double výsledek = Math.Pow(a, b);
            // $ - alt gr + ů
            Console.WriteLine($"Číslo {a} na {b}. mocninu je {výsledek}");
            */

            string jméno = "Honza";
            Console.WriteLine(jméno);
            var list = new List<string>() { "Pepa", "Karel", "Mirek", "Kryštof" };
            Console.WriteLine($"Jméno na pozici 3:{list[3]}");
            
            // string jmeno = " seznam jmen: {String.Join (", ", list)}";

            list.Add("Jirka");

            string jmeno = $"seznam jmen: {String.Join(", ", list)}";

            Console.WriteLine(jmeno);

            list.RemoveAt(0);
            jmeno = $"seznam jmen: {String.Join(", ", list)}";
            Console.WriteLine(jmeno);

            list.Remove("Karel");
            jmeno = $"seznam jmen: {String.Join(", ", list)}";
            Console.WriteLine(jmeno);

            var sl = new Student("Jan", "Novák", 20);
            var s2 = new Student("Petr", "Svoboda", 22);
            var s3 = new Student("Karel", "Černý", 25);
            var s4 = new Student("Kryštof", "Bílý", 23);

            Console.WriteLine(sl.jméno);
            Console.WriteLine(s2.jméno);

            var liststud = new List<Student>() { };
            liststud.Add(sl);
            liststud.Add(s2);
            liststud.Add(s3);
            liststud.Add(s4);


            // foreach - kód, který se provede pro každý prvek

            foreach (var student in liststud)
            {
                Console.WriteLine($"Jméno: {student.jméno}, příjmení: {student.příjmení}, věk: {student.věk}");
            }

            var SeznamStudentu = new List<Student>()
            { 
                new Student("Jan", "Lukavský", 23),
                new Student("Petr", "Svoboda", 22),
                new Student("Karel", "Černý", 25),
                new Student("Kryštof", "Bílý", 23),
                new Student("Eva", "Novotná", 21),
                new Student("Anna", "Dvořáková", 24)
            };
            foreach (var student in SeznamStudentu)
            {
                Console.WriteLine($"Jméno: {student.jméno}");
            }
            Console.WriteLine("Počet studentů:" + SeznamStudentu.Count);
            var průměrnýVěk = SeznamStudentu.Average(s => s.věk);
            Console.WriteLine(sl.Popis());

        }
    }

    public class Student
    {
        // prázdný konstruktor
        public Student() { }

        public String jméno;
        public String příjmení;
        public int věk;

        public Student(String jméno, String příjmení, int věk)
        {
            this.jméno = jméno;
            this.příjmení = příjmení;
            this.věk = věk;
        }
        public string Popis()
        {
            return $"Jméno: {jméno}, příjmení: {příjmení}, věk: {věk}";

        }
        public string JinyZapisPopis () => $"Jméno: {jméno}, příjmení: {příjmení}, věk: {věk}";
    }
}
