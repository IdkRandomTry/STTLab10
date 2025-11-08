using System;   

namespace Vehicle
{
    // Base class Vehicle
    class Vehicle
    {
        protected int speed;
        protected int fuel;

        // Constructor
        public Vehicle(int speed, int fuel)
        {
        this.speed = speed;
        this.fuel = fuel;
        }

        // Virtual method ShowInfo - can be overridden in derived classes
        public virtual void ShowInfo()
        {
        Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} liters");
        }

          // Virtual method Drive - can be overridden in derived classes
        public virtual void Drive()
        {
        fuel -= 5;
        Console.WriteLine("Vehicle is moving...");
        }
    }

    // Derived class Car
    class Car : Vehicle
    {
        private int passengers;

        // Constructor
        public Car(int speed, int fuel, int passengers) : base(speed, fuel)
        {
        this.passengers = passengers;
        }

        // Override Drive method
        public override void Drive()
        {
        fuel -= 10;
        Console.WriteLine("Car is moving with passenger");
        }

        // Override ShowInfo method
        public override void ShowInfo()
        {
            Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} liters, Passengers: {passengers}");
        }
    }

    // Derived class Truck
    class Truck : Vehicle
    {
        private double cargoWeight;

        // Constructor
        public Truck(int speed, int fuel, double cargoWeight) : base(speed, fuel)
        {
        this.cargoWeight = cargoWeight;
        }

        // Override Drive method
        public override void Drive()
        {
        fuel -= 15;
        Console.WriteLine("Truck is moving with cargo");
        }

        // Override ShowInfo method
        public override void ShowInfo()
        {
        Console.WriteLine($"Speed: {speed} km/h, Fuel: {fuel} liters, Cargo Weight: {cargoWeight} kg");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Demonstrating Inheritance and Method Overriding ===\n");

            // Create objects of each class
            Vehicle vehicle = new Vehicle(60, 50);
            Vehicle car = new Car(120, 60, 4);
            Vehicle truck = new Truck(80, 100, 5000.5);

            // Store them in a Vehicle array (base-class references)
            Vehicle[] vehicles = new Vehicle[] { vehicle, car, truck };

            // Loop through the array and call methods
            for (int i = 0; i < vehicles.Length; i++)
            {
                Console.WriteLine($"--- Vehicle {i + 1} ---");
      
                // Show initial info
                Console.Write("Before Drive: ");
                vehicles[i].ShowInfo();
   
                // Drive the vehicle
                vehicles[i].Drive();
     
                // Show info after driving
                Console.Write("After Drive:  ");
                vehicles[i].ShowInfo();
                Console.WriteLine();
            }

            Console.WriteLine("\n=== Runtime Polymorphism Demonstration ===");
            Console.WriteLine("Even though all objects are stored as Vehicle type,");
            Console.WriteLine("each object calls its own overridden methods at runtime.");
            Console.WriteLine("This is RUNTIME POLYMORPHISM (Dynamic Binding).");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
