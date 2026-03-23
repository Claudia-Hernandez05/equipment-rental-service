namespace EquipmentRentalService.Utils;

public static class PenaltyCalculator
{
    public static decimal CalculateLatePenalty(DateTime dueDate, DateTime returnDate)
    {
        if (returnDate <= dueDate)
        {
            return 0m;
        }

        int lateDays = (returnDate.Date - dueDate.Date).Days;
        return lateDays * 5m;
    }
}
