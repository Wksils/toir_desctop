using System;
using Desktop.Services;
using Xunit;

namespace Desktop.Tests;

public class UnitTest1
{
    [Fact]
    public void CalculateDowntimeHours_ReturnsExactHours()
    {
        var start = new DateTime(2026, 5, 10, 8, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 5, 10, 10, 30, 0, DateTimeKind.Utc);

        var result = MaintenanceCalculator.CalculateDowntimeHours(start, end);

        Assert.Equal(2.50m, result);
    }

    [Fact]
    public void CalculateDowntimeHours_ThrowsWhenEndBeforeStart()
    {
        var start = new DateTime(2026, 5, 10, 12, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 5, 10, 10, 0, 0, DateTimeKind.Utc);

        Assert.Throws<ArgumentException>(() => MaintenanceCalculator.CalculateDowntimeHours(start, end));
    }

    [Fact]
    public void CalculateMaterialsCost_SumsQuantityMultipliedByPrice()
    {
        var items = new[] { (2m, 150.50m), (0.5m, 1000m) };

        var total = MaintenanceCalculator.CalculateMaterialsCost(items);

        Assert.Equal(801.00m, total);
    }

    [Fact]
    public void ValidateWorkOrder_ReturnsFalseForEmergencyWithoutFailureReason()
    {
        var isValid = MaintenanceCalculator.ValidateWorkOrder("аварийная", "Остановка шпинделя", null);

        Assert.False(isValid);
    }

    [Fact]
    public void IsScheduleOverdue_ReturnsTrueForPastUncompletedDate()
    {
        var today = new DateOnly(2026, 5, 15);
        var planned = new DateOnly(2026, 5, 10);

        Assert.True(MaintenanceCalculator.IsScheduleOverdue(planned, "запланировано", today));
        Assert.False(MaintenanceCalculator.IsScheduleOverdue(planned, "выполнено", today));
    }
}