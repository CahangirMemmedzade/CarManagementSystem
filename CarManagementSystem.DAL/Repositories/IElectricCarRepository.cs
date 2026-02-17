using System;
using System.Collections.Generic;
using System.Text;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.DAL.Repositories
{
    public interface IElectricCarRepository
    {
        void AddElectricCar(ElectricCar electricCar);
        void UpdateElectricCar(ElectricCar electricCar);
        void DeleteElectricCar(int id);
        ElectricCar GetElectricCarById(int id);
        IEnumerable<ElectricCar> GetAllElectricCars();
    }
}
