using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Application.Services;
using Vagtplan_Vekto.Models;
using Xunit;

namespace Vagtplan_Vekto.Tests;

// Tester at login-servicen videresender loginoplysninger til brugerrepository.
public class AuthenticationServiceTests
{
    [Fact]
    public void Login_ReturnsMatchingUser()
    {
        var user = new User("Ada", "Lovelace", "AL", "hemmelig", "Employee", "ada@example.com", 12345678);
        var repository = new FakeUserRepository(user);
        var service = new AuthenticationService(repository);

        var result = service.Login("AL", "hemmelig");

        Assert.Same(user, result);
    }

    [Fact]
    public void Login_ReturnsNullWhenCredentialsDoNotMatch()
    {
        var repository = new FakeUserRepository();
        var service = new AuthenticationService(repository);

        var result = service.Login("ukendt", "forkert");

        Assert.Null(result);
    }
}

// Tester oprettelse, ændring, sletning og filtrering af medarbejdere.
public class EmployeeServiceTests
{
    [Fact]
    public void TryCreateEmployee_TrimsInputAndCreatesEmployee()
    {
        var repository = new FakeUserRepository();
        var service = new EmployeeService(repository);

        var result = service.TryCreateEmployee(
            " Ada Lovelace ",
            " AL ",
            "pw",
            "ada@example.com",
            12345678,
            out var error);

        Assert.True(result);
        Assert.Equal(string.Empty, error);
        Assert.Equal("Ada Lovelace", repository.LastCreatedFullName);
        Assert.Equal("AL", repository.LastCreatedInitials);
        Assert.Equal("Employee", repository.LastCreatedRole);
    }

    [Fact]
    public void TryCreateEmployee_RejectsMissingRequiredFields()
    {
        var service = new EmployeeService(new FakeUserRepository());

        var result = service.TryCreateEmployee(
            " ",
            "AL",
            "pw",
            "ada@example.com",
            12345678,
            out var error);

        Assert.False(result);
        Assert.Equal("Alle felter er påkrævet.", error);
    }

    [Fact]
    public void TryCreateEmployee_RejectsExistingInitials()
    {
        var repository = new FakeUserRepository(
            new User("Ada", "Lovelace", "AL", "pw", "Employee", "ada@example.com", 12345678));
        var service = new EmployeeService(repository);

        var result = service.TryCreateEmployee(
            "Grace Hopper",
            "AL",
            "pw",
            "grace@example.com",
            87654321,
            out var error);

        Assert.False(result);
        Assert.Equal("Initialerne findes allerede.", error);
        Assert.Equal(0, repository.CreateCount);
    }

    [Fact]
    public void TryDeleteEmployee_RejectsNonAdmin()
    {
        var repository = new FakeUserRepository();
        var service = new EmployeeService(repository);
        var employee = CreateUser("AL", "Employee");

        var result = service.TryDeleteEmployee(employee, "BM", out var error);

        Assert.False(result);
        Assert.Equal("Kun admin kan fjerne medarbejdere!", error);
        Assert.Equal(0, repository.DeleteCount);
    }

    [Fact]
    public void TryDeleteEmployee_RejectsDeletingAdminActor()
    {
        var admin = CreateUser("AD", "Admin");
        var repository = new FakeUserRepository(admin);
        var service = new EmployeeService(repository);

        var result = service.TryDeleteEmployee(admin, "AD", out var error);

        Assert.False(result);
        Assert.Equal("Du kan ikke slette adminbruger!", error);
        Assert.Equal(0, repository.DeleteCount);
    }

    [Fact]
    public void TryDeleteEmployee_DeletesExistingEmployeeForAdmin()
    {
        var admin = CreateUser("AD", "Admin");
        var employee = CreateUser("AL", "Employee");
        var repository = new FakeUserRepository(admin, employee);
        var service = new EmployeeService(repository);

        var result = service.TryDeleteEmployee(admin, " AL ", out var error);

        Assert.True(result);
        Assert.Equal(string.Empty, error);
        Assert.Equal(1, repository.DeleteCount);
        Assert.False(repository.UsernameExists("AL"));
    }

    [Fact]
    public void TryUpdateEmployee_RejectsMissingRequiredFields()
    {
        var service = new EmployeeService(new FakeUserRepository());

        var result = service.TryUpdateEmployee(
            "AL",
            " ",
            "AL",
            "pw",
            "ada@example.com",
            12345678,
            out var error);

        Assert.False(result);
        Assert.Equal("Navn, initialer og email er påkrævet.", error);
    }

