namespace EquipmentRentalService.Models.Equipment;

public class Camera : Equipment
{
    public string Resolution { get; }

    public Camera(int id, string name, string resolution)
        : base(id, name)
    {
        Resolution = resolution;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Camera - Resolution: {Resolution}";
    }
}
