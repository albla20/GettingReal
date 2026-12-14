using Vagtplan_Vekto.Models;
using Xunit;

namespace Vagtplan_Vekto.Tests;

public class UseCase3Tests
{
    [Fact]
    public void UC3_CreateShiftAssignsItToSelectedEmployee()
    {
        // Arrange
        var employeeName = "Kasper Jensen";

        // Act
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12),
            "Morgenhold",
            employeeName);

        // Assert
        Assert.Equal(ShiftStatus.Assigned, shift.Status);
        Assert.Equal(employeeName, shift.EmployeeName);
    }
}
