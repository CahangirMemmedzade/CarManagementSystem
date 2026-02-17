using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.DAL.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly string _filePath;
        public CarRepository(string filePath)
        {
            _filePath = filePath;
        }


        public void AddCar(Car car)
        {
            using (var stream = new FileStream(_filePath, FileMode.Append, FileAccess.Write))
            {
                var bytes = Encoding.UTF8.GetBytes(car.ToString() + Environment.NewLine);
                stream.Write(bytes, 0, bytes.Length);
            }

        }

        public void DeleteCar(int id)
        {
            using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.ReadWrite))
            {
                var cars = new List<Car>();
                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Assuming a simple parsing logic here, you would need to implement proper parsing based on your Car.ToString() format
                        var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 5)
                        {
                            var car = new Car
                            {
                                Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Model = parts[0].Split(' ')[0],
                                Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Color = parts[1],
                                Mileage = float.Parse(parts[2].Split(' ')[0]),
                                EngineSize = float.Parse(parts[3].Split(' ')[1].TrimEnd('L')),
                                Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                            };
                            cars.Add(car);
                        }
                    }
                }
                cars.RemoveAll(c => c.Id == id);
                stream.SetLength(0); // Clear the file
                using (var writer = new StreamWriter(stream))
                {
                    foreach (var car in cars)
                    {
                        writer.WriteLine(car.ToString());
                    }
                }
            }
        }

        public IEnumerable<Car> GetAllCars()
        {
            using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            {
                var cars = new List<Car>();
                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Assuming a simple parsing logic here, you would need to implement proper parsing based on your Car.ToString() format
                        var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 5)
                        {
                            var car = new Car
                            {
                                Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Model = parts[0].Split(' ')[0],
                                Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Color = parts[1],
                                Mileage = float.Parse(parts[2].Split(' ')[0]),
                                EngineSize = float.Parse(parts[3].Split(' ')[1].TrimEnd('L')),
                                Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                            };
                            cars.Add(car);
                        }
                    }
                }
                return cars;
            }
        }

        public Car GetCarById(int id)
        {
            using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Assuming a simple parsing logic here, you would need to implement proper parsing based on your Car.ToString() format
                        var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 5)
                        {
                            var car = new Car
                            {
                                Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Model = parts[0].Split(' ')[0],
                                Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Color = parts[1],
                                Mileage = float.Parse(parts[2].Split(' ')[0]),
                                EngineSize = float.Parse(parts[3].Split(' ')[1].TrimEnd('L')),
                                Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                            };
                            if (car.Id == id)
                            {
                                return car;
                            }
                        }
                    }
                }
            }
            return null; // Car not found
        }

        public void UpdateCar(Car car)
        {
            using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.ReadWrite))
            {
                var cars = new List<Car>();
                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Assuming a simple parsing logic here, you would need to implement proper parsing based on your Car.ToString() format
                        var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 5)
                        {
                            var existingCar = new Car
                            {
                                Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Model = parts[0].Split(' ')[0],
                                Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Color = parts[1],
                                Mileage = float.Parse(parts[2].Split(' ')[0]),
                                EngineSize = float.Parse(parts[3].Split(' ')[1].TrimEnd('L')),
                                Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                            };
                            cars.Add(existingCar);
                        }
                    }
                }
                var index = cars.FindIndex(c => c.Id == car.Id);
                if (index >= 0)
                {
                    cars[index] = car; // Update the car
                }
                stream.SetLength(0); // Clear the file
                using (var writer = new StreamWriter(stream))
                {
                    foreach (var c in cars)
                    {
                        writer.WriteLine(c.ToString());
                    }
                }
            }
        }
    }
}
