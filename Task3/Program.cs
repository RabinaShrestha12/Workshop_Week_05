// Program.cs
using System;
using Task3;
using Task4;

class Program
{
    static void Main(string[] args)
    {
        // PRINTER CLASS DEMO
       
        Printer p = new Printer();

        p.Print("Hello World");
        p.Print(100);
        p.Print("Repeat Message", 4);

        Console.WriteLine("\n Teacher Classes Demo \n");

        // TEACHER CLASSES DEMO
        

        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Sita";
        Console.WriteLine("Nepali Teacher: " + nt.Name);
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine();

        EnglishTeacher et = new EnglishTeacher();
        et.Name = "gita";
        Console.WriteLine("English Teacher: " + et.Name);
        // uses base class method
        et.Teaching();  
        et.SalaryInfo();

        Console.WriteLine();
    }
}
