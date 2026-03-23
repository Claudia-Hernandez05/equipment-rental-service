namespace EquipmentRentalService.Models.Equipment;

public class Laptop : Equipment
{
    public string OperatingSystem { get; }

    public Laptop(int id, string name, string operatingSystem)
        : base(id, name)
    {
        OperatingSystem = operatingSystem;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Laptop - OS: {OperatingSystem}";
    }
}
