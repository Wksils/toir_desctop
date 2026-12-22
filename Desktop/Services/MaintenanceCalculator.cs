using System;
using System.Collections.Generic;
using System.Linq;

namespace Desktop.Services;

public static class MaintenanceCalculator
{
    public static decimal CalculateDowntimeHours(DateTime startUtc, DateTime endUtc)
    {
        if (endUtc < startUtc)
            throw new ArgumentException("Дата окончания не может быть раньше даты начала.");
        return Math.Round((decimal)(endUtc - startUtc).TotalHours, 2);
    }

    public static decimal CalculateMaterialsCost(IEnumerable<(decimal Qty, decimal UnitPrice)> items)
        => Math.Round(items.Sum(x => x.Qty * x.UnitPrice), 2);

    public static bool ValidateWorkOrder(string type, string description, string? failureReason)
    {
        if (string.IsNullOrWhiteSpace(description)) return false;
        if (type == "аварийная" && string.IsNullOrWhiteSpace(failureReason)) return false;
        return true;
    }

    public static bool IsScheduleOverdue(DateOnly plannedDate, string status, DateOnly today)
        => plannedDate < today && status != "выполнено" && status != "отменено";
}