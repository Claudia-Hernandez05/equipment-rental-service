namespace EquipmentRentalService.Models.Users;

public class Employee : User
{
    public string Department { get; }

    public Employee(int id, string name, string email, string department)
        : base(id, name, email)
    {
        Department = department;
    }

    public override int GetRentalLimit()
    {
        return 5;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Employee in {Department}";
    }
}
