using System;
using System.Collections.Generic;
using System.Text;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.DAL.Repositories
{
    public interface ICarRepository
    {
        void AddCar(Car car);
        void UpdateCar(Car car);
        void DeleteCar(int id);
        Car GetCarById(int id);
        IEnumerable<Car> GetAllCars();
    }
}
