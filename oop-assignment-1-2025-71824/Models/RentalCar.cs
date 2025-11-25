using oop_assignment_1_2025_71824.Abstract;
using oop_assignment_1_2025_71824.Interfaces;

namespace oop_assignment_1_2025_71824.Models;

public class RentalCar : Vehicle, IBorrowable, IPriceable, IDisplayable
{
    // Atributos pedidos no enunciado (todos públicos)
    public string RegistrationNumber { get; set; }
    public double Price { get; private set; }
    public bool Borrowed { get; private set; }

    // 1) Construtor principal – 6 atributos
    public RentalCar(
        string manufacturer,
        string model,
        string bodyType,
        string registrationNumber,
        double price,
        bool borrowed)
        : base(manufacturer, model, bodyType)
    {
        RegistrationNumber = registrationNumber;
        Price = price;
        Borrowed = borrowed;

        Validate();
    }

    // 2º construtor – manufacturer, model, bodyType, registrationNumber, price
    public RentalCar(
        string manufacturer,
        string model,
        string bodyType,
        string registrationNumber,
        double price)
        : this(manufacturer, model, bodyType, registrationNumber, price, false)
    {
    }

    // 3º construtor – manufacturer, model, bodyType
    public RentalCar(
        string manufacturer,
        string model,
        string bodyType)
        : this(manufacturer, model, bodyType, "UNKNOWN", 0.0, false)
    {
    }
    public bool Borrow()
    {
        if (!Borrowed)
        {
            Borrowed = true;
            Console.WriteLine($"RentalCar {RegistrationNumber} has been borrowed.");
            return true;
        }

        Console.WriteLine($"Error: RentalCar {RegistrationNumber} is already on loan.");
        return false;
    }
    
    public void ReturnRentalCar()
    {
        Borrowed = false;
        Console.WriteLine($"RentalCar {RegistrationNumber} has been returned.");
    }
    public void ChangePrice(double price)
    {
        ValidateNonNegative(price, "Price");
        Price = price;
    }
    public double CheckPrice() => Price;
    
    public bool CheckBorrowed() => Borrowed;
    public override void Validate()
    {
        ValidateRequired(Manufacturer, "Manufacturer");
        ValidateRequired(Model, "Model");
        ValidateRequired(BodyType, "Body type");
        ValidateRequired(RegistrationNumber, "Registration number");
        ValidateNonNegative(Price, "Price");
    }
    public void Display()
    {
        Console.WriteLine("***************************************");
        Console.WriteLine("           RENTAL CAR DETAILS          ");
        Console.WriteLine("***************************************");
        Console.WriteLine($"Manufacturer      : {Manufacturer}");
        Console.WriteLine($"Model             : {Model}");
        Console.WriteLine($"Body Type         : {BodyType}");
        Console.WriteLine($"Registration No   : {RegistrationNumber}");
        Console.WriteLine($"Price per day (€) : {Price}");
        Console.WriteLine($"Borrowed          : {(Borrowed ? "Yes" : "No")}");
        Console.WriteLine();
    }
}