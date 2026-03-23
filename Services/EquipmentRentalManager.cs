using EquipmentRentalService.Models;
using EquipmentRentalService.Models.Equipment;
using EquipmentRentalService.Models.Users;
using EquipmentRentalService.Utils;

namespace EquipmentRentalService.Services;

public class EquipmentRentalManager
{
    private readonly List<User> _users = new();
    private readonly List<Equipment> _equipmentItems = new();
    private readonly List<Rental> _rentals = new();
    private int _nextRentalId = 1;

    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public void AddEquipment(Equipment equipment)
    {
        _equipmentItems.Add(equipment);
    }

    public Rental RentEquipment(int userId, int equipmentId, DateTime startDate, DateTime dueDate)
    {
        User? user = _users.FirstOrDefault(u => u.Id == userId);
        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        Equipment? equipment = _equipmentItems.FirstOrDefault(e => e.Id == equipmentId);
        if (equipment is null)
        {
            throw new InvalidOperationException("Equipment not found.");
        }

        if (!equipment.IsAvailable)
        {
            throw new InvalidOperationException("Equipment is not available.");
        }

        if (user.ActiveRentalIds.Count >= user.GetRentalLimit())
        {
            throw new InvalidOperationException("User has reached the rental limit.");
        }

        Rental rental = new Rental(_nextRentalId++, userId, equipmentId, startDate, dueDate);
        _rentals.Add(rental);

        equipment.MarkAsRented();
        user.ActiveRentalIds.Add(rental.Id);

        return rental;
    }

    public decimal ReturnEquipment(int rentalId, DateTime returnDate)
    {
        Rental? rental = _rentals.FirstOrDefault(r => r.Id == rentalId);
        if (rental is null)
        {
            throw new InvalidOperationException("Rental not found.");
        }

        if (rental.IsReturned)
        {
            throw new InvalidOperationException("Equipment has already been returned.");
        }

        Equipment? equipment = _equipmentItems.FirstOrDefault(e => e.Id == rental.EquipmentId);
        User? user = _users.FirstOrDefault(u => u.Id == rental.UserId);

        if (equipment is null || user is null)
        {
            throw new InvalidOperationException("Associated user or equipment not found.");
        }

        rental.MarkAsReturned(returnDate);
        equipment.MarkAsReturned();
        user.ActiveRentalIds.Remove(rental.Id);

        return PenaltyCalculator.CalculateLatePenalty(rental.DueDate, returnDate);
    }

    public void PrintUsers()
    {
        Console.WriteLine("=== USERS ===");
        foreach (User user in _users)
        {
            Console.WriteLine(user);
        }
    }

    public void PrintEquipment()
    {
        Console.WriteLine("=== EQUIPMENT ===");
        foreach (Equipment equipment in _equipmentItems)
        {
            Console.WriteLine(equipment);
        }
    }

    public void PrintRentals()
    {
        Console.WriteLine("=== RENTALS ===");
        foreach (Rental rental in _rentals)
        {
            Console.WriteLine(rental);
        }
    }
}