    [Fact]
    public void TryUpdateEmployee_RejectsInitialsAlreadyInUse()
    {
        var repository = new FakeUserRepository(
            CreateUser("AL", "Employee"),
            CreateUser("BM", "Employee"));
        var service = new EmployeeService(repository);

        var result = service.TryUpdateEmployee(
            "AL",
            "Ada Lovelace",
            "BM",
            "pw",
            "ada@example.com",
            12345678,
            out var error);

        Assert.False(result);
        Assert.Equal("Initialerne findes allerede.", error);
        Assert.Equal(0, repository.UpdateCount);
    }

    [Fact]
    public void TryUpdateEmployee_UpdatesEmployeeWhenInputIsValid()
    {
        var repository = new FakeUserRepository(CreateUser("AL", "Employee"));
        var service = new EmployeeService(repository);

        var result = service.TryUpdateEmployee(
            "AL",
            " Ada Lovelace ",
            " AD ",
            "nytpw",
            " ada@example.com ",
            12345678,
            out var error);

        Assert.True(result);
        Assert.Equal(string.Empty, error);
        Assert.Equal(1, repository.UpdateCount);
        Assert.Equal("Ada Lovelace", repository.LastUpdatedFullName);
        Assert.Equal("AD", repository.LastUpdatedInitials);
    }

    [Fact]
    public void GetEmployees_ReturnsOnlyEmployeeUsers()
    {
        var repository = new FakeUserRepository(
            CreateUser("AL", "Employee"),
            CreateUser("AD", "Admin"),
            CreateUser("BM", "Employee"));
        var service = new EmployeeService(repository);

        var result = service.GetEmployees();

        Assert.Equal(2, result.Count);
        Assert.All(result, user => Assert.Equal("Employee", user.GetRole()));
    }

    private static User CreateUser(string initials, string role)
    {
        return new User("Test", "Person", initials, "pw", role, "test@example.com", 12345678);
    }
}

// Tester vagthåndtering: oprettelse, filtrering, tildeling, afmelding og lagring.
public class ShiftServiceTests
{
    [Fact]
    public void GetAllShifts_ReturnsRepositoryShifts()
    {
        var shift = CreateShift(ShiftStatus.Available);
        var repository = new FakeShiftRepository(shift);
        var service = new ShiftService(repository);

        var result = service.GetAllShifts();

        Assert.Single(result);
        Assert.Same(shift, result[0]);
    }

    [Fact]
    public void GetAvailableShifts_ReturnsOnlyAvailableShifts()
    {
        var available = CreateShift(ShiftStatus.Available);
        var assigned = CreateShift(ShiftStatus.Assigned, "Ada Lovelace");
        var service = new ShiftService(new FakeShiftRepository(available, assigned));

        var result = service.GetAvailableShifts();

        Assert.Single(result);
        Assert.Same(available, result[0]);
    }

    [Fact]
    public void CreateShift_RejectsEndTimeBeforeOrEqualToStartTime()
    {
        var service = new ShiftService(new FakeShiftRepository());

        Assert.Throws<ArgumentException>(() =>
            service.CreateShift(
                DateTime.Today.AddDays(2),
                TimeSpan.FromHours(12),
                TimeSpan.FromHours(12),
                "Notat",
                ""));
    }

    [Fact]
    public void CreateShift_AddsShiftWhenTimesAreValid()
    {
        var repository = new FakeShiftRepository();
        var service = new ShiftService(repository);
        var date = DateTime.Today.AddDays(2);

        service.CreateShift(
            date,
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12),
            "Morgen",
            "");

