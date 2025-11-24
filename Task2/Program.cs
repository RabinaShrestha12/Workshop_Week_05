namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create Car object
            Car car = new Car();
            car.Brand = "Honda";
            car.Speed = 150;
            car.Seats = 5;

            // Create Motorcycle object
            Motorcycle bike = new Motorcycle();
            bike.Brand = "Yamaha";
            bike.Speed = 180;
            bike.Type = "Sports";

            // Demonstrating code and reusability from base class
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
        }
    }
}
