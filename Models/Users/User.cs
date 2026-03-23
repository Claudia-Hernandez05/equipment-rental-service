namespace EquipmentRentalService.Models.Users;

public abstract class User
{
    public int Id { get; }
    public string Name { get; }
    public string Email { get; }
    public List<int> ActiveRentalIds { get; }

    protected User(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
        ActiveRentalIds = new List<int>();
    }

    public abstract int GetRentalLimit();

    public override string ToString()
    {
        return $"{Id} - {Name} ({Email})";
    }
}