        var shift = Assert.Single(repository.Shifts);
        Assert.Equal(date, shift.GetDate());
        Assert.Equal(TimeSpan.FromHours(9), shift.GetPlannedStart());
        Assert.Equal(ShiftStatus.Available, shift.Status);
    }

    [Fact]
    public void TakeShift_AssignsAvailableFutureShiftAndSaves()
    {
        var shift = CreateShift(ShiftStatus.Available);
        var repository = new FakeShiftRepository(shift);
        var service = new ShiftService(repository);
        var user = CreateUser();

        service.TakeShift(shift, user, new[] { shift });

        Assert.Equal(ShiftStatus.Assigned, shift.Status);
        Assert.Equal(user.FullName, shift.EmployeeName);
        Assert.Same(user, shift.GetAssignedUser());
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public void TakeShift_RejectsShiftThatIsNotAvailable()
    {
        var shift = CreateShift(ShiftStatus.Assigned, "Ada Lovelace");
        var service = new ShiftService(new FakeShiftRepository(shift));

        Assert.Throws<InvalidOperationException>(() =>
            service.TakeShift(shift, CreateUser(), new[] { shift }));
    }

    [Fact]
    public void TakeShift_RejectsPastShift()
    {
        var shift = CreateShift(ShiftStatus.Available, date: DateTime.Today.AddDays(-1));
        var service = new ShiftService(new FakeShiftRepository(shift));

        Assert.Throws<InvalidOperationException>(() =>
            service.TakeShift(shift, CreateUser(), new[] { shift }));
    }

    [Fact]
    public void ReleaseShift_MakesOwnFutureShiftAvailableAndSaves()
    {
        var user = CreateUser();
        var shift = CreateShift(ShiftStatus.Assigned, user.FullName);
        var repository = new FakeShiftRepository(shift);
        var service = new ShiftService(repository);

        service.ReleaseShift(shift, user, new[] { shift });

        Assert.Equal(ShiftStatus.Available, shift.Status);
        Assert.Equal(string.Empty, shift.EmployeeName);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public void ReleaseShift_RejectsShiftThatIsNotAssigned()
    {
        var shift = CreateShift(ShiftStatus.Available);
        var service = new ShiftService(new FakeShiftRepository(shift));

        Assert.Throws<InvalidOperationException>(() =>
            service.ReleaseShift(shift, CreateUser(), new[] { shift }));
    }

    [Fact]
    public void ReleaseShift_RejectsAnotherEmployeesShift()
    {
        var shift = CreateShift(ShiftStatus.Assigned, "Someone Else");
        var service = new ShiftService(new FakeShiftRepository(shift));

        Assert.Throws<InvalidOperationException>(() =>
            service.ReleaseShift(shift, CreateUser(), new[] { shift }));
    }

    [Fact]
    public void ReleaseShift_RejectsPastShift()
    {
        var user = CreateUser();
        var shift = CreateShift(
            ShiftStatus.Assigned,
            user.FullName,
            DateTime.Today.AddDays(-1));
        var service = new ShiftService(new FakeShiftRepository(shift));

        Assert.Throws<InvalidOperationException>(() =>
            service.ReleaseShift(shift, user, new[] { shift }));
    }

    [Fact]
    public void DeleteShift_DelegatesDeletionToRepository()
    {
        var shift = CreateShift(ShiftStatus.Available);
        var repository = new FakeShiftRepository(shift);
        var service = new ShiftService(repository);

        service.DeleteShift(shift);

        Assert.Equal(1, repository.DeleteCount);
        Assert.Empty(repository.Shifts);
    }

    [Fact]
    public void SaveShifts_DelegatesSavingToRepository()
    {
        var shift = CreateShift(ShiftStatus.Available);
        var repository = new FakeShiftRepository();
        var service = new ShiftService(repository);

        service.SaveShifts(new[] { shift });

        Assert.Equal(1, repository.SaveCount);
        Assert.Single(repository.LastSaved);
    }

    private static Shift CreateShift(
        ShiftStatus status,
        string employeeName = "",
        DateTime? date = null)
    {
        return new Shift(
            date ?? DateTime.Today.AddDays(2),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12),
            "Testnotat",
            employeeName,
            status);
    }

    private static User CreateUser()
    {
        return new User("Ada", "Lovelace", "AL", "pw", "Employee", "ada@example.com", 12345678);
    }
}

