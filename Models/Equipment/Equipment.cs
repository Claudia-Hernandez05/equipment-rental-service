namespace EquipmentRentalService.Models.Equipment;

public abstract class Equipment
{
    public int Id { get; }
    public string Name { get; }
    public bool IsAvailable { get; private set; }

    protected Equipment(int id, string name)
    {
        Id = id;
        Name = name;
        IsAvailable = true;
    }

    public void MarkAsRented()
    {
        IsAvailable = false;
    }

    public void MarkAsReturned()
    {
        IsAvailable = true;
    }

    public override string ToString()
    {
        return $"{Id} - {Name} - Available: {IsAvailable}";
    }
}
