using oop_assignment_1_2025_71824.Models;

namespace oop_assignment_1_2025_71824;

public class RentalCarDriver
{
    public static void Main(string[] args)
    {
        // Criando 4 RentalCar com diferentes construtores
        var car1 = new RentalCar("Toyota", "Corolla", "Saloon", "231-D-12345", 80.0, false);
        var car2 = new RentalCar("Volkswagen", "Golf", "HatchBack", "231-D-54321", 75.0);
        var car3 = new RentalCar("BMW", "Z4", "Convertible");
        var car4 = new RentalCar("Nissan", "Qashqai", "CrossOver", "231-D-98765", 90.0, true);

        // Display inicial
        car1.Display();
        car2.Display();
        car3.Display();
        car4.Display();

        // Testar borrow()
        Console.WriteLine("Borrowing car1...");
        car1.Borrow();

        Console.WriteLine("Trying to borrow car1 again...");
        car1.Borrow();

        // returnRentalCar()
        Console.WriteLine("Returning car1...");
        car1.ReturnRentalCar();

        // changePrice() e checkPrice()
        Console.WriteLine("Changing price of car2...");
        car2.ChangePrice(85.0);
        Console.WriteLine($"New price of car2: {car2.CheckPrice()}");

        // checkBorrowed()
        Console.WriteLine($"Is car4 borrowed? {car4.CheckBorrowed()}");

        // Mostrar de novo após mudanças
        car1.Display();
        car2.Display();
        car3.Display();
        car4.Display();
    }
}