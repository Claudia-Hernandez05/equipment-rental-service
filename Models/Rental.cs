namespace EquipmentRentalService.Models;

public class Rental
{
    public int Id { get; }
    public int UserId { get; }
    public int EquipmentId { get; }
    public DateTime StartDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public bool IsReturned => ReturnDate.HasValue;

    public Rental(int id, int userId, int equipmentId, DateTime startDate, DateTime dueDate)
    {
        Id = id;
        UserId = userId;
        EquipmentId = equipmentId;
        StartDate = startDate;
        DueDate = dueDate;
    }

    public void MarkAsReturned(DateTime returnDate)
    {
        ReturnDate = returnDate;
    }

    public override string ToString()
    {
        string status = IsReturned ? $"Returned on {ReturnDate:yyyy-MM-dd}" : "Active";
        return $"Rental {Id}: User {UserId}, Equipment {EquipmentId}, Start {StartDate:yyyy-MM-dd}, Due {DueDate:yyyy-MM-dd}, Status: {status}";
    }
}
