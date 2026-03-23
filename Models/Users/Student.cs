namespace EquipmentRentalService.Models.Users;

public class Student : User
{
    public string DegreeProgram { get; }

    public Student(int id, string name, string email, string degreeProgram)
        : base(id, name, email)
    {
        DegreeProgram = degreeProgram;
    }

    public override int GetRentalLimit()
    {
        return 2;
    }

    public override string ToString()
    {
        return base.ToString() + $" - Student in {DegreeProgram}";
    }
}
