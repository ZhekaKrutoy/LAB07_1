using System;
using LAB07_1;

namespace LAB07_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Worker w1 = new Worker
            (
                "Guiseppe Leonardi",
                new DateTime(1990, 6, 12),
                new DateTime(2013, 5, 6),
                23
            );

            Programmer p1 = new Programmer
            (
                "Alison Krause",
                new DateTime(1990, 6, 12),
                new DateTime(2013, 5, 6),
                Level.MIDDLE
            );

            Manager m1 = new Manager
            (
                "Ritchy Mitchell",
                new DateTime(1995, 3, 12),
                new DateTime(2019, 5, 6),
                12,
                true
            );

            Console.WriteLine("Проверка ToString");
            Console.WriteLine(w1);
            Console.WriteLine(p1);
            Console.WriteLine(m1);

            Console.WriteLine(new string('-', 40));

            Employee w2 = new Worker
            (
                "Guiseppe Leonardi",
                new DateTime(1995, 3, 12),
                new DateTime(2019, 5, 6),
                18
            );

            Employee p2 = new Programmer
            (
                "Alex Dunlop",
                new DateTime(1995, 3, 12),
                new DateTime(2019, 5, 6),
                Level.SENIOR
            );

            Employee m2 = new Manager
            (
                "Ritchy Mitchell",
                new DateTime(1995, 3, 12),
                new DateTime(2019, 5, 6),
                12,
                true
            );

            Worker bobik = new Worker
                (
                 "Eleanora Andreevna",
                 new DateTime (1983, 1, 2),
                 new DateTime (2010, 1, 6),
                 27
                );

            Console.WriteLine("Проверка полиморфизма");

            Console.WriteLine(w2);
            Console.WriteLine($"Зарплата: {w2.TotalSalary()}");

            Console.WriteLine(p2);
            Console.WriteLine($"Зарплата: {p2.TotalSalary()}");

            Console.WriteLine(m2);
            Console.WriteLine($"Зарплата: {m2.TotalSalary()}");

            Console.ReadLine();
        }
    }
}