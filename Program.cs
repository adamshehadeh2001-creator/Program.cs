// See https://aka.ms/new-console-template for more information
using System;class Program
{
    static void Main(string[] args)
    {
        SalaryWorker emp1 = new SalaryWorker(123, "Martha", "Perez", 56785.59);

        HourlyWorker emp2 = new HourlyWorker(435, "Joe", "Smith", 42.5, 18.67);

        CommissionWorker emp3 = new CommissionWorker(356, "Anthony", "Mendez", 30563.56, 0.003, 57864.53);

        PieceWorker emp4 = new PieceWorker(452, "Jimmy", "James", 0.50, 1201);

        Console.WriteLine(emp1.displayData());
        Console.WriteLine("Weekly Pay: " + emp1.earnings());

        Console.WriteLine();

        Console.WriteLine(emp2.displayData());
        Console.WriteLine("Weekly Pay: " + emp2.earnings());

        Console.WriteLine();

        Console.WriteLine(emp3.displayData());
        Console.WriteLine("Weekly Pay: " + emp3.earnings());

        Console.WriteLine();

        Console.WriteLine(emp4.displayData());
        Console.WriteLine("Weekly Pay: " + emp4.earnings());
    }
}