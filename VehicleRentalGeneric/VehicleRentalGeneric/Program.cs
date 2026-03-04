// See https://aka.ms/new-console-template for more information

using System;
using VehicleRentalGeneric;

class Program
{
    static Repository<int, Vehicle> repo = new Repository<int, Vehicle>();
    static int vehicleId = 1;

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n1. Add Vehicle");
            Console.WriteLine("2. Get By Id");
            Console.WriteLine("3. Get All");
            Console.WriteLine("4. Update Vehicle");
            Console.WriteLine("5. Delete Vehicle");
            Console.WriteLine("6. Exit");

            Console.Write("Enter choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: AddVehicle(); break;
                case 2: GetById(); break;
                case 3: GetAll(); break;
                case 4: UpdateVehicle(); break;
                case 5: DeleteVehicle(); break;
            }

        } while (choice != 6);
    }

    static void AddVehicle()
    {
        Console.WriteLine("Select Type: 1.Car 2.Bike 3.Van");
        int type = int.Parse(Console.ReadLine());

        Vehicle vehicle = null;

        Console.Write("Make: ");
        string make = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        Console.Write("Year: ");
        int year = int.Parse(Console.ReadLine());

        int currentYear = DateTime.Now.Year;
        if (year < 1980 || year > currentYear + 1)
        {
            Console.WriteLine("Invalid Year!");
            return;
        }

        Console.Write("Daily Rate: ");
        decimal rate = decimal.Parse(Console.ReadLine());

        if (rate <= 0)
        {
            Console.WriteLine("Daily Rate must be greater than 0");
            return;
        }

        switch (type)
        {
            case 1:
                Car car = new Car();
                Console.Write("Seats: ");
                car.Seats = int.Parse(Console.ReadLine());
                Console.Write("Fuel Type: ");
                car.FuelType = Console.ReadLine();
                vehicle = car;
                break;

            case 2:
                Bike bike = new Bike();
                Console.Write("Engine CC: ");
                bike.EngineCC = int.Parse(Console.ReadLine());
                vehicle = bike;
                break;

            case 3:
                Van van = new Van();
                Console.Write("Cargo Volume (Liters): ");
                van.CargoVolumeLiters = int.Parse(Console.ReadLine());
                vehicle = van;
                break;
        }

        vehicle.Id = vehicleId++;
        vehicle.Make = make;
        vehicle.Model = model;
        vehicle.Year = year;
        vehicle.DailyRate = rate;
        vehicle.IsAvailable = true;

        repo.Add(vehicle.Id, vehicle);
        Console.WriteLine("Vehicle Added Successfully!");
    }

    static void GetById()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        Vehicle v = repo.GetById(id);

        if (v != null)
            Console.WriteLine(v.GetDetails());
        else
            Console.WriteLine("Vehicle not found");
    }

    static void GetAll()
    {
        var vehicles = repo.GetAll();

        foreach (var v in vehicles)
        {
            Console.WriteLine(v.GetDetails());
        }
    }

    static void UpdateVehicle()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        Vehicle v = repo.GetById(id);

        if (v == null)
        {
            Console.WriteLine("Vehicle not found");
            return;
        }

        Console.Write("New Daily Rate: ");
        decimal rate = decimal.Parse(Console.ReadLine());

        if (rate <= 0)
        {
            Console.WriteLine("Invalid Rate");
            return;
        }

        v.DailyRate = rate;
        repo.Update(id, v);

        Console.WriteLine("Vehicle Updated!");
    }

    static void DeleteVehicle()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        repo.Delete(id);
        Console.WriteLine("Vehicle Deleted!");
    }
}