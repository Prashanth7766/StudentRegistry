using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleRentalGeneric
{

    public abstract class Vehicle
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }
        public decimal DailyRate { get; set; }

        public virtual string GetDetails()
        {
            return $"Id: {Id}, {Make} {Model}, Year: {Year}, Rate: {DailyRate}, Available: {IsAvailable}";
        }
    }

    public class Car : Vehicle
    {
        public int Seats { get; set; }
        public string FuelType { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $", Seats: {Seats}, Fuel: {FuelType}";
        }
    }

    public class Bike : Vehicle
    {
        public int EngineCC { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $", Engine: {EngineCC} CC";
        }
    }

    public class Van : Vehicle
    {
        public int CargoVolumeLiters { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $", Cargo Volume: {CargoVolumeLiters} Liters";
        }
    }
}
