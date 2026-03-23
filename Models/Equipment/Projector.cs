namespace EquipmentRentalService.Models.Equipment;

public class Projector : Equipment
{
    public int Lumens { get; }

    public Projector(int id, string name, int lumens)
        : base(id, name)
    {
        Lumens = lumens;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Projector - Lumens: {Lumens}";
    }
}
