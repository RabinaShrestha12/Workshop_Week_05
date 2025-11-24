using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    //inheriting the vehicle
    internal class Motorcycle : Vehicle
    {
        public string Type { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Motorcycle Brand: {Brand}, Speed: {Speed} km/h, Type: {Type}");
        }
    }
}
