using System;
using System.Collections.Generic;
using System.Text;

namespace CarManagementSystem.DAL.Models
{
    public class ElectricCar
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public float Mileage { get; set; }
        public float BatteryCapacity { get; set; }
        public decimal Price { get; set; }
        public override string ToString()
        {
            return $"{Model} ({Year}) - {Color}, {Mileage} miles, Battery: {BatteryCapacity} kWh, Price: ${Price}";
        }
    }
}
