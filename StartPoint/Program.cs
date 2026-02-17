using System.Security.Cryptography.X509Certificates;
using CarManagementSystem.DAL.Models;

namespace StartPoint
{
    public class Program
    {
        static void Main(string[] args)
        {
            var directoryPath = $"C:\\C#Projects";
            var filePath = "Cars.txt";
            var fullFilePath = Path.Combine(directoryPath, filePath);
            Program program = new Program();

            Console.WriteLine("Welcome to the Car Management System!");
            Console.Write("Are your vehicle is an Electirc car or just a normal Car(Type:Electric/Car);");
            string carType = Console.ReadLine();

            if (carType is not null)
            {
                program.ShowMenu();
            }

            do
            {
                Console.Write("Select an option: ");
                int input = Convert.ToInt32(Console.ReadLine());

                switch (input)
                {
                    case 1:
                        if (carType == "Car")
                        {
                            var car = program.AddCar();   
                        }
                        else if (carType == "Electric")
                        {
                            var electricCar = program.AddElectricCar();
                        }
                        else
                        {
                            Console.WriteLine("Invalid car type!");
                        }
                        break;





                }




            } while (true);

        }
        public void ShowMenu()
        {
            Console.WriteLine("Car Management System");
            Console.WriteLine("1. Add Car");
            Console.WriteLine("2. Update Car");
            Console.WriteLine("3. Delete Car");
            Console.WriteLine("4. View All Cars");
            Console.WriteLine("5. Exit");
        }
        public Car AddCar()
        {
            Car car = new Car();
            Console.Write("Enter Model: ");
            car.Model = Console.ReadLine();
            Console.Write("Enter Year: ");
            car.Year = int.Parse(Console.ReadLine());
            Console.Write("Enter Color: ");
            car.Color = Console.ReadLine();
            Console.Write("Enter Mileage: ");
            car.Mileage = float.Parse(Console.ReadLine());
            Console.Write("Enter Engine Size: ");
            car.EngineSize = float.Parse(Console.ReadLine());
            Console.Write("Enter Price: ");
            car.Price = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Car added successfully!");
            return car;
        }
        public ElectricCar AddElectricCar()
        {
            ElectricCar electricCar = new ElectricCar();
            Console.Write("Enter Model: ");
            electricCar.Model = Console.ReadLine();
            Console.Write("Enter Year: ");
            electricCar.Year = int.Parse(Console.ReadLine());
            Console.Write("Enter Color: ");
            electricCar.Color = Console.ReadLine();
            Console.Write("Enter Mileage: ");
            electricCar.Mileage = float.Parse(Console.ReadLine());
            Console.Write("Enter Battery Capacity: ");
            electricCar.BatteryCapacity =   float.Parse(Console.ReadLine());
            Console.Write("Enter Price: ");
            electricCar.Price = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Electric Car added successfully!");
            return electricCar;
        }
    }
}
