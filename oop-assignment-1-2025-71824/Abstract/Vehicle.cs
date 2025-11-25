namespace oop_assignment_1_2025_71824.Abstract;

public abstract class Vehicle
{
    public string Manufacturer { get; set; }
    public string Model { get; set; }
    public string BodyType { get; set; } 

    protected Vehicle(string manufacturer, string model, string bodyType)
    {
        Manufacturer = manufacturer;
        Model = model;
        BodyType = bodyType;
    }
    
    protected void ValidateRequired(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{fieldName} cannot be empty.");
    }

    protected void ValidateNonNegative(double value, string fieldName)
    {
        if (value < 0)
            throw new ArgumentException($"{fieldName} cannot be negative.");
    }

    public abstract void Validate();
}