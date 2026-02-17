using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using CarManagementSystem.DAL.Models;

namespace CarManagementSystem.DAL.Repositories
{
    public class ElectricCarRepository : IElectricCarRepository
    {
        private readonly string _filePath;
        public ElectricCarRepository(string filePath)
        {
            _filePath = filePath;
        }

        public void AddElectricCar(ElectricCar electricCar)
        {
            using (var stream = new FileStream(_filePath, FileMode.Append, FileAccess.Write))
            {
                var bytes = Encoding.UTF8.GetBytes(electricCar.ToString() + Environment.NewLine);
                stream.Write(bytes, 0, bytes.Length);
            }
        }

        public void DeleteElectricCar(int id)
        {
            using (var stream = new FileStream(_filePath, FileMode.Open, FileAccess.ReadWrite))
            {
                var electricCars = new List<ElectricCar>();
                using (var reader = new StreamReader(stream))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Assuming a simple parsing logic here, you would need to implement proper parsing based on your ElectricCar.ToString() format
                        var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 6)
                        {
                            var electricCar = new ElectricCar
                            {
                                Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Model = parts[0].Split(' ')[0],
                                Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Color = parts[1],
                                Mileage = float.Parse(parts[2].Split(' ')[0]),
                                BatteryCapacity = float.Parse(parts[3].Split(' ')[1].TrimEnd("kWh".ToCharArray())),
                                Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                            };
                            electricCars.Add(electricCar);
                        }
                    }
                }
                electricCars.RemoveAll(ec => ec.Id == id);
                stream.SetLength(0); // Clear the file
                using (var writer = new StreamWriter(stream))
                {
                    foreach (var electricCar in electricCars)
                    {
                        writer.WriteLine(electricCar.ToString());
                    }
                }
            }
        }

        public IEnumerable<ElectricCar> GetAllElectricCars()
        {
            using (var stream = new MemoryStream()) { 
                using (var reader = new StreamReader(_filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Assuming a simple parsing logic here, you would need to implement proper parsing based on your ElectricCar.ToString() format
                        var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 6)
                        {
                            var electricCar = new ElectricCar
                            {
                                Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Model = parts[0].Split(' ')[0],
                                Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                                Color = parts[1],
                                Mileage = float.Parse(parts[2].Split(' ')[0]),
                                BatteryCapacity = float.Parse(parts[3].Split(' ')[1].TrimEnd("kWh".ToCharArray())),
                                Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                            };
                            yield return electricCar;
                        }
                    }
                }
            }
        }

        public ElectricCar GetElectricCarById(int id)
        {
            using (var stream = new StreamReader(_filePath))
            {
                string line;
                while ((line = stream.ReadLine()) != null)
                {
                    // Assuming a simple parsing logic here, you would need to implement proper parsing based on your ElectricCar.ToString() format
                    var parts = line.Split(new[] { " - ", ", ", ": " }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 6)
                    {
                        var electricCar = new ElectricCar
                        {
                            Id = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                            Model = parts[0].Split(' ')[0],
                            Year = int.Parse(parts[0].Split(' ')[1].Trim('(', ')')),
                            Color = parts[1],
                            Mileage = float.Parse(parts[2].Split(' ')[0]),
                            BatteryCapacity = float.Parse(parts[3].Split(' ')[1].TrimEnd("kWh".ToCharArray())),
                            Price = decimal.Parse(parts[4].Split(' ')[1].TrimStart('$'))
                        };
                        if (electricCar.Id == id)
                        {
                            return electricCar;
                        }
                    }
                }
            }
            return null;
        }

        public void UpdateElectricCar(ElectricCar electricCar)
        {
            throw new NotImplementedException();
        }
    }
}
