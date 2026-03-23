using EquipmentRentalService.Models.Equipment;
using EquipmentRentalService.Models.Users;
using EquipmentRentalService.Services;

var manager = new EquipmentRentalManager();

// Users
var student1 = new Student(1, "Alice Johnson", "alice@university.edu", "Computer Science");
var student2 = new Student(2, "Bob Smith", "bob@university.edu", "Engineering");
var employee1 = new Employee(3, "Dr. Emma Brown", "emma@university.edu", "IT Department");

manager.AddUser(student1);
manager.AddUser(student2);
manager.AddUser(employee1);

// Equipment
var laptop1 = new Laptop(1, "Dell XPS 13", "Windows 11");
var laptop2 = new Laptop(2, "MacBook Air", "macOS");
var projector1 = new Projector(3, "Epson X200", 3500);
var camera1 = new Camera(4, "Canon EOS", "24MP");

manager.AddEquipment(laptop1);
manager.AddEquipment(laptop2);
manager.AddEquipment(projector1);
manager.AddEquipment(camera1);

// Initial data
Console.WriteLine("INITIAL STATE");
manager.PrintUsers();
manager.PrintEquipment();
manager.PrintRentals();
Console.WriteLine();

// Rentals
Console.WriteLine("RENTAL OPERATIONS");
var rental1 = manager.RentEquipment(1, 1, new DateTime(2026, 3, 20), new DateTime(2026, 3, 25));
Console.WriteLine($"Rental created: {rental1}");

var rental2 = manager.RentEquipment(3, 3, new DateTime(2026, 3, 21), new DateTime(2026, 3, 26));
Console.WriteLine($"Rental created: {rental2}");

Console.WriteLine();

// Try invalid rental
try
{
    manager.RentEquipment(2, 1, new DateTime(2026, 3, 22), new DateTime(2026, 3, 27));
}
catch (Exception ex)
{
    Console.WriteLine($"Expected error: {ex.Message}");
}

Console.WriteLine();

// Returns
Console.WriteLine("RETURN OPERATIONS");
decimal penalty1 = manager.ReturnEquipment(rental1.Id, new DateTime(2026, 3, 24));
Console.WriteLine($"Rental {rental1.Id} returned. Penalty: {penalty1:C}");

decimal penalty2 = manager.ReturnEquipment(rental2.Id, new DateTime(2026, 3, 29));
Console.WriteLine($"Rental {rental2.Id} returned. Penalty: {penalty2:C}");

Console.WriteLine();
Console.WriteLine("FINAL STATE");
manager.PrintUsers();
manager.PrintEquipment();
manager.PrintRentals();
