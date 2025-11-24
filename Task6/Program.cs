using System;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create store object
            ElectronicsStore store = new ElectronicsStore();

            // Create Laptop and Smartphone objects
            Laptop laptop = new Laptop("Asus", 120000);
            Smartphone phone = new Smartphone("Samsung", 80000);

            // Add devices to the store
            store.AddDevice(laptop);
            store.AddDevice(phone);

            // Display all device details (including child-specific methods)
            store.ShowAllDeviceDetails();
        }
    }
}