// Tester modellernes status, visningsnavn, tildeling og frigivelsesstatus.
public class ModelTests
{
    [Fact]
    public void ShiftWithoutEmployeeStartsAvailable()
    {
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12));

        Assert.Equal(ShiftStatus.Available, shift.Status);
        Assert.True(shift.IsAvailable());
        Assert.Equal("Ledig", shift.DisplayName);
    }

    [Fact]
    public void ShiftWithEmployeeStartsAssigned()
    {
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12),
            employeeName: "Ada Lovelace");

        Assert.Equal(ShiftStatus.Assigned, shift.Status);
        Assert.Equal("Ada Lovelace", shift.DisplayName);
    }

    [Fact]
    public void AssignUser_UpdatesShiftAssignment()
    {
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12));
        var user = new User("Ada", "Lovelace", "AL", "pw", "Employee", "ada@example.com", 12345678);

        shift.AssignUser(user);

        Assert.Equal(ShiftStatus.Assigned, shift.Status);
        Assert.Equal(user.FullName, shift.EmployeeName);
        Assert.Same(user, shift.GetAssignedUser());
    }

    [Fact]
    public void MarkAvailable_RemovesAssignment()
    {
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12),
            employeeName: "Ada Lovelace");

        shift.MarkAvailable();

        Assert.Equal(ShiftStatus.Available, shift.Status);
        Assert.Equal(string.Empty, shift.EmployeeName);
        Assert.Null(shift.GetAssignedUser());
    }

    [Fact]
    public void Release_CreatesPendingRequestAndMakesShiftAvailable()
    {
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12),
            employeeName: "Ada Lovelace");

        var release = shift.Release("Kan ikke møde");

        Assert.Equal(ShiftStatus.Available, shift.Status);
        Assert.Equal("Kan ikke møde", release.GetReason());
        Assert.Equal(ReleaseStatus.PENDING, release.GetStatus());
        Assert.Same(shift, release.GetShift());
    }

    [Fact]
    public void User_IsAdminOnlyForAdminRole()
    {
        var admin = new User("Ada", "Lovelace", "AD", "pw", "Admin", "ada@example.com", 12345678);
        var employee = new User("Grace", "Hopper", "GH", "pw", "Employee", "grace@example.com", 87654321);

        Assert.True(admin.IsAdmin());
        Assert.False(employee.IsAdmin());
    }

    [Fact]
    public void ShiftReleaseStatusCanBeUpdated()
    {
        var shift = new Shift(
            DateTime.Today.AddDays(1),
            TimeSpan.FromHours(9),
            TimeSpan.FromHours(12));
        var release = new ShiftRelease(shift, "Test");

        release.UpdateStatus(ReleaseStatus.RELEASED);

        Assert.Equal(ReleaseStatus.RELEASED, release.GetStatus());
    }
}

// Test-dobbel: erstatter brugerrepository, så servicetests ikke læser/skriver filer.
internal sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();

    public int CreateCount { get; private set; }
    public int DeleteCount { get; private set; }
    public int UpdateCount { get; private set; }

    public string? LastCreatedFullName { get; private set; }
    public string? LastCreatedInitials { get; private set; }
    public string? LastCreatedRole { get; private set; }

    public string? LastUpdatedFullName { get; private set; }
    public string? LastUpdatedInitials { get; private set; }

    public FakeUserRepository(params User[] users)
    {
        Users.AddRange(users);
    }

    public User? GetUser(string initials, string password)
    {
        return Users.FirstOrDefault(user =>
            user.GetInitials() == initials &&
            user.GetPassword() == password);
    }

    public bool UsernameExists(string initials)
    {
        return Users.Any(user =>
            string.Equals(user.GetInitials(), initials, StringComparison.OrdinalIgnoreCase));
    }

    public void CreateUser(
        string fullName,
        string initials,
        string password,
        string role,
        string email,
        int phonenumber)
    {
        CreateCount++;
        LastCreatedFullName = fullName;
        LastCreatedInitials = initials;
        LastCreatedRole = role;

        var nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var firstName = nameParts.FirstOrDefault() ?? string.Empty;
        var lastName = string.Join(" ", nameParts.Skip(1));

        Users.Add(new User(firstName, lastName, initials, password, role, email, phonenumber));
    }

    public void DeleteUser(string initials)
    {
        DeleteCount++;
        Users.RemoveAll(user =>
            string.Equals(user.GetInitials(), initials, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<User> GetAllUsers()
    {
        return Users;
    }

    public void UpdateUser(
        string originalInitials,
        string fullName,
        string initials,
        string password,
        string role,
        string email,
        int phonenumber)
    {
        UpdateCount++;
        LastUpdatedFullName = fullName;
        LastUpdatedInitials = initials;
    }
}

// Test-dobbel: holder vagter i hukommelsen og registrerer repository-kald.
internal sealed class FakeShiftRepository : IShiftRepository
{
    public List<Shift> Shifts { get; } = new();
    public int SaveCount { get; private set; }
    public int DeleteCount { get; private set; }
    public IReadOnlyList<Shift> LastSaved { get; private set; } = Array.Empty<Shift>();

    public FakeShiftRepository(params Shift[] shifts)
    {
        Shifts.AddRange(shifts);
    }

    public IReadOnlyList<Shift> GetAll()
    {
        return Shifts;
    }

    public void Add(Shift shift)
    {
        Shifts.Add(shift);
    }

    public void Delete(Shift shift)
    {
        DeleteCount++;
        Shifts.Remove(shift);
    }

    public void SaveAll(IEnumerable<Shift> shifts)
    {
        SaveCount++;
        LastSaved = shifts.ToList();
    }
}
