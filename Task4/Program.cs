namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // NepaliTeacher object
            NepaliTeacher nepali = new NepaliTeacher();
            nepali.Name = "Sita";
            Console.WriteLine("Name: " + nepali.Name);
            nepali.Teaching();      // overridden method
            nepali.SalaryInfo();    // sealed method

            Console.WriteLine();

            // EnglishTeacher object
            EnglishTeacher english = new EnglishTeacher();
            english.Name = "John";
            Console.WriteLine("Name: " + english.Name);
            english.Teaching();     // inherited behavior
            english.SalaryInfo();   // sealed method
        }
    }
}
